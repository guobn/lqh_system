using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Entity.Models;
using System.IService;
using System.Security.Claims;

namespace BridgeVibrationDataSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class BridgeController : ControllerBase
    {
        private readonly IBridgeService _bridgeService;

        public BridgeController(IBridgeService bridgeService)
        {
            _bridgeService = bridgeService;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll()
        {
            var bridges = await _bridgeService.GetAllBridgesAsync();
            var bridgeDtos = bridges.Select(item => new BridgeDto
            {
                BridgeId = item.BridgeId,
                BridgeName = item.BridgeName,
                Location = item.Location,
                BridgeType = item.BridgeType,
                Length = item.Length,
                Width = item.Width,
                Description = item.Description,
                CreatedAt = item.CreatedAt,
                ConstructionYear = item.ConstructionYear,
                SensorCount = item.Sensors?.Count ?? 0
            });

            return Ok(new { success = true, data = bridgeDtos });
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(int id)
        {
            var bridge = await _bridgeService.GetBridgeByIdAsync(id);
            if (bridge == null)
            {
                return NotFound(new { success = false, message = "桥梁不存在。" });
            }

            return Ok(new { success = true, data = bridge });
        }

        [HttpGet("{id}/sensors")]
        public async Task<IActionResult> GetWithSensors(int id)
        {
            var bridge = await _bridgeService.GetBridgeWithSensorsAsync(id);
            if (bridge == null)
            {
                return NotFound(new { success = false, message = "桥梁不存在。" });
            }

            return Ok(new { success = true, data = bridge });
        }

        [HttpGet("{id}/statistics")]
        public async Task<IActionResult> GetStatistics(int id)
        {
            try
            {
                var statistics = await _bridgeService.GetBridgeStatisticsAsync(id);
                return Ok(new { success = true, data = statistics });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpGet("{id}/overview")]
        public async Task<IActionResult> GetOverview(int id)
        {
            try
            {
                var currentRoles = User.FindAll(ClaimTypes.Role).Select(item => item.Value);
                var result = await _bridgeService.GetBridgeOverviewAsync(id, currentRoles);
                return Ok(new { success = true, data = result });
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { success = false, message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] BridgeRequest request)
        {
            try
            {
                if (!IsAdmin())
                {
                    return Forbid();
                }

                var bridge = new Bridge
                {
                    BridgeName = request.BridgeName,
                    Location = request.Location,
                    BridgeType = request.BridgeType,
                    ConstructionYear = request.ConstructionYear,
                    Description = request.Description,
                    Length = request.Length ?? 0,
                    Width = request.Width ?? 0,
                    NaturalFrequency = request.NaturalFrequency ?? 2.5m,
                    DampingRatio = request.DampingRatio ?? 0.02m,
                    ThermalExpansion = request.ThermalExpansion ?? 1.2e-5m,
                    RoughnessCoeff = request.RoughnessCoeff ?? 0.5m,
                    MaxDisplacement = request.MaxDisplacement ?? 50m,
                    MaxStrain = request.MaxStrain ?? 1000m,
                    FrequencyLowerBound = request.FrequencyLowerBound ?? 0.5m,
                    FrequencyUpperBound = request.FrequencyUpperBound ?? 10m,
                    MaxAcceleration = request.MaxAcceleration ?? 0.2m,
                    MinTemperature = request.MinTemperature ?? -20m,
                    MaxTemperature = request.MaxTemperature ?? 50m,
                    MinHumidity = request.MinHumidity ?? 10m,
                    MaxHumidity = request.MaxHumidity ?? 90m,
                    MaxWindSpeed = request.MaxWindSpeed ?? 30m,
                    MaxVehicleCount = request.MaxVehicleCount ?? 1000,
                    MaxAvgSpeed = request.MaxAvgSpeed ?? 60m,
                    MaxTrafficIntensity = request.MaxTrafficIntensity ?? 500
                };

                var created = await _bridgeService.CreateBridgeAsync(bridge);
                return CreatedAtAction(nameof(GetById), new { id = created.BridgeId }, new { success = true, data = created });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] BridgeRequest request)
        {
            if (!IsAdmin())
            {
                return Forbid();
            }

            if (request.BridgeId == null || id != request.BridgeId)
            {
                return BadRequest(new { success = false, message = "ID 不一致。" });
            }

            var bridge = new Bridge
            {
                BridgeId = request.BridgeId.Value,
                BridgeName = request.BridgeName,
                Location = request.Location,
                BridgeType = request.BridgeType,
                ConstructionYear = request.ConstructionYear,
                Description = request.Description,
                Length = request.Length ?? 0,
                Width = request.Width ?? 0,
                NaturalFrequency = request.NaturalFrequency ?? 2.5m,
                DampingRatio = request.DampingRatio ?? 0.02m,
                ThermalExpansion = request.ThermalExpansion ?? 1.2e-5m,
                RoughnessCoeff = request.RoughnessCoeff ?? 0.5m,
                MaxDisplacement = request.MaxDisplacement ?? 50m,
                MaxStrain = request.MaxStrain ?? 1000m,
                FrequencyLowerBound = request.FrequencyLowerBound ?? 0.5m,
                FrequencyUpperBound = request.FrequencyUpperBound ?? 10m,
                MaxAcceleration = request.MaxAcceleration ?? 0.2m,
                MinTemperature = request.MinTemperature ?? -20m,
                MaxTemperature = request.MaxTemperature ?? 50m,
                MinHumidity = request.MinHumidity ?? 10m,
                MaxHumidity = request.MaxHumidity ?? 90m,
                MaxWindSpeed = request.MaxWindSpeed ?? 30m,
                MaxVehicleCount = request.MaxVehicleCount ?? 1000,
                MaxAvgSpeed = request.MaxAvgSpeed ?? 60m,
                MaxTrafficIntensity = request.MaxTrafficIntensity ?? 500
            };

            var result = await _bridgeService.UpdateBridgeAsync(bridge);
            if (!result)
            {
                return NotFound(new { success = false, message = "桥梁不存在。" });
            }

            return Ok(new { success = true, message = "更新成功" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (!IsAdmin())
            {
                return Forbid();
            }

            var result = await _bridgeService.DeleteBridgeAsync(id);
            if (!result)
            {
                return NotFound(new { success = false, message = "桥梁不存在。" });
            }

            return Ok(new { success = true, message = "删除成功" });
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string keyword)
        {
            var bridges = await _bridgeService.SearchBridgesAsync(keyword);
            return Ok(new { success = true, data = bridges });
        }

        private bool IsAdmin()
        {
            var roles = User.FindAll(ClaimTypes.Role).Select(item => item.Value);
            return roles.Contains("系统管理员") || roles.Contains("Administrator") || roles.Contains("SystemAdmin");
        }
    }

    public class BridgeDto
    {
        public int BridgeId { get; set; }
        public string BridgeName { get; set; } = string.Empty;
        public string? Location { get; set; }
        public string? BridgeType { get; set; }
        public decimal Length { get; set; }
        public decimal Width { get; set; }
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public int? ConstructionYear { get; set; }
        public int SensorCount { get; set; }
    }

    public class BridgeRequest
    {
        public int? BridgeId { get; set; }
        public string BridgeName { get; set; } = string.Empty;
        public string? Location { get; set; }
        public string? BridgeType { get; set; }
        public int? ConstructionYear { get; set; }
        public string? Description { get; set; }
        public decimal? Length { get; set; }
        public decimal? Width { get; set; }
        public decimal? NaturalFrequency { get; set; }
        public decimal? DampingRatio { get; set; }
        public decimal? ThermalExpansion { get; set; }
        public decimal? RoughnessCoeff { get; set; }
        public decimal? MaxDisplacement { get; set; }
        public decimal? MaxStrain { get; set; }
        public decimal? FrequencyLowerBound { get; set; }
        public decimal? FrequencyUpperBound { get; set; }
        public decimal? MaxAcceleration { get; set; }
        public decimal? MinTemperature { get; set; }
        public decimal? MaxTemperature { get; set; }
        public decimal? MinHumidity { get; set; }
        public decimal? MaxHumidity { get; set; }
        public decimal? MaxWindSpeed { get; set; }
        public int? MaxVehicleCount { get; set; }
        public decimal? MaxAvgSpeed { get; set; }
        public int? MaxTrafficIntensity { get; set; }
    }
}
