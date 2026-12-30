using EMS.APPLICATION.Dtos;
using EMS.CORE.Common;
using EMS.CORE.Entities;
using EMS.CORE.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace EMS.APPLICATION.Features.Task.Commands
{
    public record UpdateTaskCommand(Guid taskId, string userName, TaskCreateDto task) : IRequest<Result<TaskGetDto>>;

    public class UpdateTaskCommandHandler(ITaskRepository taskRepository, UserManager<AppUserEntity> userManager, ILogsRepository logsRepository) : IRequestHandler<UpdateTaskCommand, Result<TaskGetDto>>
    {
        public async Task<Result<TaskGetDto>> Handle(UpdateTaskCommand request, CancellationToken cancellationToken)
        {
            var appUser = await userManager.FindByNameAsync(request.userName);

            if (appUser is null)
            {
                return Result<TaskGetDto>.Failure("User not found.", ErrorType.NotFound);
            }

            var task = new TaskEntity
            {
                Name = request.task.Name,
                Description = request.task.Description,
                StartDate = request.task.StartDate,
                EndDate = request.task.EndDate,
                AddressId = request.task.AddressId
            };

            var result = await taskRepository.UpdateTaskAsync(request.taskId, appUser.Id, task, request.task.EmployeeListIds, request.task.VehicleIds);

            await logsRepository.AddAsync(new LogEntity { UserId = appUser.Id, Username = appUser.UserName, Action = $"Updated task {result.Id}" });

            return Result<TaskGetDto>.Success(new TaskGetDto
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
            });
        }
    }
}