using Common.DataTransferObjects;

namespace OpenResearch.Api.Models
{
    public class DisciplineModel
    {
        public DisciplineModel(Discipline discipline)
        {
            Id = discipline.Id;
            CreatedAt = discipline.CreatedAt;
            DisciplineName = discipline.DisciplineName;
            Description = discipline.Description;
        }

        public Guid Id { get; }

        public DateTime CreatedAt { get; }

        public string DisciplineName { get; }

        public string? Description { get; }
    }
}
