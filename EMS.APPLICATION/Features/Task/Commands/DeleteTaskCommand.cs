using EMS.CORE.Entities;
using EMS.CORE.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace EMS.APPLICATION.Features.Task.Commands
{
    public record DeleteTaskCommand(Guid taskId, string userName) : IRequest<bool>;

    public class DeleteTaskCommandHandler(ITaskRepository taskRepository, UserManager<AppUserEntity> userManager, ILogsRepository logsRepository) : IRequestHandler<DeleteTaskCommand, bool>
    {
        public async Task<bool> Handle(DeleteTaskCommand request, CancellationToken cancellationToken)
        {
            var appUser = await userManager.FindByNameAsync(request.userName);

            if (appUser is null)
            {
                return false;
            }

            var result = await taskRepository.DeleteTaskAsync(request.taskId, appUser.Id);

            await logsRepository.AddAsync(new LogEntity { UserId = appUser.Id, Username = appUser.UserName, Action = $"Deleted task {request.taskId}" });

            return result;
        }
    }
}