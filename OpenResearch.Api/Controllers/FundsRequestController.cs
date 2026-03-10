using Common.DataTransferObjects;
using Common.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OpenResearch.Api.Models;
using OpenResearch.Api.Models.Inputs;
using OpenResearch.Api.Services.Interfaces;

namespace OpenResearch.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("[controller]/[action]")]
    public class FundsRequestController : BaseController
    {
        private readonly ILogger<FundsRequestController> _logger;
        private readonly IFundsRequestService _fundsRequestService;

        public FundsRequestController(
            ILogger<FundsRequestController> logger,
            IFundsRequestService fundsRequestService,
            IUserService userService)
            : base(userService)
        {
            _logger = logger;
            _fundsRequestService = fundsRequestService;
        }

        [HttpPost(Name = "CreateFundsRequest")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult> CreateFundsRequest([FromBody] FundsRequestInputModel fundsRequest)
        {
            var user = await GetCurrentUserAsync();

            var createdFundsRequest = await _fundsRequestService.CreateFundsRequestAsync(fundsRequest, user.Id);
            if (createdFundsRequest == null)
            {
                return BadRequest($"{nameof(FundsRequest)} could not be created");
            }

            return CreatedAtAction(nameof(CreateFundsRequest), new { id = createdFundsRequest.Id }, createdFundsRequest);
        }

        [HttpPost(Name = "UpdateFundsRequest")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult> UpdateFundsRequest(
            [FromQuery] Guid fundsRequestId,
            [FromBody] FundsRequestCombinedInputModel inputModel
            )
        {
            var user = await GetCurrentUserAsync();

            var canInteract = await _fundsRequestService.UserCanInteractWithFundingRequests(user.Id, inputModel.FundsRequest.ProposalId);
            if (!canInteract)
            {
                return Unauthorized("You do not have permission to update this funds request");
            }

            var updatedFundsRequest = await _fundsRequestService.UpdateFundsRequestAsync(fundsRequestId, inputModel.FundsRequest);
            if (updatedFundsRequest == null)
            {
                return BadRequest($"{nameof(FundsRequest)} could not be created");
            }

            return CreatedAtAction(nameof(UpdateFundsRequest), new { id = updatedFundsRequest.Id }, updatedFundsRequest);
        }

        [HttpGet(Name = "GetFundsRequests")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IEnumerable<FundsRequestModel>>> GetFundsRequests([FromQuery]
            Guid? proposalId,
            Guid? userId)
        {
            var requests = await _fundsRequestService.GetFundsRequestsAsync(proposalId, userId);
            return Ok(requests);
        }

        [HttpPost(Name = "ReviewFundsRequest")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> ReviewFundsRequest([FromForm] FundsRequestReviewInputModel model)
        {
            var user = await GetCurrentUserAsync();

            try
            {
                await _fundsRequestService.ReviewFundsRequestAsync(user, model);
                return Ok();
            }
            catch (NotFoundException nfEx)
            {
                return BadRequest(nfEx.Message);
            }
        }
    }
}
