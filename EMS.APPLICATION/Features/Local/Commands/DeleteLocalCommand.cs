using EMS.CORE.Entities;
using EMS.CORE.Interfaces;
using EMS.INFRASTRUCTURE.Repositories;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace EMS.APPLICATION.Features.Local.Commands
{
    public record DeleteLocalCommand(Guid localId, string userName) : IRequest<bool>;

    public class DeleteLocalCommandHandler(ILocalRepository localRepository, UserManager<AppUserEntity> userManager, ILogsRepository logsRepository) : IRequestHandler<DeleteLocalCommand, bool>
    {
        public async Task<bool> Handle(DeleteLocalCommand request, CancellationToken cancellationToken)
        {
            var appUser = await userManager.FindByNameAsync(request.userName);

            if (appUser == null)
            {
                return false;
            }

            await logsRepository.AddAsync(new LogEntity { UserId = appUser.Id, Username = appUser.UserName, Action = $"Deleted local {request.localId}" });

            return await localRepository.DeleteLocalAsync(request.localId, appUser.Id);
        }
    }
}