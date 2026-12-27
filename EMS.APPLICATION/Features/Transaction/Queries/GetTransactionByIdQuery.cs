using EMS.APPLICATION.Dtos;
using EMS.CORE.Common;
using EMS.CORE.Interfaces;
using MediatR;

namespace EMS.APPLICATION.Features.Transaction.Queries
{
    public record GetTransactionByIdQuery(Guid budgetId, Guid transactionId) : IRequest<Result<TransactionGetDto>>;

    public class GetTransactionByIdQueryHandler(ITransactionRepository transactionRepository) : IRequestHandler<GetTransactionByIdQuery, Result<TransactionGetDto>>
    {
        public async Task<Result<TransactionGetDto>> Handle(GetTransactionByIdQuery request, CancellationToken cancellationToken)
        {
            var result = await transactionRepository.GetTransactionByIdAsync(request.transactionId, request.budgetId);

            if (result == null)
            {
                return Result<TransactionGetDto>.Failure("Transaction not found.", ErrorType.NotFound);
            }

            return Result<TransactionGetDto>.Success(new TransactionGetDto
            {
                Id = result.Id,
                Name = result.Name,
                CreatedAt = result.CreatedAt,
                Category = result.Category,
                Amount = result.Amount
            });
        }
    }
}
