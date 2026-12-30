using EMS.CORE.Entities;
using EMS.CORE.Enums;
using EMS.CORE.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace EMS.APPLICATION.Features.Task.Commands
{
    public record UpdateTaskStatusCommand(Guid taskId, string userName, StatusOfTask newStatus) : IRequest<bool>;

    public class UpdateTaskStatusCommandHandler(ITaskRepository taskRepository, UserManager<AppUserEntity> userManager, ILogsRepository logsRepository) : IRequestHandler<UpdateTaskStatusCommand, bool>
    {
        public async Task<bool> Handle(UpdateTaskStatusCommand request, CancellationToken cancellationToken)
        {
            var appUser = await userManager.FindByNameAsync(request.userName);

            if (appUser is null)
            {
                return false;
            }

            var result = await taskRepository.UpdateTaskStatusAsync(request.taskId, appUser.Id, request.newStatus);

            await logsRepository.AddAsync(new LogEntity { UserId = appUser.Id, Username = appUser.UserName, Action = $"Updated task {request.taskId} status to {request.newStatus}" });

            return result;
        }
    }
}