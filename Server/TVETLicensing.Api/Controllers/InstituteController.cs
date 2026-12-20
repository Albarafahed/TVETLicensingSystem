using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TVETLicensing.Application.DTO;
using TVETLicensing.Application.Interfaces.Service;
using TVETLicensing.Application.Requests;

namespace TVETLicensing.Api.Controllers
{
    [Authorize(Roles = "Admin,Staff,Viewer")]

    [Route("api/Institutes")]
    [ApiController]
    public sealed class InstituteController(IInstituteService service) : ControllerBase
    {
        [HttpGet("All", Name = "GetAllInstitutes")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IReadOnlyList<InstituteDto>>> GetAllAsync(CancellationToken ct)
        {
            var items = await service.GetAllAsync(ct);
            if (items is null || !items.Any()) return Ok(new List<InstituteDto>());
            return Ok(items);
        }

        [HttpGet("{id:int}", Name = "GetInstituteById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<InstituteDto>> GetByIdAsync(int id, CancellationToken ct)
        {
            if (id <= 0) return BadRequest($"Invalid Institute ID : {id}");
            var item = await service.GetByIdAsync(id, ct);
            return item is null ? NotFound($"Institute with ID {id} not found.") : Ok(item);
        }
        [Authorize(Roles = "Admin,Staff")]

        [HttpPost("", Name = "CreateInstitute")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<InstituteDto>> CreateAsync(SaveInstituteRequest request, CancellationToken ct)
        {
            var created = await service.CreateAsync(request, ct);
            return CreatedAtRoute(
           "GetInstituteById",
           new { id = created.InstituteId },
           created);
        }

        [Authorize(Roles = "Admin,Staff")]

        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<InstituteDto>> UpdateAsync(int id, SaveInstituteRequest request, CancellationToken ct)
        {
            if (id <= 0) return BadRequest($"Invalid Institute ID : {id}");
            var updated = await service.UpdateAsync(id, request, ct);
            return updated is null ? NotFound($"Institute with ID {id} not found.") : Ok(updated);
        }
        [Authorize(Roles = "Admin")]

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> DeleteAsync(int id, CancellationToken ct)
        {
            if (id <= 0) return BadRequest($"Invalid Institute ID : {id}");

            return await service.DeleteAsync(id, ct) ? Ok(new { Message = $"Institute deleted successfully." }) : NotFound($"Institute with ID {id} not found.");
        }
    }
}
