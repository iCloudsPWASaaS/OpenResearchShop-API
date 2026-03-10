using Common.DataTransferObjects;

namespace OpenResearch.Api.Models
{
    public class QualificationModel
    {
        public QualificationModel(Qualification qualification)
        {
            Id = qualification.Id;
            CreatedAt = qualification.CreatedAt;
            Title = qualification.Title;
            YearObtained = qualification.YearObtained;

            Organisation = qualification.Organisation != null
                ? new OrganisationModel(qualification.Organisation)
                : null;
        }

        public Guid Id { get; }

        public DateTime CreatedAt { get; }

        public string Title { get; }

        public string YearObtained { get; }
        public OrganisationModel? Organisation { get; }
    }
}
