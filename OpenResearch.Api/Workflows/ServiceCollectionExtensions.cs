namespace OpenResearch.Api.Workflows
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddWorkflows(this IServiceCollection services)
        {
            services
                .AddScoped<NotificationWorkflow>()
                .AddScoped<OrganisationWorkflow>()
                .AddScoped<PaperWorkflow>()
                .AddScoped<ProjectWorkflow>()
                .AddScoped<ProposalWorkflow>()
                .AddScoped<PublicationWorkflow>()
                .AddScoped<FundsRequestWorkflow>()
                .AddScoped<SuggestionWorkflow>()
                .AddScoped<TokenWorkflow>()
                .AddScoped<TopicWorkflow>()
                .AddScoped<UserWorkflow>()
                .AddScoped<WalletWorkflow>();

            return services;
        }
    }
}
