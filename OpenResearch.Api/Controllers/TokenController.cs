using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OpenResearch.Api.Models;
using OpenResearch.Api.Services.Interfaces;

namespace OpenResearch.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("[controller]/[action]")]
    public class TokenController : BaseController
    {
        private readonly ILogger<TokenController> _logger;
        private readonly ITokenService _tokenService;

        public TokenController(IUserService userService, ITokenService tokenService, ILogger<TokenController> logger) : base(userService)
        {
            _tokenService = tokenService;
            _logger = logger;
        }

        [HttpGet(Name = "GetTokens")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IEnumerable<TokenModel>>> GetAllTokens([FromQuery] Guid? userId = null)
        {
            var tokens = await _tokenService.GetTokensAsync(userId);
            return Ok(tokens);
        }
    }
}
