using EMS.APPLICATION.Dtos;
using EMS.CORE.Common;
using EMS.CORE.Entities;
using EMS.INFRASTRUCTURE.Repositories;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace EMS.APPLICATION.Features.Local.Queries
{
    public record GetLocalByIdQuery(Guid localId, string userName) : IRequest<Result<LocalGetDto>>;

    public class GetLocalByIdQueryHandler(ILocalRepository localRepository, UserManager<AppUserEntity> userManager) : IRequestHandler<GetLocalByIdQuery, Result<LocalGetDto>>
    {
        public async Task<Result<LocalGetDto>> Handle(GetLocalByIdQuery request, CancellationToken cancellationToken)
        {
            var appUser = await userManager.FindByNameAsync(request.userName);

            if (appUser == null)
            {
                return Result<LocalGetDto>.Failure("User not found.", ErrorType.NotFound);
            }

            var local = await localRepository.GetLocalByIdAsync(request.localId, appUser.Id);

            if (local == null)
            {
                return Result<LocalGetDto>.Failure("Local not found.", ErrorType.NotFound);
            }

            return Result<LocalGetDto>.Success(new LocalGetDto
            {
                Id = local.Id,
                Description = local.Description,
                LocalNumber = local.LocalNumber,
                Surface = local.Surface,
                NeedsRepair = local.NeedsRepair
            });
        }
    }
}