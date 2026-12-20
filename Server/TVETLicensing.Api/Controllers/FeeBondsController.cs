
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TVETLicensing.Application.DTO;
using TVETLicensing.Application.Interfaces.Service;
using TVETLicensing.Application.Requests;

namespace TVETLicensing.Api.Controllers
{
    [Authorize(Roles = "Admin,Staff,Viewer")]
    [Route("api/FeeBonds")]
    [ApiController]
    public sealed class FeeBondsController(IFeeBondService service) : ControllerBase
    {
        [HttpGet("All")]
        [ProducesResponseType(typeof(IReadOnlyList<FeeBondDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IReadOnlyList<FeeBondDto>>> GetAllAsync(
            [FromQuery] int? instituteId,
            CancellationToken ct)
        {
            if (instituteId.HasValue && instituteId.Value <= 0)
                return BadRequest($"Invalid Institute ID : {instituteId}");

            var items = await service.GetAllAsync(instituteId, ct);

            return Ok(items);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(FeeBondDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<FeeBondDto>> GetByIdAsync(
            int id,
            CancellationToken ct)
        {
            if (id <= 0)
                return BadRequest($"Invalid Fee Bond ID : {id}");

            var item = await service.GetByIdAsync(id, ct);

            return item is null
                ? NotFound($"Fee Bond with ID {id} not found.")
                : Ok(item);
        }

        [Authorize(Roles = "Admin,Staff")]
        [HttpPost]
        [ProducesResponseType(typeof(FeeBondDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<FeeBondDto>> CreateAsync(
            SaveFeeBondRequest request,
            CancellationToken ct)
        {
            var created = await service.CreateAsync(request, ct);

            return Ok(created);
        }

        [Authorize(Roles = "Admin,Staff")]
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(FeeBondDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<FeeBondDto>> UpdateAsync(
            int id,
            SaveFeeBondRequest request,
            CancellationToken ct)
        {
            if (id <= 0)
                return BadRequest($"Invalid Fee Bond ID : {id}");

            var updated = await service.UpdateAsync(id, request, ct);

            return updated is null
                ? NotFound($"Fee Bond with ID {id} not found.")
                : Ok(updated);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> DeleteAsync(int id, CancellationToken ct)
        {
            if (id <= 0)
                return BadRequest($"Invalid Fee Bond ID : {id}");

            return await service.DeleteAsync(id, ct)
                ? Ok(new { Message = "Fee bond deleted successfully." })
                : NotFound($"Fee Bond with ID {id} not found.");
        }
    }
}
