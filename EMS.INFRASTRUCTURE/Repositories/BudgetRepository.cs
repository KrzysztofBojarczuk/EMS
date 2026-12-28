using EMS.APPLICATION.Dtos;
using EMS.CORE.Interfaces;
using EMS.INFRASTRUCTURE.Data;
using Microsoft.EntityFrameworkCore;

namespace EMS.INFRASTRUCTURE.Repositories
{
    public class BudgetRepository(AppDbContext dbContext) : IBudgetRepository
    {
        public async Task<BudgetEntity> AddBudgetAsync(BudgetEntity entity)
        {
            entity.Id = Guid.NewGuid();
            dbContext.Budgets.Add(entity);

            await dbContext.SaveChangesAsync();

            return entity;
        }

        public async Task<BudgetEntity> GetUserBudgetAsync(string appUserId)
        {
            return await dbContext.Budgets.FirstOrDefaultAsync(x => x.AppUserId == appUserId);
        }

        public async Task<BudgetEntity> GetUserBudgetByIdAsync(Guid budgetId, string appUserId)
        {
            return await dbContext.Budgets.FirstOrDefaultAsync(x => x.Id == budgetId && x.AppUserId == appUserId);
        }

        public async Task<bool> DeleteBudgetAsync(Guid budgetId, string appUserId)
        {
            var budget = await dbContext.Budgets.FirstOrDefaultAsync(x => x.Id == budgetId && x.AppUserId == appUserId);

            if (budget is not null)
            {
                dbContext.Budgets.Remove(budget);

                return await dbContext.SaveChangesAsync() > 0;
            }

            return false;
        }
    }
}