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
public class SuggestionController : BaseController
{
    private readonly ILogger<SuggestionController> _logger;
    private readonly ISuggestionService _suggestionService;

    public SuggestionController(
        ILogger<SuggestionController> logger,
        ISuggestionService suggestionService,
        IUserService userService)
            : base(userService)
    {
        _logger = logger;
        _suggestionService = suggestionService;
    }

    [HttpPost(Name = "CreateSuggestion")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> CreateSuggestion([FromBody] SuggestionInputModel suggestion)
    {
        var user = await GetCurrentUserAsync();

        var createdSuggestion = await _suggestionService.CreateSuggestionAsync(suggestion, user.Id);
        if (createdSuggestion == null)
        {
            return BadRequest($"{nameof(Suggestion)} could not be created.");
        }

        return CreatedAtAction(nameof(CreateSuggestion), new { id = createdSuggestion.Id }, createdSuggestion);
    }

    [HttpGet(Name = "GetSuggestion")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SuggestionModel>> GetSuggestion([FromQuery] Guid suggestionId)
    {
        try
        {
            var suggestion = await _suggestionService.GetSuggestionByIdAsync(suggestionId);
            return Ok(suggestion);
        }
        catch (NotFoundException nfEx)
        {
            return NotFound(nfEx.Message);
        }
    }

    [HttpGet(Name = "GetSuggestions")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedItems<SuggestionModel>>> GetSuggestions([FromQuery]
        int pageNumber,
        int pageSize,
        string? searchText = null,
        Guid? userId = null
    )
    {
        var suggestions = await _suggestionService.GetSuggestionsPagedAsync(pageNumber, pageSize, searchText, userId);
        return Ok(suggestions);
    }
}
