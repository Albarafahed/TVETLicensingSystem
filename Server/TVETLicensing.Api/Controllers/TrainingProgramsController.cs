
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TVETLicensing.Application.DTO;
using TVETLicensing.Application.Interfaces.Service;
using TVETLicensing.Application.Requests;

namespace TVETLicensing.Api.Controllers
{
    [Authorize(Roles = "Admin,Staff,Viewer")]
    [Route("api/Programs")]
    [ApiController]
    public sealed class TrainingProgramsController(
        ITrainingProgramService service) : ControllerBase
    {
        [HttpGet("All", Name = "GetAllPrograms")]
        [ProducesResponseType(typeof(IReadOnlyList<TrainingProgramDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IReadOnlyList<TrainingProgramDto>>> GetAllAsync(
            CancellationToken ct)
        {
            var items = await service.GetAllAsync(ct);
            return Ok(items);
        }

        [HttpGet("{id:int}", Name = "GetProgramById")]
        [ProducesResponseType(typeof(TrainingProgramDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TrainingProgramDto>> GetByIdAsync(
            int id,
            CancellationToken ct)
        {
            if (id <= 0)
                return BadRequest($"Invalid Program ID : {id}");

            var item = await service.GetByIdAsync(id, ct);

            return item is null
                ? NotFound($"Program with ID {id} not found.")
                : Ok(item);
        }

        [Authorize(Roles = "Admin,Staff")]
        [HttpPost(Name = "CreateProgram")]
        [ProducesResponseType(typeof(TrainingProgramDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<TrainingProgramDto>> CreateAsync(
            SaveProgramRequest request,
            CancellationToken ct)
        {
            var created = await service.CreateAsync(request, ct);

            return CreatedAtRoute(
                "GetProgramById",
                new { id = created.ProgramId },
                created);
        }

        [Authorize(Roles = "Admin,Staff")]
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(TrainingProgramDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TrainingProgramDto>> UpdateAsync(
            int id,
            SaveProgramRequest request,
            CancellationToken ct)
        {
            if (id <= 0)
                return BadRequest($"Invalid Program ID : {id}");

            var updated = await service.UpdateAsync(id, request, ct);

            return updated is null
                ? NotFound($"Program with ID {id} not found.")
                : Ok(updated);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteAsync(
            int id,
            CancellationToken ct)
        {
            if (id <= 0)
                return BadRequest($"Invalid Program ID : {id}");

            return await service.DeleteAsync(id, ct)
                ? Ok(new {Message = $"Program with ID {id} deleted."})
                : NotFound($"Program with ID {id} not found.");
        }
    }
}
