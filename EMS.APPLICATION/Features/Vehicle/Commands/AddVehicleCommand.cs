using EMS.APPLICATION.Dtos;
using EMS.CORE.Common;
using EMS.CORE.Entities;
using EMS.CORE.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace EMS.APPLICATION.Features.Vehicle.Commands
{
    public record AddVehicleCommand(VehicleCreateDto vehicle, string userName) : IRequest<Result<VehicleGetDto>>;

    public class AddVehicleCommandHandler(IVehicleRepository vehicleRepository, UserManager<AppUserEntity> userManager, ILogsRepository logsRepository) : IRequestHandler<AddVehicleCommand, Result<VehicleGetDto>>
    {
        public async Task<Result<VehicleGetDto>> Handle(AddVehicleCommand request, CancellationToken cancellationToken)
        {
            var appUser = await userManager.FindByNameAsync(request.userName);

            if (appUser == null)
            {
                return Result<VehicleGetDto>.Failure("User not found.", ErrorType.NotFound);
            }

            var vehicle = new VehicleEntity
            {
                Id = Guid.NewGuid(),
                Brand = request.vehicle.Brand,
                Model = request.vehicle.Model,
                Name = request.vehicle.Name,
                RegistrationNumber = request.vehicle.RegistrationNumber,
                Mileage = request.vehicle.Mileage,
                VehicleType = request.vehicle.VehicleType,
                DateOfProduction = request.vehicle.DateOfProduction.ToLocalTime(),
                InsuranceOcValidUntil = request.vehicle.InsuranceOcValidUntil.ToLocalTime(),
                InsuranceOcCost = request.vehicle.InsuranceOcCost,
                TechnicalInspectionValidUntil = request.vehicle.TechnicalInspectionValidUntil.ToLocalTime(),
                IsAvailable = true,
                AppUserId = appUser.Id
            };

            var vresult = await vehicleRepository.AddVehicleAsync(vehicle);

            await logsRepository.AddAsync(new LogEntity { UserId = appUser.Id, Username = appUser.UserName, Action = $"Added vehicle {vresult.Id}" });

            return Result<VehicleGetDto>.Success(new VehicleGetDto
            {
                Id = vresult.Id,
                Brand = vresult.Brand,
                Model = vresult.Model,
                Name = vresult.Name,
                RegistrationNumber = vresult.RegistrationNumber,
                Mileage = vresult.Mileage,
                VehicleType = vresult.VehicleType,
                DateOfProduction = vresult.DateOfProduction,
                InsuranceOcValidUntil = vresult.InsuranceOcValidUntil,
                InsuranceOcCost = vresult.InsuranceOcCost,
                TechnicalInspectionValidUntil = vresult.TechnicalInspectionValidUntil,
                IsAvailable = vresult.IsAvailable
            });
        }
    }
}