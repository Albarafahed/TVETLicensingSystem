
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TVETLicensing.Application.DTO;
using TVETLicensing.Application.Interfaces.Service;
using TVETLicensing.Application.Requests;

namespace TVETLicensing.Api.Controllers
{
    [Authorize(Roles = "Admin,Staff,Viewer")]
    [Route("api/Enrollments")]
    [ApiController]
    public sealed class EnrollmentsController(IEnrollmentService service) : ControllerBase
    {
        [HttpGet("All")]
        [ProducesResponseType(typeof(IReadOnlyList<EnrollmentDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IReadOnlyList<EnrollmentDto>>> GetAllAsync(
            [FromQuery] int? instituteId,
            [FromQuery] int? traineeId,
            CancellationToken ct)
        {
            if (instituteId.HasValue && instituteId.Value <= 0)
                return BadRequest($"Invalid Institute ID : {instituteId}");

            if (traineeId.HasValue && traineeId.Value <= 0)
                return BadRequest($"Invalid Trainee ID : {traineeId}");

            var items = await service.GetAllAsync(instituteId, traineeId, ct);

            return Ok(items);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(EnrollmentDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<EnrollmentDto>> GetByIdAsync(
            int id,
            CancellationToken ct)
        {
            if (id <= 0)
                return BadRequest($"Invalid Enrollment ID : {id}");

            var item = await service.GetByIdAsync(id, ct);

            return item is null
                ? NotFound($"Enrollment with ID {id} not found.")
                : Ok(item);
        }

        [Authorize(Roles = "Admin,Staff")]
        [HttpPost]
        [ProducesResponseType(typeof(EnrollmentDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<EnrollmentDto>> CreateAsync(
            SaveEnrollmentRequest request,
            CancellationToken ct)
        {
            var created = await service.CreateAsync(request, ct);

            return Ok(created);
        }

        [Authorize(Roles = "Admin,Staff")]
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(EnrollmentDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<EnrollmentDto>> UpdateAsync(
            int id,
            SaveEnrollmentRequest request,
            CancellationToken ct)
        {
            if (id <= 0)
                return BadRequest($"Invalid Enrollment ID : {id}");

            var updated = await service.UpdateAsync(id, request, ct);

            return updated is null
                ? NotFound($"Enrollment with ID {id} not found.")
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
                return BadRequest($"Invalid Enrollment ID : {id}");

            return await service.DeleteAsync(id, ct)
                ? Ok(new { Message = "Enrollment deleted successfully." })
                : NotFound($"Enrollment with ID {id} not found.");
        }
    }
}
