using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OpenResearch.Api.Models;
using OpenResearch.Api.Models.Inputs;
using OpenResearch.Api.Services.Interfaces;

namespace OpenResearch.Api.Controllers;

[ApiController]
[Authorize]
[Route("[controller]/[action]")]
public class OrganisationController : BaseController
{
    private readonly ILogger<OrganisationController> _logger;
    private readonly IOrganisationService _organisationService;

    public OrganisationController(
        ILogger<OrganisationController> logger,
        IOrganisationService organisationService,
        IUserService userService)
            : base(userService)
    {
        _logger = logger;
        _organisationService = organisationService;
    }

    [HttpPost(Name = "CreateOrganisation")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<OrganisationModel>> CreateOrganisation([FromBody] OrganisationInputModel organisationInputModel)
    {
        var organisationModel = await _organisationService.CreateOrganisation(organisationInputModel);
        return CreatedAtAction(nameof(CreateOrganisation), new { organisationModel.Id }, organisationModel);
    }

    [HttpGet(Name = "GetOrganisation")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<OrganisationModel>> GetOrganisation([FromQuery] Guid organisationId)
    {
        var organisation = await _organisationService.GetOrganisationByIdAsync(organisationId);
        return Ok(organisation);
    }

    [HttpGet(Name = "GetAllOrganisations")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IEnumerable<OrganisationModel>>> GetAllOrganisations()
    {
        var organisations = await _organisationService.GetAllOrganisationsAsync();
        return Ok(organisations);
    }
}
