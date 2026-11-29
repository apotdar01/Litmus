using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using TiffinService.Api.Hubs;
using TiffinService.Application.Interfaces;
using TiffinService.Application.Services;
using TiffinService.Infrastructure.Persistence;
using TiffinService.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Database Configuration (Azure SQL or SQLite local)
var azureSqlConn = builder.Configuration.GetConnectionString("AzureSql");
var defaultConn = builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=tiffin_service.db";

builder.Services.AddDbContext<TiffinDbContext>(options =>
{
    if (!string.IsNullOrWhiteSpace(azureSqlConn))
    {
        options.UseSqlServer(azureSqlConn);
    }
    else
    {
        options.UseSqlite(defaultConn);
    }
});

builder.Services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<TiffinDbContext>());

// 2. Application Services
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IQrService, QrService>();
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddScoped<IManifestService, ManifestService>();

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
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<TiffinDbContext>();
    await DbInitializer.SeedAsync(db);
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
