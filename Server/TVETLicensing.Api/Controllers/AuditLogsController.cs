
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TVETLicensing.Application.DTO;
using TVETLicensing.Application.Interfaces.Service;

namespace TVETLicensing.Api.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("api/AuditLogs")]
    [ApiController]
    public sealed class AuditLogsController(IAuditLogService auditLogService) : ControllerBase
    {
        [HttpGet("Latest")]
        [ProducesResponseType(typeof(IReadOnlyList<AuditLogDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IReadOnlyList<AuditLogDto>>> GetLatestAsync(
            [FromQuery] int count = 100,
            CancellationToken cancellationToken = default)
        {
            var items = await auditLogService.GetLatestAsync(
                Math.Clamp(count, 1, 500),
                cancellationToken);

            return Ok(items);
        }
    }
}
