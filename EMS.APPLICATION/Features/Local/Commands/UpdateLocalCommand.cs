using EMS.APPLICATION.Dtos;
using EMS.CORE.Common;
using EMS.CORE.Entities;
using EMS.CORE.Interfaces;
using EMS.INFRASTRUCTURE.Repositories;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace EMS.APPLICATION.Features.Local.Commands
{
    public record UpdateLocalCommand(Guid localId, string userName, LocalCreateDto local) : IRequest<Result<LocalGetDto>>;

    public class UpdateLocalCommandHandler(ILocalRepository localRepository, UserManager<AppUserEntity> userManager, ILogsRepository logsRepository) : IRequestHandler<UpdateLocalCommand, Result<LocalGetDto>>
    {
        public async Task<Result<LocalGetDto>> Handle(UpdateLocalCommand request, CancellationToken cancellationToken)
        {
            var appUser = await userManager.FindByNameAsync(request.userName);

            if (appUser is null)
            {
                return Result<LocalGetDto>.Failure("User not found.", ErrorType.NotFound);
            }

            var local = new LocalEntity
            {
                Description = request.local.Description,
                LocalNumber = request.local.LocalNumber,
                Surface = request.local.Surface,
                NeedsRepair = request.local.NeedsRepair
            };

            var result = await localRepository.UpdateLocalAsync(request.localId, appUser.Id, local);

            await logsRepository.AddAsync(new LogEntity { UserId = appUser.Id, Username = appUser.UserName, Action = $"Updated local {result.Id}" });

            return Result<LocalGetDto>.Success(new LocalGetDto
            {
                Id = result.Id,
                Description = result.Description,
                LocalNumber = result.LocalNumber,
                Surface = result.Surface,
                NeedsRepair = result.NeedsRepair
            });
        }
    }
}