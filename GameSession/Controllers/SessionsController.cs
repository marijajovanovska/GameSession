using GameSession.Service;
using GameSession.Service.Dto;
using Microsoft.AspNetCore.Mvc;

namespace GameSession.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    public class SessionsController(ISessionService sessionService) : ControllerBase
    {
        [HttpPost]
        public async Task<ActionResult<SessionDto>> StartAsync(CreateSessionDto session)
        {
            var response = await sessionService.CreateAsync(session);

            return Ok(response);
        }
    }
}