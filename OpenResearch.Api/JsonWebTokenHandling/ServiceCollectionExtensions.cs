namespace OpenResearch.Api.JsonWebTokenHandling;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddTokenHandling(this IServiceCollection services, IConfiguration configuration)
    {
        var googleClientId = Environment.GetEnvironmentVariable("REACT_APP_ORS_GOOGLE_CLIENT_ID");
        if (googleClientId == null)
        {
            googleClientId = configuration.GetValue<string>("REACT_APP_ORS_GOOGLE_CLIENT_ID");
        }
        if (googleClientId == null)
        {
            Console.WriteLine("Google client ID is not set.");
            throw new InvalidOperationException("REACT_APP_ORS_GOOGLE_CLIENT_ID is not set");
        }

        services.AddHttpClient();

        services.AddSingleton(provider =>
        {
            var logger = provider.GetRequiredService<ILogger<GoogleTokenHandler>>();
            var httpClientFactory = provider.GetRequiredService<IHttpClientFactory>();
            var httpClient = httpClientFactory.CreateClient();
            return new GoogleTokenHandler(logger, googleClientId, httpClient);
        });

        return services;
    }
}
