
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TVETLicensing.Application.DTO;
using TVETLicensing.Application.Interfaces.Service;
using TVETLicensing.Application.Requests;

namespace TVETLicensing.Api.Controllers
{
    [Authorize]
    [Route("api/Users")]
    [ApiController]
    public sealed class UsersController(
        IUserService userService,
        ICurrentUserService currentUserService,
        IAuthorizationService authorizationService) : ControllerBase
    {
        [Authorize(Roles = "Admin")]
        [HttpGet("All", Name = "GetAllUser")]
        [ProducesResponseType(typeof(IReadOnlyList<UserDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<IReadOnlyList<UserDto>>> GetAllAsync(
            CancellationToken cancellationToken)
        {
            var items = await userService.GetAllAsync(cancellationToken);

            return Ok(items ?? new List<UserDto>());
        }

        [HttpGet("Me", Name = "GetMe")]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<UserDto>> GetMeAsync(
            CancellationToken cancellationToken)
        {
            if (currentUserService.UserId is not int uid)
                return Unauthorized();

            var user = await userService.GetByIdAsync(uid, cancellationToken);

            return user is null
                ? NotFound($"User with ID {uid} not found.")
                : Ok(user);
        }

        [HttpGet("{id:int}", Name = "GetUserById")]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<UserDto>> GetByIdAsync(
            int id,
            CancellationToken cancellationToken)
        {
            if (id <= 0)
                return BadRequest($"Invalid User ID : {id}");

            var authorizationResult = await authorizationService.AuthorizeAsync(
                User,
                id,
                "UserOwnerOrAdmin");

            if (!authorizationResult.Succeeded)
                return Forbid();

            var user = await userService.GetByIdAsync(id, cancellationToken);

            return user is null
                ? NotFound($"User with ID {id} not found.")
                : Ok(user);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<UserDto>> CreateAsync(
            SaveUserRequest request,
            CancellationToken cancellationToken)
        {
            var result = await userService.CreateAsync(request, cancellationToken);

            if (!result.IsSuccess)
            {
                return StatusCode(result.StatusCode, new ProblemDetails
                {
                    Status = result.StatusCode,
                    Title = "User creation failed",
                    Detail = result.Error
                });
            }

            return StatusCode(StatusCodes.Status201Created, result.Data);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<UserDto>> UpdateAsync(
            int id,
            SaveUserRequest request,
            CancellationToken cancellationToken)
        {
            if (id <= 0)
                return BadRequest($"Invalid User ID : {id}");

            if (currentUserService.UserId is not int uid)
                return Unauthorized();

            var authorizationResult = await authorizationService.AuthorizeAsync(
                User,
                id,
                "UserOwnerOrAdmin");

            if (!authorizationResult.Succeeded)
                return Forbid();

            var result = await userService.UpdateAsync(
                id,
                request,
                uid,
                currentUserService.Role ?? string.Empty,
                cancellationToken);

            if (!result.IsSuccess)
            {
                return StatusCode(result.StatusCode, new ProblemDetails
                {
                    Status = result.StatusCode,
                    Title = "User update failed",
                    Detail = result.Error
                });
            }

            return Ok(result.Data);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id:int}/Role")]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<UserDto>> UpdateRoleAsync(
            int id,
            UpdateUserRoleRequest request,
            CancellationToken cancellationToken)
        {
            if (id <= 0)
                return BadRequest($"Invalid User ID : {id}");

            var updated = await userService.UpdateRoleAsync(
                id,
                request,
                cancellationToken);

            return updated is null
                ? NotFound($"User with ID {id} not found.")
                : Ok(updated);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("{id:int}/ToggleActive")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ToggleActiveAsync(
            int id,
            CancellationToken cancellationToken)
        {
            if (id <= 0)
                return BadRequest($"Invalid User ID : {id}");

            return await userService.ToggleActiveAsync(id, cancellationToken)
                ? NoContent()
                : NotFound($"User with ID {id} not found.");
        }
    }
}
