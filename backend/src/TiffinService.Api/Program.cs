using Azure.Identity;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration.AzureAppConfiguration;
using Microsoft.Identity.Web;
using Microsoft.OpenApi;
using TiffinService.Api.Auth;
using TiffinService.Api.Hubs;
using TiffinService.BusinessLogicLayer;
using TiffinService.RepositoryLayer;

var builder = WebApplication.CreateBuilder(args);

// 0. Azure App Configuration & Key Vault (System-Assigned Managed Identity)
var appConfigEndpoint = builder.Configuration["AzureAppConfig:Endpoint"];
if (!string.IsNullOrWhiteSpace(appConfigEndpoint))
{
    var credential = new DefaultAzureCredential();
    builder.Configuration.AddAzureAppConfiguration(options =>
    {
        options.Connect(new Uri(appConfigEndpoint), credential)
               .Select(KeyFilter.Any, "tiffin")
               .ConfigureRefresh(refresh =>
               {
                   refresh.Register("KanchhaDai:Sentinel", refreshAll: true)
                          .SetRefreshInterval(TimeSpan.FromHours(1));
               })
               .ConfigureKeyVault(kv =>
               {
                   kv.SetCredential(credential);
               });
    });
    builder.Services.AddAzureAppConfiguration();
}

// 1. Repository & Database Configuration (Azure SQL or SQLite local)
builder.Services.AddRepositoryLayer(builder.Configuration);

// 2. Business Logic Layer Services
builder.Services.AddBusinessLogicLayer();

// 3. SignalR for Real-time delivery push
builder.Services.AddSignalR();

// 4. Microsoft Entra ID Authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddMicrosoftIdentityWebApi(
        jwtOptions =>
        {
            jwtOptions.Events = new JwtBearerEvents
            {
                OnMessageReceived = context =>
                {
                    var accessToken = context.Request.Query["access_token"];
                    var path = context.HttpContext.Request.Path;
                    if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/hubs/delivery"))
                    {
                        context.Token = accessToken;
                    }
                    return Task.CompletedTask;
                }
            };
        },
        identityOptions => builder.Configuration.Bind("AzureAd", identityOptions));

builder.Services.AddScoped<IClaimsTransformation, EntraClaimsTransformation>();
builder.Services.AddAuthorization();

// 5. CORS for Angular applications & Capacitor Web
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontendClients", policy =>
    {
        policy.SetIsOriginAllowed(_ => true)
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// 6. Swagger Documentation with JWT Bearer Support
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Tiffin Delivery Service API",
        Version = "v1",
        Description = "Enterprise School Tiffin Logistics Platform (.NET 10 / Azure Ready)"
    });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Enter 'Bearer' [space] and your token.",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(_ => new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecuritySchemeReference("Bearer"),
            new List<string>()
        }
    });
});

var app = builder.Build();

// Auto-migrate and seed sample data on startup
await app.Services.InitializeDatabaseAsync();

if (!string.IsNullOrWhiteSpace(appConfigEndpoint))
{
    app.UseAzureAppConfiguration();
}

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Tiffin Delivery Service API v1");
    c.RoutePrefix = string.Empty; // Serve Swagger at root "/"
});

app.UseCors("AllowFrontendClients");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHub<DeliveryHub>("/hubs/delivery");

app.Run();
