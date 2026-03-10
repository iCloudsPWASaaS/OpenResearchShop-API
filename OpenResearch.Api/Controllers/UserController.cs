using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OpenResearch.Api.Models;
using OpenResearch.Api.Models.Inputs;
using OpenResearch.Api.Services.Interfaces;

namespace OpenResearch.Api.Controllers;

[ApiController]
[Authorize]
[Route("[controller]/[action]")]
public class UserController : BaseController
{
    private readonly ILogger<UserController> _logger;
    private readonly IProjectService _projectService;
    private readonly IProposalService _proposalService;
    private readonly IPublicationService _publicationService;
    private readonly ISuggestionService _suggestionService;

    /// <summary>
    /// Initializes a new instance of the <see cref="UserController"/> class.
    /// </summary>
    /// <param name="logger">Logger for diagnostic information.</param>
    /// <param name="projectService">Service for project operations.</param>
    /// <param name="proposalService">Service for proposal operations.</param>
    /// <param name="publicationService">Service for publication operations.</param>
    /// <param name="suggestionService">Service for suggestion operations.</param>
    /// <param name="userService">Service for user account operations.</param>
    public UserController(
        ILogger<UserController> logger,
        IProjectService projectService,
        IProposalService proposalService,
        IPublicationService publicationService,
        ISuggestionService suggestionService,
        IUserService userService)
            : base(userService)
    {
        _logger = logger;
        _projectService = projectService;
        _proposalService = proposalService;
        _publicationService = publicationService;
        _suggestionService = suggestionService;
    }

