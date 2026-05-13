using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IService;

namespace BridgeVibrationDataSystem.Controllers
{
    [ApiController]
    [Route("api/bridge-analysis")]
    [Authorize]
    public class BridgeAnalysisController : ControllerBase
    {
        private readonly IBridgeAnalysisService _bridgeAnalysisService;

        public BridgeAnalysisController(IBridgeAnalysisService bridgeAnalysisService)
        {
            _bridgeAnalysisService = bridgeAnalysisService;
        }

        [HttpGet("types")]
        public async Task<IActionResult> GetTypes()
        {
            var result = await _bridgeAnalysisService.GetAnalysisTypeOptionsAsync();
            return Ok(new { success = true, data = result });
        }

        [HttpGet]
        public async Task<IActionResult> GetList([FromQuery] BridgeAnalysisQueryRequest request)
        {
            return await ExecuteAsync(async (currentUserId, currentRoles) =>
            {
                var result = await _bridgeAnalysisService.GetListAsync(request, currentUserId, currentRoles);
                return Ok(new { success = true, data = result });
            });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            return await ExecuteAsync(async (currentUserId, currentRoles) =>
            {
                var result = await _bridgeAnalysisService.GetByIdAsync(id, currentUserId, currentRoles);
                if (result == null)
                {
                    return NotFound(new { success = false, message = "分析记录不存在。" });
                }

                return Ok(new { success = true, data = result });
            });
        }

        [HttpGet("{id}/export")]
        public async Task<IActionResult> Export(int id)
        {
            return await ExecuteAsync(async (currentUserId, currentRoles) =>
            {
                var result = await _bridgeAnalysisService.ExportAsync(id, currentUserId, currentRoles);
                return File(result.Content, result.ContentType, result.FileName);
            });
        }

        [HttpGet("bridge/{bridgeId}")]
        public async Task<IActionResult> GetByBridgeId(int bridgeId, [FromQuery] BridgeAnalysisQueryRequest request)
        {
            return await ExecuteAsync(async (currentUserId, currentRoles) =>
            {
                var result = await _bridgeAnalysisService.GetByBridgeIdAsync(bridgeId, request, currentUserId, currentRoles);
                return Ok(new { success = true, data = result });
            });
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] BridgeAnalysisCreateRequest request)
        {
            return await ExecuteAsync(async (currentUserId, currentRoles) =>
            {
                var result = await _bridgeAnalysisService.CreateAsync(request, currentUserId, currentRoles);
                return Ok(new { success = true, message = "分析记录创建成功。", data = result });
            });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] BridgeAnalysisUpdateRequest request)
        {
            return await ExecuteAsync(async (currentUserId, currentRoles) =>
            {
                var result = await _bridgeAnalysisService.UpdateAsync(id, request, currentUserId, currentRoles);
                return Ok(new { success = true, message = "分析记录更新成功。", data = result });
            });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            return await ExecuteAsync(async (currentUserId, currentRoles) =>
            {
                await _bridgeAnalysisService.DeleteAsync(id, currentUserId, currentRoles);
                return Ok(new { success = true, message = "分析记录删除成功。" });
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
        }
    }
}
