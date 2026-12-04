using EMS.CORE.Entities;
using EMS.CORE.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;


namespace EMS.APPLICATION.Features.Employee.Commands
{
    public record DeleteEmployeeCommand(Guid employeeId, string userName) : IRequest<bool>;

    public class DeleteEmployeeCommandHandler(IEmployeeRepository employeeRepository, UserManager<AppUserEntity> userManager, ILogsRepository logsRepository) : IRequestHandler<DeleteEmployeeCommand, bool>
    {
        public async Task<bool> Handle(DeleteEmployeeCommand request, CancellationToken cancellationToken)
        {
            var appUser = await userManager.FindByNameAsync(request.userName);

            if (appUser == null)
            {
                return false;
            }

            var result = await employeeRepository.DeleteEmployeeAsync(request.employeeId, appUser.Id);

            if (result)
            {
                await logsRepository.AddAsync(new LogEntity { UserId = appUser.Id, Username = appUser.UserName, Action = $"Deleted employee {request.employeeId}" });
            }

            return result;
        }
    }
}