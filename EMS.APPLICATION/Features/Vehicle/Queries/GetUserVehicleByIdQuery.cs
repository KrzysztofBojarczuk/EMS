using EMS.APPLICATION.Dtos;
using EMS.CORE.Common;
using EMS.CORE.Entities;
using EMS.CORE.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace EMS.APPLICATION.Features.Vehicle.Queries
{
    public record GetUserVehicleByIdQuery(Guid vehicleId, string userName) : IRequest<Result<VehicleGetDto>>;

    public class GetUserVehicleByIdQueryHandler(IVehicleRepository vehicleRepository, UserManager<AppUserEntity> userManager) : IRequestHandler<GetUserVehicleByIdQuery, Result<VehicleGetDto>>
    {
        public async Task<Result<VehicleGetDto>> Handle(GetUserVehicleByIdQuery request, CancellationToken cancellationToken)
        {
            var appUser = await userManager.FindByNameAsync(request.userName);

            if (appUser is null)
            {
                return Result<VehicleGetDto>.Failure("User not found.", ErrorType.NotFound);
            }

            var result = await vehicleRepository.GetUserVehicleByIdAsync(request.vehicleId, appUser.Id);

            if (result is null)
            {
                return Result<VehicleGetDto>.Failure("Vehicle not found.", ErrorType.NotFound);
            }

            return Result<VehicleGetDto>.Success(new VehicleGetDto
            {
                Id = result.Id,
                Brand = result.Brand,
                Model = result.Model,
                Name = result.Name,
                RegistrationNumber = result.RegistrationNumber,
                Mileage = result.Mileage,
                VehicleType = result.VehicleType,
                DateOfProduction = result.DateOfProduction,
                InsuranceOcValidUntil = result.InsuranceOcValidUntil,
                InsuranceOcCost = result.InsuranceOcCost,
                TechnicalInspectionValidUntil = result.TechnicalInspectionValidUntil,
                IsAvailable = result.IsAvailable
            });
        }
    }
}
