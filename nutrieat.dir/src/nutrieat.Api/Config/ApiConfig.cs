
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using nutrieat.API.Controllers;
using nutrieat.API.src.models;
using nutrieat.dir.src.nutrieat.Api.Exceptions;
using nutrieat.dir.src.nutrieat.Application.Auth.Interface;
using nutrieat.dir.src.nutrieat.Application.Auth.Service;
using nutrieat.dir.src.nutrieat.Domain.Models.Sales;
using nutrieat.dir.src.nutrieat.Infrastructure.Repositorys.Auth;
using nutrieat.dir.src.nutrieat.Infrastructure.Shared;
using AppDbContext = nutrieat.dir.src.nutrieat.Infrastructure.Persistence.ApiDbContext;

namespace nutrieat.dir.src.nutrieat.Api.Config
{
    public static class ApiConfig
    {
        public static WebApplicationBuilder AddApiConfig(this WebApplicationBuilder builder)
        {
            builder.Services.AddControllers();
            return builder;
        }
    }

    public static class SwaggerConfig
    {
        public static WebApplicationBuilder AddSwaggerConfig(this WebApplicationBuilder builder)
        {
            builder.Services.AddSwaggerGen(config =>
            {
                config.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Description = "Insert the jwt token it this way: Bearer {your token}",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT"
                });

                config.AddSecurityRequirement(document => new OpenApiSecurityRequirement
                {
                    [new OpenApiSecuritySchemeReference("Bearer", document, null)] = []
                });
            });
            return builder;
        }
    }
    public static class DbContextConfig
    {
        public static WebApplicationBuilder AddDbContextConfig(this WebApplicationBuilder builder)
        {
            string? stringConnection = builder.Configuration.GetConnectionString("DefaultConnection");
            builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(stringConnection, npgsqlOptions =>
            {


                npgsqlOptions.MapEnum<StatusPaidEnum>("paidstatus");
                npgsqlOptions.MapEnum<PaymentMethodEnum>("payment-method");
                ;
            }));
            return builder;
        }
    }

    public static class OpenAPIConfig
    {
        public static WebApplicationBuilder AddOpenAPIConfig(this WebApplicationBuilder builder)
        {
            builder.Services.AddOpenApi();

            return builder;
        }
    }

    public static class IdentityConfig
    {
        public static WebApplicationBuilder AddIdentityConfig(this WebApplicationBuilder builder)
        {
            builder.Services.AddIdentity<IdentityUser, IdentityRole>(op => { op.User.RequireUniqueEmail = true; }).AddEntityFrameworkStores<AppDbContext>();
            var jwtSettingsSection = builder.Configuration.GetSection(nameof(JwtSettings));
            builder.Services.Configure<JwtSettings>(jwtSettingsSection);
            var jwtSettings = jwtSettingsSection.Get<JwtSettings>();
            var key = Encoding.ASCII.GetBytes(jwtSettings!.Secret!);

            builder.Services.AddAuthentication(op =>
            {
                op.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                op.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(op =>
            {
                op.RequireHttpsMetadata = true;
                op.SaveToken = true;
                op.TokenValidationParameters = new()
                {
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidAudience = jwtSettings.Audience,
                    ValidIssuer = jwtSettings.Issuer
                };
            });
            return builder;


        }
    }

    public static class CorsConfig
    {
        public static WebApplicationBuilder AddCorsConfig(this WebApplicationBuilder builder)
        {
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("Development", builder =>
                                                    builder.AllowAnyOrigin()
                                                    .AllowAnyMethod()
                                                    .AllowAnyHeader());

                options.AddPolicy("Production", builder => builder.WithOrigins("https://localhost:9090").WithMethods("POST").AllowAnyHeader());
            });

            return builder;

        }
    }

    public static class HealthControllerConfig
    {
        public static WebApplicationBuilder AddHealthControllerConfig(this WebApplicationBuilder builder)
        {
            builder.Services.AddScoped<HealthController>();
            return builder;
        }
    }

    public static class ExcepetionsConfig
    {
        public static WebApplicationBuilder AddExceptionHandlerConfig(this WebApplicationBuilder builder)
        {
            builder.Services.AddProblemDetails();
            builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
            return builder;
        }
    }
    public static class GenerateTokenConfig
    {
        public static WebApplicationBuilder AddGenerateTokenService(this WebApplicationBuilder builder)
        {
            builder.Services.AddScoped<GenerateToken>();
            return builder;
        }
    }
    public static class AuthServiceDependence
    {
        public static WebApplicationBuilder AddAuthDependence(this WebApplicationBuilder builder)
        {
            builder.Services.AddScoped<AuthRegisterService>();
            builder.Services.AddScoped<AuthLoginService>();
            builder.Services.AddScoped<IAuthRegister, AuthRegisterRepository>();
            builder.Services.AddScoped<IAuthLogin, AuthLoginRepository>();

            return builder;
        }
    }





}
