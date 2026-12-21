using EMS.CORE.Entities;
using EMS.CORE.Enums;

namespace EMS.CORE.Interfaces
{
    public interface ITransactionRepository
    {
        Task<TransactionEntity> AddTransactionAsync(TransactionEntity entity);
        Task<TransactionEntity?> GetTransactionByIdAsync(Guid transactionId, Guid budgetId);
        Task<IEnumerable<TransactionEntity>> GetTransactionsByBudgetIdAsync(Guid budgetId, string? searchTerm, List<CategoryType> category, DateTime? dateFrom, DateTime? dateTo, decimal? amountFrom, decimal? amountTo, string? sortOrder);
        Task<bool> DeleteTransactionsAsync(Guid transactionId);
    }
}