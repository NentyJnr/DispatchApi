using DispatchApi.Data;
using DispatchApi.Models;
using DispatchApi.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Text;

namespace DispatchApi.ServiceExtensions
{
    public static class ServiceExtension
    {
        public static void RegisterServices(this IServiceCollection services, IConfiguration configuration)
        {
            // ==========================================
            // 1. DATABASE CONFIGURATION
            // ==========================================
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            // ==========================================
            // 2. CUSTOM SERVICES
            // ==========================================
            services.AddScoped<AuthService>();
            services.AddScoped<CallService>();
            services.AddScoped<RoutingService>();
            services.AddScoped<FileService>();
            services.AddScoped<MapService>();

            services.AddHttpContextAccessor();

            // ==========================================
            // 3. API UTILITIES & ERROR HANDLING
            // ==========================================
            services.AddEndpointsApiExplorer();
            services.AddProblemDetails();

            // ==========================================
            // 4. OPEN API & SCALAR (WITH JWT UI SETUP)
            // ==========================================
            services.AddOpenApi(options =>
            {
                // Define the Security Scheme (The "Lock")
                options.AddDocumentTransformer((document, context, cancellationToken) =>
                {
                    document.Info.Title = "Garki Hospital Dispatch API";
                    document.Info.Version = "v1";
                    document.Info.Description = "API for the ambulance decision support system.";

                    document.Components ??= new OpenApiComponents();
                    document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();

                    document.Components.SecuritySchemes.Add("Bearer", new OpenApiSecurityScheme
                    {
                        Type = SecuritySchemeType.Http,
                        Scheme = "bearer",
                        BearerFormat = "JWT",
                        Description = "JWT Authorization header using the Bearer scheme."
                    });

                    return Task.CompletedTask;
                });

                options.AddOperationTransformer((operation, context, cancellationToken) =>
                {
                    operation.Security ??= new List<OpenApiSecurityRequirement>();

                    operation.Security.Add(new OpenApiSecurityRequirement
                    {
                        [new OpenApiSecuritySchemeReference("Bearer")] = new List<string>()
                    });

                    return Task.CompletedTask;
                });
            });

            // ==========================================
            // 5. JWT AUTHENTICATION
            // ==========================================
            var jwtSettings = new JwtSettings();
            configuration.Bind("Token", jwtSettings); 
            services.AddSingleton(jwtSettings);

            services.AddAuthentication(x =>
            {
                x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(x =>
            {
                x.RequireHttpsMetadata = false;
                x.SaveToken = true;
                x.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(jwtSettings.SecretKey)),
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                };
            });

            // ==========================================
            // 6. AUTHORIZATION POLICIES
            // ==========================================
            services.AddAuthorization(options =>
            {
                options.AddPolicy("AdminPolicy", policy =>
                    policy.RequireRole("Admin"));
            });

            // ==========================================
            // 7. CORS POLICY
            // ==========================================
            services.AddCors(options =>
            {
                options.AddPolicy("DispatchApiCorsPolicy", policy =>
                {
                    policy.WithOrigins(
                            "http://localhost:3000",
                            "https://garki-dispatch.render.com"
                          )
                          .AllowAnyHeader()
                          .AllowAnyMethod()
                          .AllowCredentials();
                });
            });
        }
    }
}