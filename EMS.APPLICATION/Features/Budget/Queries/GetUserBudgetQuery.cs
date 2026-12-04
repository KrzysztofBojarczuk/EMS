using EMS.APPLICATION.Dtos;
using EMS.CORE.Common;
using EMS.CORE.Entities;
using EMS.CORE.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace EMS.APPLICATION.Features.Budget.Queries
{
    public record GetUserBudgetQuery(string userName) : IRequest<Result<BudgetGetDto>>;

    public class GetUserBudgetQueryHandler(IBudgetRepository budgetRepository, UserManager<AppUserEntity> userManager) : IRequestHandler<GetUserBudgetQuery, Result<BudgetGetDto>>
    {
        public async Task<Result<BudgetGetDto>> Handle(GetUserBudgetQuery request, CancellationToken cancellationToken)
        {
            var appUser = await userManager.FindByNameAsync(request.userName);

            if (appUser == null)
            {
                return Result<BudgetGetDto>.Failure("User not found.");
            }

            var budget = await budgetRepository.GetUserBudgetAsync(appUser.Id);

            if (budget == null)
            {
                return Result<BudgetGetDto>.Failure("Budget not found.");
            }

            return Result<BudgetGetDto>.Success(new BudgetGetDto
            {
                Id = budget.Id,
                Budget = budget.Budget
            });
        }
    }
}
