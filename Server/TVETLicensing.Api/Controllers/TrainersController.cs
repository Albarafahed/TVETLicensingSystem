
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TVETLicensing.Application.DTO;
using TVETLicensing.Application.Interfaces.Service;
using TVETLicensing.Application.Requests;

namespace TVETLicensing.Api.Controllers
{
    [Authorize(Roles = "Admin,Staff,Viewer")]
    [Route("api/Trainers")]
    [ApiController]
    public sealed class TrainersController(ITrainerService service) : ControllerBase
    {
        [HttpGet("All")]
        [ProducesResponseType(typeof(IReadOnlyList<TrainerDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IReadOnlyList<TrainerDto>>> GetAllAsync(
            [FromQuery] int? instituteId,
            CancellationToken ct)
        {
            if (instituteId.HasValue && instituteId.Value <= 0)
                return BadRequest($"Invalid Institute ID : {instituteId}");

            var items = await service.GetAllAsync(instituteId, ct);

            return Ok(items);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(TrainerDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TrainerDto>> GetByIdAsync(
            int id,
            CancellationToken ct)
        {
            if (id <= 0)
                return BadRequest($"Invalid Trainer ID : {id}");

            var item = await service.GetByIdAsync(id, ct);

            return item is null
                ? NotFound($"Trainer with ID {id} not found.")
                : Ok(item);
        }

        [Authorize(Roles = "Admin,Staff")]
        [HttpPost]
        [ProducesResponseType(typeof(TrainerDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<TrainerDto>> CreateAsync(
            SaveTrainerRequest request,
            CancellationToken ct)
        {
            var created = await service.CreateAsync(request, ct);

            return StatusCode(StatusCodes.Status201Created, created);
        }

        [Authorize(Roles = "Admin,Staff")]
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(TrainerDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TrainerDto>> UpdateAsync(
            int id,
            SaveTrainerRequest request,
            CancellationToken ct)
        {
            if (id <= 0)
                return BadRequest($"Invalid Trainer ID : {id}");

            var updated = await service.UpdateAsync(id, request, ct);

            return updated is null
                ? NotFound($"Trainer with ID {id} not found.")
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
                return BadRequest($"Invalid Trainer ID : {id}");

            return await service.DeleteAsync(id, ct)
                ? Ok(new { Message = $"Trainer with ID {id} deleted successfully." })
                : NotFound($"Trainer with ID {id} not found.");
        }
    }
}
