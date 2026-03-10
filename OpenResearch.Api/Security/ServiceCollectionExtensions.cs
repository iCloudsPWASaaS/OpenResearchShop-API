using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using OpenResearch.Api.JsonWebTokenHandling;
using System.Text;

namespace OpenResearch.Api.Security
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddSecurity(this IServiceCollection services, IConfiguration configuration)
        {
            var jwtSecretKey = Environment.GetEnvironmentVariable("ORS_JWT_SECRET_KEY");
            if (jwtSecretKey == null)
            {
                jwtSecretKey = configuration.GetValue<string>("ORS_JWT_SECRET_KEY");
            }
            if (jwtSecretKey == null)
            {
                Console.WriteLine("Encryption key is not set.");
                throw new InvalidOperationException("ORS_JWT_SECRET_KEY is not set");
            }

            services
                .AddSingleton(provider =>
                {
                    return new EncryptionHandler(jwtSecretKey);
                });

            services.AddSingleton(provider =>
            {
                var logger = provider.GetRequiredService<ILogger<OpenResearchShopTokenProvider>>();
                return new OpenResearchShopTokenProvider(logger, jwtSecretKey);
            });


            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = OpenResearchShopTokenProvider.Issuer,
                        ValidAudience = OpenResearchShopTokenProvider.Audience,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecretKey)),
                        ClockSkew = TimeSpan.Zero
                    };
                });

            return services;
        }
    }
}
