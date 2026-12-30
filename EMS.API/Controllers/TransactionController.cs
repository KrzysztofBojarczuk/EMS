using EMS.APPLICATION.Dtos;
using EMS.APPLICATION.Extensions;
using EMS.APPLICATION.Features.Transaction.Commands;
using EMS.APPLICATION.Features.Transaction.Queries;
using EMS.CORE.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransactionController(ISender sender) : ControllerBase
    {
        [HttpPost("{budgetId}")]
        [Authorize(Roles = "User")]
        [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(TransactionGetDto))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> AddTransactionAsync([FromRoute] Guid budgetId, [FromBody] TransactionCreateDto transactionDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var userName = User.GetUsername();

            var result = await sender.Send(new AddTransactionCommand(transactionDto, budgetId, userName));

            return result.IsSuccess ? CreatedAtAction(nameof(GetTransactionById), new { budgetId, transactionId = result.Value.Id }, result.Value) : NotFound(result.Error);
        }

        [HttpGet("{budgetId}/{transactionId}")]
        [Authorize(Roles = "User")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(TransactionGetDto))]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetTransactionById([FromRoute] Guid budgetId, [FromRoute] Guid transactionId)
        {
            var result = await sender.Send(new GetTransactionByIdQuery(budgetId, transactionId));

            return result.IsSuccess ? Ok(result.Value) : NotFound(result.Error);
        }

        [HttpGet("{budgetId}")]
        [Authorize(Roles = "User")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetTransactionsByBudgetId([FromRoute] Guid budgetId, [FromQuery] string? searchTerm = null, [FromQuery] List<CategoryType>? category = null, [FromQuery] DateTime? dateFrom = null, [FromQuery] DateTime? dateTo = null, [FromQuery] decimal? amountFrom = null, [FromQuery] decimal? amountTo = null, [FromQuery] string? sortOrder = null)
        {
            var result = await sender.Send(new GetTransactionsByBudgetIdQuery(budgetId, searchTerm, category, dateFrom, dateTo, amountFrom, amountTo, sortOrder));

            return result.IsSuccess ? Ok(result.Value) : NotFound(result.Error);
        }

        [HttpDelete("{transactionId}")]
        [Authorize(Roles = "User")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(bool))]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteTransactionAsync([FromRoute] Guid transactionId)
        {
            var userName = User.GetUsername();

            var result = await sender.Send(new DeleteTransactionCommand(transactionId, userName));

            return result ? Ok(result) : NotFound(result);
        }
    }
}