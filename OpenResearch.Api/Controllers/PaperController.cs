using System.Reflection.Metadata.Ecma335;
using System.Text.Json;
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
public class PaperController : BaseController
{
    private readonly ILogger<PaperController> _logger;
    private readonly IPaperService _paperService;

    public PaperController(
        ILogger<PaperController> logger,
        IPaperService paperService,
        IUserService userService)
            : base(userService)
    {
        _logger = logger;
        _paperService = paperService;
    }

    [HttpPost(Name = "SubmitPaper")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult> SubmitPaper(IFormFile file, [FromForm] string formData)
    {
        if (file == null)
        {
            return BadRequest($"{nameof(file)} is required.");
        }

        PaperInputModel? paperModel = null;
        if (!string.IsNullOrEmpty(formData))
        {
            paperModel = JsonSerializer.Deserialize<PaperInputModel>(formData);
        }

        if (paperModel == null)
        {
            return BadRequest($"{nameof(formData)} is required.");
        }

        var user = await GetCurrentUserAsync();

        var createdPaper = await _paperService.CreatePaperAsync(file, paperModel, user);
        if (createdPaper == null)
        {
            return BadRequest($"{nameof(Paper)} could not be created.");
        }

        return CreatedAtAction(nameof(SubmitPaper), new { id = createdPaper.Id }, createdPaper);
    }

    [HttpGet(Name = "GetPaper")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PaperModel>> GetPaper([FromQuery] Guid paperId)
    {
        try
        {
            var paper = await _paperService.GetPaperByIdAsync(paperId);
            return Ok(paper);
        }
        catch (NotFoundException nfEx)
        {
            return NotFound(nfEx.Message);
        }
    }

    [HttpGet(Name = "GetPapers")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedItems<PaperModel>>> GetPapers([FromQuery]
        int pageNumber,
        int pageSize,
        string? searchText = null,
        Guid? projectId = null,
        Guid? userId = null)
    {
        var papers = await _paperService.GetPapersPagedAsync(pageNumber, pageSize, searchText, projectId, userId);
        return Ok(papers);
    }
}
