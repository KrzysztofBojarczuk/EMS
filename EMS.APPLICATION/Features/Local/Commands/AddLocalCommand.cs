using EMS.APPLICATION.Dtos;
using EMS.CORE.Common;
using EMS.CORE.Entities;
using EMS.CORE.Interfaces;
using EMS.INFRASTRUCTURE.Repositories;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace EMS.APPLICATION.Features.Local.Commands
{
    public record AddLocalCommand(LocalCreateDto local, string userName) : IRequest<Result<LocalGetDto>>;

    public class AddLocalCommandHandler(ILocalRepository localRepository, UserManager<AppUserEntity> userManager, ILogsRepository logsRepository) : IRequestHandler<AddLocalCommand, Result<LocalGetDto>>
    {
        public async Task<Result<LocalGetDto>> Handle(AddLocalCommand request, CancellationToken cancellationToken)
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
                NeedsRepair = request.local.NeedsRepair,
                AppUserId = appUser.Id
            };

            var result = await localRepository.AddLocalAsync(local);

            await logsRepository.AddAsync(new LogEntity { UserId = appUser.Id, Username = appUser.UserName, Action = $"Added local {result.Id}" });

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