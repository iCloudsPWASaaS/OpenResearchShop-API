using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OpenResearch.Api.Models;
using OpenResearch.Api.Services.Interfaces;

namespace OpenResearch.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("[controller]/[action]")]
    public class TopicController : BaseController
    {
        private readonly ILogger<TopicController> _logger;
        private readonly ITopicService _topicService;

        public TopicController(IUserService userService, ITopicService topicService, ILogger<TopicController> logger) : base(userService)
        {
            _topicService = topicService;
            _logger = logger;
        }

        [HttpGet(Name = "GetAllTopics")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IEnumerable<TopicModel>>> GetAllTopics()
        {
            var topics = await _topicService.GetAllTopicsAsync();

            return Ok(topics.OrderBy(t => t.TopicName));
        }

    }
}
