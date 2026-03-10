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
public class ProjectController: BaseController
{
    private readonly ILogger<ProjectController> _logger;
    private readonly IProjectService _projectService;

    public ProjectController(
        ILogger<ProjectController> logger, 
        IProjectService projectService, 
        IUserService userService)
            : base(userService)
    {
        _logger = logger;
        _projectService = projectService;
    }

    [HttpPost(Name = "CreateProject")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ProjectModel>> CreateProject([FromBody] ProjectInputModel project)
    {
        try
        {
            var user = await GetCurrentUserAsync();

            var createdProject = await _projectService.CreateProjectAsync(project, user.Id);
            if (createdProject == null)
            {
                return BadRequest($"Failed to create {nameof(Project)}.");
            }

            return CreatedAtAction(nameof(GetProject), new { projectId = createdProject.Id }, createdProject);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while creating project");
            return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred while creating the project.");
        }
    }

    [HttpGet(Name = "GetProject")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProjectModel>> GetProject([FromQuery] Guid projectId)
    {
        try
        {
            var project = await _projectService.GetProjectByIdAsync(projectId);
            return Ok(project);
        }
        catch (NotFoundException nfEx)
        {
            return NotFound(nfEx.Message);
        }
    }

    [HttpGet(Name = "GetProjects")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedItems<Project>>> GetProjects([FromQuery]
        int pageNumber,
        int pageSize,
        string? searchText = null,
        Guid? userId = null)
    {
        var projects = await _projectService.GetProjectsPagedAsync(pageNumber, pageSize, searchText, userId);
        return Ok(projects);
    }

    [HttpGet(Name = "GetUserProjects")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<PagedItems<Project>>> GetUserProjects([FromQuery] int pageNumber, int pageSize)
    {
        var user = await GetCurrentUserAsync();

        var projects = await _projectService.GetProjectsPagedAsync(pageNumber, pageSize, userId: user.Id);
        return Ok(projects);
    }
}
