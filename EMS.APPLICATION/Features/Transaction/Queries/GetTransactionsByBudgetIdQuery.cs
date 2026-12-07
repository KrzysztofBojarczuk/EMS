using EMS.APPLICATION.Dtos;
using EMS.CORE.Common;
using EMS.CORE.Enums;
using EMS.CORE.Interfaces;
using MediatR;

namespace EMS.APPLICATION.Features.Transaction.Queries
{
    public record GetTransactionsByBudgetIdQuery(Guid budgetId, string? searchTerm, List<CategoryType>? category, DateTime? dateFrom, DateTime? dateTo, decimal? amountFrom, decimal? amountTo, string? sortOrder) : IRequest<Result<IEnumerable<TransactionGetDto>>>;

    public class GetTransactionsByBudgetIdQueryHandler(ITransactionRepository transactionRepository) : IRequestHandler<GetTransactionsByBudgetIdQuery, Result<IEnumerable<TransactionGetDto>>>
    {
        public async Task<Result<IEnumerable<TransactionGetDto>>> Handle(GetTransactionsByBudgetIdQuery request, CancellationToken cancellationToken)
        {
            var result = await transactionRepository.GetTransactionsByBudgetIdAsync(request.budgetId, request.searchTerm, request.category, request.dateFrom, request.dateTo, request.amountFrom, request.amountTo, request.sortOrder);

            return Result<IEnumerable<TransactionGetDto>>.Success(result.Select(transaction => new TransactionGetDto
            {
                Id = transaction.Id,
                Name = transaction.Name,
                CreatedAt = transaction.CreatedAt,
                Category = transaction.Category,
                Amount = transaction.Amount
            }).ToList()
            );
        }
    }
}