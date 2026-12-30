using EMS.APPLICATION.Dtos;
using EMS.CORE.Common;
using EMS.CORE.Entities;
using EMS.CORE.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace EMS.APPLICATION.Features.Budget.Commands
{
    public record AddBudgetCommand(BudgetCreateDto budget, string userName) : IRequest<Result<BudgetGetDto>>;

    public class AddBudgetCommandHandler(IBudgetRepository budgetRepository, UserManager<AppUserEntity> userManager, ILogsRepository logsRepository) : IRequestHandler<AddBudgetCommand, Result<BudgetGetDto>>
    {
        public async Task<Result<BudgetGetDto>> Handle(AddBudgetCommand request, CancellationToken cancellationToken)
        {
            var appUser = await userManager.FindByNameAsync(request.userName);

            if (appUser is null)
            {
                return Result<BudgetGetDto>.Failure("User not found.", ErrorType.NotFound);
            }

            var budget = new BudgetEntity
            {
                Budget = request.budget.Budget,
                AppUserId = appUser.Id
            };

            var result = await budgetRepository.AddBudgetAsync(budget);

            await logsRepository.AddAsync(new LogEntity { UserId = appUser.Id, Username = appUser.UserName, Action = $"Added budget {result.Id}" });

            return Result<BudgetGetDto>.Success(new BudgetGetDto
            {
                Id = result.Id,
                Budget = result.Budget
            });
        }
    }
}
