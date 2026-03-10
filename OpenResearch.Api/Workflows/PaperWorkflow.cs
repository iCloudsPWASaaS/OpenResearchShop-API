using Common;
using Common.DataTransferObjects;
using Common.Exceptions;
using OpenResearch.Api.Models;
using OpenResearch.Api.Models.Inputs;
using Persistence.Repositories;

namespace OpenResearch.Api.Workflows
{
    public class PaperWorkflow : WorkflowBase<Paper>
    {
        private readonly IJournalEntryRepository _journalEntryRepository;
        private readonly IMediumRepository _mediumRepository;
        private readonly IPaperRepository _paperRepository;

        public PaperWorkflow(
            IMediumRepository mediumRepository,
            IJournalEntryRepository journalEntryRepository,
            IPaperRepository PaperRepository)
        {
            _journalEntryRepository = journalEntryRepository ?? throw new ArgumentNullException(nameof(journalEntryRepository));
            _mediumRepository = mediumRepository ?? throw new ArgumentNullException(nameof(mediumRepository));
            _paperRepository = PaperRepository ?? throw new ArgumentNullException(nameof(PaperRepository));
        }

        public async Task<Paper> CreatePaperAsync(UserModel userModel, MediumInput mediumModel, PaperInputModel paperModel)
        {
            var medium = await _mediumRepository.CreateMediumAsync(
                mediumModel.FileName,
                mediumModel.FileData,
                mediumModel.MimeType,
                userModel.Id
            );
            
            if (medium == null)
            {
                throw new InvalidOperationException($"{nameof(Medium)} could not be created.");
            }

            var paper = await _paperRepository.CreatePaperAsync(
                paperModel.Title,
                paperModel.Abstract,
                userModel.Id,
                medium.Id,
                paperModel.ProjectId!);
            
            if (paper == null)
            {
                throw new InvalidOperationException($"{nameof(Paper)} could not be created.");
            }

            return paper;
        }

        public async Task<Paper> GetPaperByIdAsync(Guid paperId)
        {
            var paper = await _paperRepository.GetPaperByIdAsync(paperId);
            if (paper == null)
            {
                throw new NotFoundException($"{nameof(Paper)} with ID '{paperId}' not found.");
            }

            return paper;
        }

        public async Task<PagedItems<Paper>> GetPapersPagedAsync(
            int pageNumber,
            int pageSize,
            string? searchText = null,
            Guid? projectId = null,
            Guid? userId = null
        )
        {
            var papers = await _paperRepository.GetPapersAsync(false, searchText, projectId, userId);

            return GetPagedItems(papers, pageNumber, pageSize);
        }
    }
}
