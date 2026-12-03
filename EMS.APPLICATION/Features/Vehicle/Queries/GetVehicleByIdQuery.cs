using EMS.APPLICATION.Dtos;
using EMS.CORE.Common;
using EMS.CORE.Entities;
using EMS.CORE.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace EMS.APPLICATION.Features.Vehicle.Queries
{
    public record GetVehicleByIdQuery(Guid vehicleId, string userName) : IRequest<Result<VehicleGetDto>>;

    public class GetVehicleByIdQueryHandler(IVehicleRepository vehicleRepository, UserManager<AppUserEntity> userManager) : IRequestHandler<GetVehicleByIdQuery, Result<VehicleGetDto>>
    {
        public async Task<Result<VehicleGetDto>> Handle(GetVehicleByIdQuery request, CancellationToken cancellationToken)
        {
            var appUser = await userManager.FindByNameAsync(request.userName);

            if (appUser == null)
            {
                return Result<VehicleGetDto>.Failure("User not found.");
            }

            var vehicle = await vehicleRepository.GetVehicleByIdAsync(request.vehicleId, appUser.Id);

            if (vehicle == null)
            {
                return Result<VehicleGetDto>.Failure("Vehicle not found.");
            }

            var vehicleDto = new VehicleGetDto
            {
                Id = vehicle.Id,
                Brand = vehicle.Brand,
                Model = vehicle.Model,
                Name = vehicle.Name,
                RegistrationNumber = vehicle.RegistrationNumber,
                Mileage = vehicle.Mileage,
                VehicleType = vehicle.VehicleType,
                DateOfProduction = vehicle.DateOfProduction,
                InsuranceOcValidUntil = vehicle.InsuranceOcValidUntil,
                InsuranceOcCost = vehicle.InsuranceOcCost,
                TechnicalInspectionValidUntil = vehicle.TechnicalInspectionValidUntil,
                IsAvailable = vehicle.IsAvailable
            };

            return Result<VehicleGetDto>.Success(vehicleDto);
        }
    }
}
