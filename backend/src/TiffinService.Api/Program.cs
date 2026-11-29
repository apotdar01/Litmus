using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using TiffinService.Api.Hubs;
using TiffinService.BusinessLogicLayer;
using TiffinService.RepositoryLayer;

var builder = WebApplication.CreateBuilder(args);

// 1. Repository & Database Configuration (Azure SQL or SQLite local)
builder.Services.AddRepositoryLayer(builder.Configuration);

// 2. Business Logic Layer Services
builder.Services.AddBusinessLogicLayer();

// 3. SignalR for Real-time delivery push
builder.Services.AddSignalR();

// 4. JWT Authentication
var jwtSecret = builder.Configuration["Jwt:Secret"] ?? "TiffinSuperSecretSigningKeyForEnterpriseAzurePlatform2026!#SecureToken123456";
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "TiffinServiceApi";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "TiffinServiceClients";

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret))
        };
    });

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
