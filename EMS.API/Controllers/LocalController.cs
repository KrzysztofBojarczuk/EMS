using EMS.APPLICATION.Dtos;
using EMS.APPLICATION.Extensions;
using EMS.APPLICATION.Features.Local.Commands;
using EMS.APPLICATION.Features.Local.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LocalController(ISender sender) : ControllerBase
    {
        [HttpPost()]
        [Authorize(Roles = "User")]
        [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(LocalGetDto))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> AddLocalAsync([FromBody] LocalCreateDto localDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var userName = User.GetUsername();

            var result = await sender.Send(new AddLocalCommand(localDto, userName));

            return result.IsSuccess ? CreatedAtAction(actionName: nameof(GetUserLocalById), new { localId = result.Value.Id }, value: result.Value) : NotFound(result.Error);
        }

        [HttpGet("{localId}")]
        [Authorize(Roles = "User")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LocalGetDto))]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetUserLocalById([FromRoute] Guid localId)
        {
            var userName = User.GetUsername();

            var result = await sender.Send(new GetUserLocalByIdQuery(localId, userName));

            return result.IsSuccess ? Ok(result.Value) : NotFound(result.Error);
        }

        [HttpGet()]
        [Authorize(Roles = "User")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetUserLocalsAsync([FromQuery] int pageNumber, [FromQuery] int pageSize, [FromQuery] string searchTerm = null)
        {
            var userName = User.GetUsername();

            var result = await sender.Send(new GetUserLocalsQuery(userName, pageNumber, pageSize, searchTerm));

            return result.IsSuccess ? Ok(result.Value) : NotFound(result.Error);
        }

        [HttpPut("{localId}")]
        [Authorize(Roles = "User")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LocalGetDto))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateLocalAsync([FromRoute] Guid localId, [FromBody] LocalCreateDto updateLocalDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var userName = User.GetUsername();

            var result = await sender.Send(new UpdateLocalCommand(localId, userName, updateLocalDto));

            return result.IsSuccess ? Ok(result.Value) : NotFound(result.Error);
        }

        [HttpDelete("{localId}")]
        [Authorize(Roles = "User")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(bool))]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteLocalAsync([FromRoute] Guid localId)
        {
            var userName = User.GetUsername(); ;

            var result = await sender.Send(new DeleteLocalCommand(localId, userName));

            return result ? Ok(result) : NotFound(result);
        }
    }
}