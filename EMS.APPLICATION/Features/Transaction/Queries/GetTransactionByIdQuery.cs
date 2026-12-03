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
            var transaction = await transactionRepository.GetTransactionByIdAsync(request.transactionId, request.budgetId);

            if (transaction == null)
            {
                return Result<TransactionGetDto>.Failure("Transaction not found.");
            }

            var transactionDto = new TransactionGetDto
            {
                Id = transaction.Id,
                Name = transaction.Name,
                CreatedAt = transaction.CreatedAt,
                Category = transaction.Category,
                Amount = transaction.Amount
            };

            return Result<TransactionGetDto>.Success(transactionDto);
        }
    }
}
