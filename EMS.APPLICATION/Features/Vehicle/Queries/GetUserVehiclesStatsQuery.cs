using EMS.CORE.Common;
using EMS.CORE.Entities;
using EMS.CORE.Interfaces;
using EMS.CORE.Stats;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace EMS.APPLICATION.Features.Vehicle.Queries
{
    public record GetUserVehiclesStatsQuery(string userName) : IRequest<Result<UserVehiclesStats>>;

    public class GetUserVehiclesStatsQueryHandler(IVehicleRepository vehicleRepository, UserManager<AppUserEntity> userManager) : IRequestHandler<GetUserVehiclesStatsQuery, Result<UserVehiclesStats>>
    {
        public async Task<Result<UserVehiclesStats>> Handle(GetUserVehiclesStatsQuery request, CancellationToken cancellationToken)
        {
            var appUser = await userManager.FindByNameAsync(request.userName);

            if (appUser is null)
            {
                return Result<UserVehiclesStats>.Failure("User not found.", ErrorType.NotFound);
            }

            var result = await vehicleRepository.GetUserVehiclesStatsAsync(appUser.Id);

            return Result<UserVehiclesStats>.Success(result);
        }
    }
}