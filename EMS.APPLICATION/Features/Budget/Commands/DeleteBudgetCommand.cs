using EMS.CORE.Entities;
using EMS.CORE.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace EMS.APPLICATION.Features.Budget.Commands
{
    public record DeleteBudgetCommand(Guid budgetId, string userName) : IRequest<bool>;

    public class DeleteBudgetCommandHandler(IBudgetRepository budgetRepository, UserManager<AppUserEntity> userManager, ILogsRepository logsRepository) : IRequestHandler<DeleteBudgetCommand, bool>
    {
        public async Task<bool> Handle(DeleteBudgetCommand request, CancellationToken cancellationToken)
        {
            var appUser = await userManager.FindByNameAsync(request.userName);

            if (appUser == null)
            {
                return false;
            }

            var result = await budgetRepository.DeleteBudgetAsync(request.budgetId, appUser.Id);

            await logsRepository.AddAsync(new LogEntity { UserId = appUser.Id, Username = appUser.UserName, Action = $"Deleted budget {request.budgetId}" });

            return result;
        }
    }
}
