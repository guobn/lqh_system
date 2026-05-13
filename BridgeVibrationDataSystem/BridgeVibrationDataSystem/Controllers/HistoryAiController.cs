using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BridgeVibrationDataSystem.Services;

namespace BridgeVibrationDataSystem.Controllers
{
    [ApiController]
    [Route("api/history-ai")]
    [Authorize]
    public class HistoryAiController : ControllerBase
    {
        private readonly IHistoryAiAnalysisService _historyAiAnalysisService;

        public HistoryAiController(IHistoryAiAnalysisService historyAiAnalysisService)
        {
            _historyAiAnalysisService = historyAiAnalysisService;
        }

        [HttpPost("analyze")]
        public async Task<IActionResult> Analyze([FromBody] HistoryAiAnalyzeRequest request)
        {
            return await ExecuteAsync(async (currentUserId, currentRoles) =>
            {
                var result = await _historyAiAnalysisService.AnalyzeAsync(request, currentUserId, currentRoles);
                return Ok(new { success = true, data = result });
            });
        }

        [HttpPost("follow-up")]
        public async Task<IActionResult> FollowUp([FromBody] HistoryAiFollowUpRequest request)
        {
            return await ExecuteAsync(async (currentUserId, currentRoles) =>
            {
                var result = await _historyAiAnalysisService.FollowUpAsync(request, currentUserId, currentRoles);
                return Ok(new { success = true, data = result });
            });
        }

        [HttpGet("session/{sessionId}")]
        public async Task<IActionResult> GetSession(string sessionId)
        {
            return await ExecuteAsync(async (currentUserId, currentRoles) =>
            {
                var result = await _historyAiAnalysisService.GetSessionAsync(sessionId, currentUserId, currentRoles);
                if (result == null)
                {
                    return NotFound(new { success = false, message = "分析会话不存在或已过期。" });
                }

                return Ok(new { success = true, data = result });
            });
        }

        [HttpGet("export/{sessionId}")]
        public async Task<IActionResult> Export(string sessionId)
        {
            return await ExecuteAsync(async (currentUserId, currentRoles) =>
            {
                var result = await _historyAiAnalysisService.ExportAsync(sessionId, currentUserId, currentRoles);
                return File(result.Content, result.ContentType, result.FileName);
            });
        }

        private async Task<IActionResult> ExecuteAsync(Func<int, IEnumerable<string>, Task<IActionResult>> action)
        {
            var userIdClaim = User.FindFirst(JwtRegisteredClaimNames.Sub)
                ?? User.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var currentUserId))
            {
                return Unauthorized(new { success = false, message = "当前登录状态无效，请重新登录。" });
            }

            var currentRoles = User.FindAll(ClaimTypes.Role).Select(item => item.Value);

            try
            {
                return await action(currentUserId, currentRoles);
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { success = false, message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { success = false, message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { success = false, message = ex.Message });
            }
        }
    }
}
