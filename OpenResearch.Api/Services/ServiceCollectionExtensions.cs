using OpenResearch.Api.Services.Interfaces;

namespace OpenResearch.Api.Services
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            services
                .AddScoped<IAuthenticationService, AuthenticationService>()
                .AddScoped<IOrganisationService, OrganisationService>()
                .AddScoped<IPaperService, PaperService>()
                .AddScoped<IProjectService, ProjectService>()
                .AddScoped<IProposalService, ProposalService>()
                .AddScoped<IPublicationService, PublicationService>()
                .AddScoped<IFundsRequestService, FundsRequestService>()
                .AddScoped<ISuggestionService, SuggestionService>()
                .AddScoped<ITokenService, TokenService>()
                .AddScoped<ITopicService, TopicService>()
                .AddScoped<IUserService, UserService>();

            return services;
        }
    }
}
