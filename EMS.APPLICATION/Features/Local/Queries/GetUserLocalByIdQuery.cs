using EMS.APPLICATION.Dtos;
using EMS.CORE.Common;
using EMS.CORE.Entities;
using EMS.INFRASTRUCTURE.Repositories;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace EMS.APPLICATION.Features.Local.Queries
{
    public record GetUserLocalByIdQuery(Guid localId, string userName) : IRequest<Result<LocalGetDto>>;

    public class GetUserLocalByIdQueryHandler(ILocalRepository localRepository, UserManager<AppUserEntity> userManager) : IRequestHandler<GetUserLocalByIdQuery, Result<LocalGetDto>>
    {
        public async Task<Result<LocalGetDto>> Handle(GetUserLocalByIdQuery request, CancellationToken cancellationToken)
        {
            var appUser = await userManager.FindByNameAsync(request.userName);

            if (appUser == null)
            {
                return Result<LocalGetDto>.Failure("User not found.", ErrorType.NotFound);
            }

            var local = await localRepository.GetUserLocalByIdAsync(request.localId, appUser.Id);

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