    /// <summary>
    /// Retrieves a user model by user ID.
    /// </summary>
    /// <param name="userId">The ID of the user to retrieve.</param>
    /// <returns>The user profile information.</returns>
    /// <response code="200">Returns the user profile.</response>
    /// <response code="404">User profile not found.</response>
    [HttpGet(Name = "GetUser")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<UserModel>> GetUser([FromQuery] Guid userId)
    {
        var user = await UserService.GetUserByIdAsync(userId);
        if (user == null)
        {
            return NotFound();
        }

        return Ok(user);
    }

    /// <summary>
    /// Retrieves a user model by user email.
    /// </summary>
    /// <param name="userId">The ID of the user to retrieve.</param>
    /// <returns>The user profile information.</returns>
    /// <response code="200">Returns the user profile.</response>
    /// <response code="404">User profile not found.</response>
    [HttpGet(Name = "GetUserByEmail")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<UserModel>> GetUserByEmail([FromQuery] string email)
    {
        var user = await UserService.GetUserByEmailAsync(email);
        if (user == null)
        {
            return NotFound();
        }

        return Ok(user);
    }

    /// <summary>
    /// Retrieves the profile of the currently authenticated user.
    /// </summary>
    /// <returns>The user profile information.</returns>
    /// <response code="200">Returns the user profile.</response>
    /// <response code="404">User profile not found.</response>
    [HttpGet(Name = "GetUserProfile")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<UserProfileModel>> GetUserProfile([FromQuery] Guid userId, bool includeWallet = false)
    {
        var user = await UserService.GetUserByIdAsync(userId, includeWallet);
        if (user == null)
        {
            return NotFound();
        }

        var model = await BuildUserModel(user);

        return Ok(model);
    }

    /// <summary>
    /// Adds a new professional experience entry to the current user's profile.
    /// </summary>
    /// <param name="experienceInputModel">The experience information to add.</param>
    /// <returns>The new ExperienceModel entry.</returns>
    /// <response code="201">Experience created successfully.</response>
    /// <response code="400">Invalid input data.</response>
    /// <response code="401">User is not authenticated.</response>
    [HttpPost(Name = "CreateExperience")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ExperienceModel>> CreateExperience([FromBody] ExperienceInputModel experienceInputModel)
    {
        var user = await GetCurrentUserAsync();
        if (user == null || user.Id != experienceInputModel.UserId)
        {
            return Unauthorized();
        }

        var experienceModel = await UserService.CreateExperienceAsync(experienceInputModel);
        return CreatedAtAction(nameof(CreateExperience), new { experienceModel.Id }, experienceModel);
    }

    /// <summary>
    /// Adds a new professional qualification to the current user's profile.
    /// </summary>
    /// <param name="qualificationInputModel">The qualification information to add.</param>
    /// <returns>The new QualificationModel entry.</returns>
    /// <response code="201">Qualification created successfully.</response>
    /// <response code="400">Invalid input data.</response>
    /// <response code="401">User is not authenticated.</response>
    [HttpPost(Name = "CreateQualification")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<QualificationModel>> CreateQualification([FromBody]QualificationInputModel qualificationInputModel)
    {
        var user = await GetCurrentUserAsync();
        if (user == null || user.Id != qualificationInputModel.UserId)
        {
            return Unauthorized();
        }

        var qualificationModel = await UserService.CreateQualificationAsync(qualificationInputModel);
        return CreatedAtAction(nameof(CreateExperience), new { qualificationModel.Id }, qualificationModel);
    }

    /// <summary>
    /// Updates the user details for the currently authenticated user.
    /// </summary>
    /// <param name="userDetailsInputModel"></param>
    /// <returns>The new UserModel entry.</returns>
    /// <response code="200">User details updated successfully.</response>
    /// <response code="400">Invalid input data.</response>
    /// <response code="401">User is not authenticated.</response>
    [HttpPost(Name = "UpdateUserDetails")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType (StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<UserModel>> UpdateUserDetails([FromBody] UserDetailsInputModel userDetailsInputModel)
    {
        var user = await GetCurrentUserAsync();
        if (user == null || user.Id != userDetailsInputModel.UserId)
        {
            return Unauthorized();
        }

        var userModel = await UserService.UpdateUserDetailsAsync(userDetailsInputModel);
        return Ok(userModel);
    }

    /// <summary>
    /// Retrieves notifications for the currently authenticated user.
    /// </summary>
    /// <param name="userId"></param>
    /// <returns>A list of notifications.</returns>
    /// <response code="200">User details updated successfully.</response>
    /// <response code="400">Invalid input data.</response>
    /// <response code="401">User is not authenticated.</response>
    [HttpGet(Name = "GetNotifications")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IEnumerable<NotificationModel>>> GetNotifications([FromQuery] Guid userId)
    {
        var user = await GetCurrentUserAsync();
        if (user == null || user.Id != userId)
        {
            return Unauthorized();
        }

        var notificationModels = await UserService.GetNotificationsByUserIdAsync(userId);
        return Ok(notificationModels);
    }

    /// <summary>
    /// Sets a notification as clicked for the currently authenticated user.
    /// </summary>
    /// <param name="inputModel"></param>
    /// <returns>An updated list of notifications.</returns>
    /// <response code="200">User details updated successfully.</response>
    /// <response code="400">Invalid input data.</response>
    /// <response code="401">User is not authenticated.</response>
    [HttpPost(Name = "SetNotificationClicked")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IEnumerable<NotificationModel>>> SetNotificationClicked([FromBody] SetNotificationClickedInputModel inputModel)
    {
        var user = await GetCurrentUserAsync();
        if (user == null)
        {
            return Unauthorized();
        }

        await UserService.SetNotificationClickedAsync(inputModel.NotificationId);
        return Ok();
    }

    private async Task<UserProfileModel> BuildUserModel(UserModel user)
    {
        var projects = await _projectService.GetProjectsPagedAsync(1, 25, userId: user.Id);
        var proposals = await _proposalService.GetProposalsPagedAsync(1, 25, userId: user.Id);
        var publications = await _publicationService.GetPublicationsAsync(1, 25, userId: user.Id);
        var suggestions = await _suggestionService.GetSuggestionsPagedAsync(1, 25, userId: user.Id);

        return new UserProfileModel(
           user,
           projects.Items,
           proposals.Items,
           publications.Items,
           suggestions.Items);
    }

}
