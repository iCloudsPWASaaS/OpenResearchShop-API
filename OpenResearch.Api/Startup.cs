using Common;
using Microsoft.OpenApi.Models;
using OpenResearch.Api.JsonWebTokenHandling;
using OpenResearch.Api.Security;
using OpenResearch.Api.Services;
using OpenResearch.Api.Workflows;
using Persistence.Sql;
using System.Net;

namespace OpenResearch.Api
{
    public class Startup
    {
        public void ConfigureServices(IConfiguration configuration, IServiceCollection services)
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls13;

            services
                .AddSqlPersistence(configuration)
                .AddTokenHandling(configuration)
                .AddSecurity(configuration)
                .AddWorkflows()
                .AddServices();

            services.AddControllers();

            var allowedOriginsConfig = configuration.GetValue<string>("AllowedOrigins");
            Console.WriteLine($"AllowedOrigins: [{allowedOriginsConfig}]");
                
            var allowedOrigins = allowedOriginsConfig?.Split(',') ?? [];

            services.AddCors(options =>
            {
                options.AddPolicy(name: Constants.MyAllowSpecificOrigins,
                    policy =>
                    {
                        policy
                            .WithOrigins(allowedOrigins)
                            .AllowAnyHeader()
                            .AllowAnyMethod()
                            .AllowCredentials();
                    });
            });

            services.AddEndpointsApiExplorer();

            services.AddSwaggerGen(opt =>
            {
                opt.SwaggerDoc("v1", new OpenApiInfo { Title = "MyAPI", Version = "v1" });
                opt.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    In = ParameterLocation.Header,
                    Description = "Please enter token",
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    BearerFormat = "JWT",
                    Scheme = "bearer"
                });

                opt.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type=ReferenceType.SecurityScheme,
                                Id="Bearer"
                            }
                        },
                        Array.Empty<string>()
                    }
                });
            });
        }
    }
}
