using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using OpenResearch.Api.Models;
using OpenResearch.Api.Services.Interfaces;

namespace OpenResearch.Api.Controllers
{
    /// <summary>
    /// Base controller class providing common functionality for all application controllers.
    /// </summary>
    /// <remarks>
    /// This abstract class provides essential functionality for user identification and retrieval
    /// that can be used by all derived controllers. It serves as the foundation for the application's
    /// controller hierarchy.
    /// </remarks>
    public abstract class BaseController : ControllerBase
    {
        protected readonly IUserService UserService;

        /// <summary>
        /// Initializes a new instance of the <see cref="BaseController"/> class.
        /// </summary>
        /// <param name="userService">The user service for retrieving user information.</param>
        protected BaseController(IUserService userService)
        {
            UserService = userService;
        }

        /// <summary>
        /// Gets the full user entity for the currently authenticated user.
        /// </summary>
        /// <returns>A task that represents the asynchronous operation. The task result contains the current user entity.</returns>
        protected async Task<UserModel> GetCurrentUserAsync()
        {
            var userId = GetCurrentUserId();
            return await UserService.GetUserByIdAsync(userId);
        }

        /// <summary>
        /// Gets the ID of the currently authenticated user from the claims principal.
        /// </summary>
        /// <returns>The ID of the current user.</returns>
        protected Guid GetCurrentUserId()
        {
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
            {
                throw new InvalidOperationException("No user ID found in current claim");
            }

            return userId;
        }

    }
}
