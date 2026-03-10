using Microsoft.AspNetCore.Mvc;
using OpenResearch.Api.Models;
using OpenResearch.Api.Models.Inputs;
using OpenResearch.Api.Services.Interfaces;

namespace OpenResearch.Api.Controllers
{
    /// <summary>
    /// Controller responsible for handling user authentication operations including login, token refresh, and logout.
    /// </summary>
    /// <remarks>
    /// This controller manages the JWT-based authentication flow, working with Google OAuth tokens for initial authentication
    /// and handling the generation and refresh of access and refresh tokens.
    /// </remarks>
    [ApiController]
    [Route("[controller]/[action]")]
    public class AuthenticationController : BaseController
    {
        private readonly ILogger<AuthenticationController> _logger;
        private readonly IUserService _userService;
        private readonly IAuthenticationService _authenticationService;
       

        /// <summary>
        /// Initializes a new instance of the <see cref="AuthenticationController"/> class.
        /// </summary>
        /// <param name="logger">Logger for capturing diagnostic information.</param>
        /// <param name="userService">Service for user-related operations.</param>
        /// <param name="authenticationService">Service for authentication-related operations.</param>
        public AuthenticationController(
            ILogger<AuthenticationController> logger,
            IUserService userService,
            IAuthenticationService authenticationService
        )
            : base(userService)
        {
            _logger = logger;
            _userService = userService;
            _authenticationService = authenticationService;
        }

        /// <summary>
        /// Authenticates a user with a Google OAuth token and returns JWT tokens for the application.
        /// </summary>
        /// <param name="inputModel">The input model containing the Google OAuth token.</param>
        /// <returns>
        /// A model containing the access token and refresh token for the authenticated user.
        /// </returns>
        /// <response code="200">Login successful, returns JWT tokens.</response>
        /// <response code="400">Bad request if the token is missing or invalid.</response>
        [HttpPost(Name = "Login")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<JsonWebTokensModel>> Login([FromBody] JsonWebTokenInputModel inputModel)
        {
            if (string.IsNullOrWhiteSpace(inputModel.Token))
            {
                return BadRequest("Token is required");
            }

            try
            {
                var model = await _authenticationService.Login(inputModel);
                return Ok(model);
            }
            catch (ArgumentException)
            {
                return BadRequest("Could not create token");
            }
        }

        /// <summary>
        /// Refreshes the user's access token using a valid refresh token.
        /// </summary>
        /// <param name="inputModel">The input model containing the refresh token.</param>
        /// <returns>
        /// A model containing new access and refresh tokens.
        /// </returns>
        /// <response code="200">Token refresh successful, returns new JWT tokens.</response>
        /// <response code="400">Bad request if the token is missing.</response>
        /// <response code="401">Unauthorized if the refresh token is invalid or expired.</response>
        [HttpPost(Name = "RefreshToken")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<JsonWebTokensModel>> RefreshToken([FromBody] JsonWebTokenInputModel inputModel)
        {
            if (string.IsNullOrWhiteSpace(inputModel.Token))
            {
                return BadRequest("Token is required");
            }

            try
            {
                var model = await _authenticationService.RefreshToken(inputModel);
                return Ok(model);
            }
            catch (ArgumentException)
            {
                return Unauthorized("Invalid refresh token");
            }
        }

        /// <summary>
        /// Logs out the current user by invalidating their refresh token.
        /// </summary>
        /// <returns>A success response indicating the user has been logged out.</returns>
        /// <response code="200">Logout successful.</response>
        [HttpPost(Name = "Logout")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult> Logout()
        {
            var user = await GetCurrentUserAsync();
            await _userService.UpdateUserRefreshTokenAsync(user.Id, null);

            return Ok();
        }

    }
}
