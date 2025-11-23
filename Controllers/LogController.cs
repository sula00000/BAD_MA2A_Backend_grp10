using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BAD_MA2A_Solution_grp10.Services;

namespace BAD_MA2A_Solution_grp10.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]  // KUN Admin må se logs
    public class LogsController : ControllerBase
    {
        private readonly LogService _logService;

        public LogsController(LogService logService)
        {
            _logService = logService;
        }

        [HttpGet]
        public async Task<IActionResult> GetLogs(
            [FromQuery] string? user,
            [FromQuery] DateTime? from,
            [FromQuery] DateTime? to,
            [FromQuery] string? operation)
        {
            var logs = await _logService.SearchAsync(user, from, to, operation);
            return Ok(logs);
        }
    }
}
