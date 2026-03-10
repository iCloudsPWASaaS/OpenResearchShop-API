using Common;
using Common.DataTransferObjects;
using Common.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OpenResearch.Api.Models;
using OpenResearch.Api.Models.Inputs;
using OpenResearch.Api.Services.Interfaces;

namespace OpenResearch.Api.Controllers;

[ApiController]
[Authorize]
[Route("[controller]/[action]")]
public class ProposalController : BaseController
{
    private readonly ILogger<ProposalController> _logger;
    private readonly IProjectService _projectService;
    private readonly IProposalService _proposalService;

    public ProposalController(
        ILogger<ProposalController> logger,
        IProjectService projectService,
        IProposalService proposalService,
        IUserService userService)
            : base(userService)
    {
        _logger = logger;
        _projectService = projectService;
        _proposalService = proposalService;
    }

    [HttpPost(Name = "CreateProposal")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult> CreateProposal([FromBody] ProposalInputModel proposal)
    {
        var user = await GetCurrentUserAsync();

        var createdProposal = await _proposalService.CreateProposalAsync(proposal, user.Id);
        if (createdProposal == null)
        {
            return BadRequest($"{nameof(Proposal)} could not be added");
        }

        return CreatedAtAction(nameof(CreateProposal), new { id = createdProposal.Id }, createdProposal);
    }

    [HttpGet(Name = "GetProposal")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProposalModel>> GetProposal([FromQuery] Guid proposalId)
    {
        try
        {
            var proposal = await _proposalService.GetProposalByIdAsync(proposalId);
            return Ok(proposal);
        }
        catch (NotFoundException nfEx)
        {
            return NotFound(nfEx.Message);
        }
    }

    [HttpGet(Name = "GetProposalByProjectId")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProposalModel>> GetProposalByProjectId([FromQuery] Guid projectId)
    {
        try
        {
            var proposal = await _proposalService.GetProposalByProjectIdAsync(projectId);
            return Ok(proposal);
        }
        catch (NotFoundException nfEx)
        {
            return NotFound(nfEx.Message);
        }
    }

    [HttpGet(Name = "GetProposals")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedItems<ProposalModel>>> GetProposals([FromQuery]
        int pageNumber,
        int pageSize,
        string? searchText = null,
        Guid? projectId = null,
        Guid? userId = null)
    {
        var proposals = await _proposalService.GetProposalsPagedAsync(pageNumber, pageSize, searchText, projectId, userId);
        return Ok(proposals);
    }

    [HttpPost(Name = "FundProposal")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> FundProposal([FromBody] FundTransferInputModel fundTransferModel)
    {
        try
        {
            await _proposalService.FundProposalAsync(fundTransferModel);
            return Ok();
        }
        catch (NotFoundException nfEx)
        {
            return NotFound(nfEx.Message);
        }
    }

    [HttpPost(Name = "UpdateProposal")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult> UpdateProposal([FromBody] ProposalInputModel inputModel)
    {
        var proposal = await _proposalService.UpdateProposalAsync(inputModel);
        return Ok(proposal);
    }
}
