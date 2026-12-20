
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TVETLicensing.Application.DTO;
using TVETLicensing.Application.Interfaces.Service;
using TVETLicensing.Application.Requests;

namespace TVETLicensing.Api.Controllers
{
    [Authorize(Roles = "Admin,Staff,Viewer")]
    [Route("api/Trainees")]
    [ApiController]
    public sealed class TraineesController(
        ITraineeService service,
        ICurrentUserService currentUserService,
        IAuditLogService auditLogService) : ControllerBase
    {
        [HttpGet("All")]
        [ProducesResponseType(typeof(IReadOnlyList<TraineeDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IReadOnlyList<TraineeDto>>> GetAllAsync(
            CancellationToken ct)
        {
            var items = await service.GetAllAsync(ct);

            return Ok(IsViewer()
                ? items.Select(MaskNationalNo).ToList()
                : items);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(TraineeDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TraineeDto>> GetByIdAsync(
            int id,
            CancellationToken ct)
        {
            if (id <= 0)
                return BadRequest($"Invalid Trainee ID : {id}");

            var item = await service.GetByIdAsync(id, ct);

            if (item is null)
                return NotFound($"Trainee with ID {id} not found.");

            return Ok(IsViewer() ? MaskNationalNo(item) : item);
        }

        [HttpGet("ByNationalNo/{nationalNo}")]
        [Authorize(Roles = "Admin,Staff")]
        [ProducesResponseType(typeof(TraineeDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TraineeDto>> GetByNationalNoAsync(
    string nationalNo,
    CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(nationalNo))
                return BadRequest("National number is required.");

            var item = await service.GetByNationalNoAsync(nationalNo, ct);

            await auditLogService.LogAsync(
                currentUserService.UserId,
                "NationalNoLookup",
                "Trainee",
                item?.TraineeId.ToString(),
                item is null ? "NotFound" : "Success",
                null,
                ct);

            if (item is null)
                return NotFound("Trainee with the specified national number was not found.");

            return Ok(item);
        }
        private bool IsViewer() =>
            string.Equals(
                currentUserService.Role,
                "Viewer",
                StringComparison.OrdinalIgnoreCase);

        private static TraineeDto MaskNationalNo(TraineeDto dto)
        {
            var value = dto.NationalNo ?? string.Empty;

            var masked = value.Length <= 4
                ? new string('*', value.Length)
                : new string('*', value.Length - 4) + value[^4..];

            return new TraineeDto
            {
                TraineeId = dto.TraineeId,
                NationalNo = masked,
                FullName = dto.FullName,
                Address = dto.Address,
                Phone = dto.Phone
            };
        }

        [Authorize(Roles = "Admin,Staff")]
        [HttpPost]
        [ProducesResponseType(typeof(TraineeDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<TraineeDto>> CreateAsync(
            SaveTraineeRequest request,
            CancellationToken ct)
        {
            var created = await service.CreateAsync(request, ct);

            return StatusCode(StatusCodes.Status201Created, created);
        }

        [Authorize(Roles = "Admin,Staff")]
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(TraineeDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TraineeDto>> UpdateAsync(
            int id,
            SaveTraineeRequest request,
            CancellationToken ct)
        {
            if (id <= 0)
                return BadRequest($"Invalid Trainee ID : {id}");

            var updated = await service.UpdateAsync(id, request, ct);

            return updated is null
                ? NotFound($"Trainee with ID {id} not found.")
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
                return BadRequest($"Invalid Trainee ID : {id}");

            return await service.DeleteAsync(id, ct)
                ? Ok(new { Message = "Trainee deleted successfully." })
                : NotFound($"Trainee with ID {id} not found.");
        }
    }
}
