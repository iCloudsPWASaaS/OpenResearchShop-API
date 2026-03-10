using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Persistence.Repositories;
using Persistence.Sql.EntityFramework;
using Persistence.Sql.EntityFramework.Repositories;

namespace Persistence.Sql
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddSqlPersistence(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("PostgresConnection");
            var connectionStringBuilder = new NpgsqlConnectionStringBuilder(connectionString);

            services.AddScoped<ITransactionManager, TransactionManager>();

            services
                .AddScoped<IExperienceRepository, ExperienceRepository>()
                .AddScoped<IFundsRequestReviewRepository, FundsRequestReviewRepository>()
                .AddScoped<IFundsRequestReviewRequirementRepository, FundsRequestReviewRequirementRepository>()
                .AddScoped<IJournalEntryRepository, JournalEntryRepository>()
                .AddScoped<IMediumRepository, MediumRepository>()
                .AddScoped<INotificationRepository, NotificationRepository>()
                .AddScoped<IOrganisationRepository, OrganisationRepository>()
                .AddScoped<IPaperRepository, PaperRepository>()
                .AddScoped<IProjectRepository, ProjectRepository>()
                .AddScoped<IProposalRepository, ProposalRepository>()
                .AddScoped<IPublicationRepository, PublicationRepository>()
                .AddScoped<IQualificationRepository, QualificationRepository>()
                .AddScoped<IFundsRequestRepository, FundsRequestRepository>()
                .AddScoped<ISuggestionRepository, SuggestionRepository>()
                .AddScoped<ITokenRepository, TokenRepository>()
                .AddScoped<ITopicRepository, TopicRepository>()
                .AddScoped<IUserRepository, UserRepository>()
                .AddScoped<IWalletRepository, WalletRepository>();

            services.AddPooledDbContextFactory<OpenResearchContext>(options =>
                options
                    .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking)
                    .UseSnakeCaseNamingConvention()
                    .UseNpgsql(
                        connectionStringBuilder.ConnectionString,
                        options =>
                        {
                            options.UseQuerySplittingBehavior(QuerySplittingBehavior.SingleQuery);
                        }))
                .AddHealthChecks()
                .AddDbContextCheck<OpenResearchContext>();

            return services;
        }
    }
}
