using Common;
using Common.DataTransferObjects;
using OpenResearch.Api.Models;
using OpenResearch.Api.Models.Inputs;
using OpenResearch.Api.Security;
using OpenResearch.Api.Services.Interfaces;
using OpenResearch.Api.Workflows;
using Persistence.Sql;

namespace OpenResearch.Api.Services
{
    public class PaperService : IPaperService
    {
        private readonly ITransactionManager _transactionManager;
        private readonly EncryptionHandler _encryptionHandler;
        private readonly PaperWorkflow _paperWorkflow;
        private readonly FundsRequestWorkflow _fundsRequestWorkflow;
        private readonly UserWorkflow _userWorkflow;
        private readonly WalletWorkflow _walletWorkflow;

        public PaperService(
            ITransactionManager transactionManager,
            EncryptionHandler encryptionHandler,
            PaperWorkflow paperWorkflow,
            FundsRequestWorkflow fundsRequestWorkflow,
            UserWorkflow userWorkflow,
            WalletWorkflow walletWorkflow
        )
        {
            _transactionManager = transactionManager ?? throw new ArgumentNullException(nameof(transactionManager));
            _encryptionHandler = encryptionHandler ?? throw new ArgumentNullException(nameof(encryptionHandler));
            _paperWorkflow = paperWorkflow ?? throw new ArgumentNullException(nameof(paperWorkflow));
            _fundsRequestWorkflow = fundsRequestWorkflow ?? throw new ArgumentNullException(nameof(fundsRequestWorkflow));
            _userWorkflow = userWorkflow ?? throw new ArgumentNullException(nameof(userWorkflow));
            _walletWorkflow = walletWorkflow ?? throw new ArgumentNullException(nameof(walletWorkflow));
        }

        public async Task<PaperModel> CreatePaperAsync(IFormFile file, PaperInputModel paperModel, UserModel user)
        {
            try
            {
                await _transactionManager.BeginTransactionAsync();

                using var fileDataStream = new MemoryStream();
                await file.CopyToAsync(fileDataStream);

                var mediumModel = new MediumInput
                (
                    file.FileName,
                    Convert.ToBase64String(fileDataStream.ToArray()),
                    file.ContentType,
                    user.Id
                );

                var paper = await _paperWorkflow.CreatePaperAsync(user, mediumModel, paperModel);

                await _transactionManager.CommitTransactionAsync();

                return new PaperModel(paper);
            }
            catch
            {
                await _transactionManager.RollbackTransactionAsync();
                throw;
            }
        }

        public async Task<PaperModel> GetPaperByIdAsync(Guid paperId)
        {
            var paper = await _paperWorkflow.GetPaperByIdAsync(paperId);

            return new PaperModel(paper);
        }

        public async Task<PagedItems<PaperModel>> GetPapersPagedAsync(
            int pageNumber,
            int pageSize,
            string? searchText = null,
            Guid? projectId = null,
            Guid? userId = null
            )
        {
            var papers = await _paperWorkflow.GetPapersPagedAsync(pageNumber, pageSize, searchText, projectId, userId);
            return GetPagedModelItems(papers);
        }

        private PagedItems<PaperModel> GetPagedModelItems(PagedItems<Paper> pagedItems)
        {
            return new PagedItems<PaperModel>(
                pagedItems.Items.Select(x => new PaperModel(x)),
                pagedItems.PageNumber,
                pagedItems.PageSize,
                pagedItems.TotalItems);
        }
    }
}
