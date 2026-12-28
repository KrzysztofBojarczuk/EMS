using EMS.APPLICATION.Dtos;
using EMS.CORE.Common;
using EMS.CORE.Entities;
using EMS.CORE.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace EMS.APPLICATION.Features.Task.Queries
{
    public record GetUserTaskByIdQuery(Guid taskId, string userName) : IRequest<Result<TaskGetDto>>;

    public class GetUserTaskByIdQueryHandler(ITaskRepository taskRepository, UserManager<AppUserEntity> userManager) : IRequestHandler<GetUserTaskByIdQuery, Result<TaskGetDto>>
    {
        public async Task<Result<TaskGetDto>> Handle(GetUserTaskByIdQuery request, CancellationToken cancellationToken)
        {
            var appUser = await userManager.FindByNameAsync(request.userName);

            if (appUser == null)
            {
                return Result<TaskGetDto>.Failure("User not found.", ErrorType.NotFound);
            }

            var result = await taskRepository.GetUserTaskByIdAsync(request.taskId, appUser.Id);

            if (result == null)
            {
                return Result<TaskGetDto>.Failure("Task not found.", ErrorType.NotFound);
            }

            var taskDto = new TaskGetDto
            {
                Id = result.Id,
                Name = result.Name,
                Description = result.Description,
                StartDate = result.StartDate,
                EndDate = result.EndDate,
                Status = result.Status,
                Address = result.AddressEntity is null ? null! : new AddressGetDto
                {
                    Id = result.AddressEntity.Id,
                    City = result.AddressEntity.City,
                    Street = result.AddressEntity.Street,
                    Number = result.AddressEntity.Number,
                    ZipCode = result.AddressEntity.ZipCode
                },
                EmployeeLists = result.EmployeeListsEntities.Select(employeeList => new EmployeeListsGetDto
                {
                    Id = employeeList.Id,
                    Name = employeeList.Name,
                    Employees = employeeList.EmployeesEntities.Select(employee => new EmployeeGetDto
                    {
                        Id = employee.Id,
                        Name = employee.Name,
                        Email = employee.Email,
                        Phone = employee.Phone,
                        Salary = employee.Salary,
                        DateOfBirth = employee.DateOfBirth,
                        EmploymentDate = employee.EmploymentDate,
                        MedicalCheckValidUntil = employee.MedicalCheckValidUntil
                    }).ToList()
                }).ToList(),
                Vehicles = result.VehicleEntities.Select(vehicle => new VehicleGetDto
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
                }).ToList()
            };

            return Result<TaskGetDto>.Success(taskDto);
        }
    }
}