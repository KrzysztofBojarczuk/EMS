using EMS.CORE.Entities;
using EMS.CORE.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace EMS.APPLICATION.Features.Employee.Commands
{
    public record DeleteEmployeeListCommand(Guid employeeListId, string userName) : IRequest<bool>;

    public class DeleteEmployeeListCommandHandler(IEmployeeRepository employeeRepository, UserManager<AppUserEntity> userManager, ILogsRepository logsRepository) : IRequestHandler<DeleteEmployeeListCommand, bool>
    {
        public async Task<bool> Handle(DeleteEmployeeListCommand request, CancellationToken cancellationToken)
        {
            var appUser = await userManager.FindByNameAsync(request.userName);

            if (appUser is null)
            {
                return false;
            }

            var result = await employeeRepository.DeleteEmployeeListsAsync(request.employeeListId, appUser.Id);

            await logsRepository.AddAsync(new LogEntity { UserId = appUser.Id, Username = appUser.UserName, Action = $"Deleted  employee list {request.employeeListId}" });

            return result;
        }
    }
}