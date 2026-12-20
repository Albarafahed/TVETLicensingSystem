
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TVETLicensing.Application.DTO;
using TVETLicensing.Application.Interfaces.Service;
using TVETLicensing.Application.Requests;

namespace TVETLicensing.Api.Controllers
{
    [Authorize(Roles = "Admin,Staff,Viewer")]
    [Route("api/InstitutePrograms")]
    [ApiController]
    public sealed class InstituteProgramsController(
        IInstituteProgramService service) : ControllerBase
    {
        [HttpGet("All")]
        [ProducesResponseType(typeof(IReadOnlyList<InstituteProgramDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IReadOnlyList<InstituteProgramDto>>> GetAllAsync(
            [FromQuery] int? instituteId,
            CancellationToken ct)
        {
            if (instituteId.HasValue && instituteId.Value <= 0)
                return BadRequest($"Invalid Institute ID : {instituteId}");

            var items = await service.GetAllAsync(instituteId, ct);

            return Ok(items);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(InstituteProgramDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<InstituteProgramDto>> GetByIdAsync(
            int id,
            CancellationToken ct)
        {
            if (id <= 0)
                return BadRequest($"Invalid Institute Program ID : {id}");

            var item = await service.GetByIdAsync(id, ct);

            return item is null
                ? NotFound($"Institute Program with ID {id} not found.")
                : Ok(item);
        }

        [Authorize(Roles = "Admin,Staff")]
        [HttpPost]
        [ProducesResponseType(typeof(InstituteProgramDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<InstituteProgramDto>> CreateAsync(
            SaveInstituteProgramRequest request,
            CancellationToken ct)
        {
            var result = await service.CreateAsync(request, ct);

            if (!result.IsSuccess)
            {
                return StatusCode(result.StatusCode, new ProblemDetails
                {
                    Status = result.StatusCode,
                    Title = "Institute program creation failed",
                    Detail = result.Error
                });
            }

            return Ok(result.Data);
        }

        [Authorize(Roles = "Admin,Staff")]
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(InstituteProgramDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<InstituteProgramDto>> UpdateAsync(
            int id,
            SaveInstituteProgramRequest request,
            CancellationToken ct)
        {
            if (id <= 0)
                return BadRequest($"Invalid Institute Program ID : {id}");

            var updated = await service.UpdateAsync(id, request, ct);

            return updated is null
                ? NotFound($"Institute Program with ID {id} not found.")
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
                return BadRequest($"Invalid Institute Program ID : {id}");

            return await service.DeleteAsync(id, ct)
                ? Ok(new { Message = "Institute program deleted successfully." })
                : NotFound($"Institute Program with ID {id} not found.");
        }
    }
}
