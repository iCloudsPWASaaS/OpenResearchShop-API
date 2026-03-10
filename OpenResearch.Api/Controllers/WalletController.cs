using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OpenResearch.Api.Models;
using OpenResearch.Api.Models.Inputs;
using OpenResearch.Api.Services.Interfaces;

namespace OpenResearch.Api.Controllers;

[ApiController]
[Authorize]
[Route("[controller]/[action]")]
public class WalletController : BaseController
{
    private readonly ILogger<WalletController> _logger;

    public WalletController(
        ILogger<WalletController> logger,
        IUserService userService)
        : base(userService)
    {
        _logger = logger;
    }

    [HttpPost(Name = "AddFunds")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IEnumerable<JournalEntryModel>>> AddFunds([FromBody] FundTransferInputModel addFundsModel)
    {
        var user = await GetCurrentUserAsync();
        if (user.Id != addFundsModel.UserId)
        {
            return BadRequest("User is not authorized to access this account");
        }

        var createdTransactions = await UserService.AddFundsAsync(addFundsModel);

        return CreatedAtAction(
            nameof(AddFunds), new 
            { 
                keys = createdTransactions.Select(t => t.Id)
            },
            createdTransactions
        );
    }
}