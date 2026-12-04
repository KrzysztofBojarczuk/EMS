using EMS.APPLICATION.Dtos;
using EMS.CORE.Common;
using EMS.CORE.Entities;
using EMS.CORE.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace EMS.APPLICATION.Features.Budget.Queries
{
    public record GetBudgetByIdQuery(Guid budgetId, string userName) : IRequest<Result<BudgetGetDto>>;

    public class GetBudgetByIdQueryHandler(IBudgetRepository budgetRepository, UserManager<AppUserEntity> userManager) : IRequestHandler<GetBudgetByIdQuery, Result<BudgetGetDto>>
    {
        public async Task<Result<BudgetGetDto>> Handle(GetBudgetByIdQuery request, CancellationToken cancellationToken)
        {
            var appUser = await userManager.FindByNameAsync(request.userName);

            if (appUser == null)
            {
                return Result<BudgetGetDto>.Failure("User not found.");
            }

            var budget = await budgetRepository.GetBudgetByIdAsync(request.budgetId, appUser.Id);

            if (budget == null)
            {
                return Result<BudgetGetDto>.Failure("Budget not found.");
            }

            var budgetDto = new BudgetGetDto
            {
                Id = budget.Id,
                Budget = budget.Budget
            };

            return Result<BudgetGetDto>.Success(budgetDto);
        }
    }
}
