using EMS.APPLICATION.Dtos;
using EMS.CORE.Common;
using EMS.CORE.Entities;
using EMS.CORE.Enums;
using EMS.CORE.Interfaces;
using EMS.INFRASTRUCTURE.Extensions;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace EMS.APPLICATION.Features.Task.Queries
{
    public record GetUserTasksQuery(string userName, int pageNumber, int pageSize, string searchTerm, List<StatusOfTask> statusOfTask, string sortOrder) : IRequest<Result<PaginatedList<TaskGetDto>>>;

    public class GetUserTasksQueryHandler(ITaskRepository taskRepository, UserManager<AppUserEntity> userManager) : IRequestHandler<GetUserTasksQuery, Result<PaginatedList<TaskGetDto>>>
    {
        public async Task<Result<PaginatedList<TaskGetDto>>> Handle(GetUserTasksQuery request, CancellationToken cancellationToken)
        {
            var appUser = await userManager.FindByNameAsync(request.userName);

            if (appUser == null)
            {
                return Result<PaginatedList<TaskGetDto>>.Failure("User not found.", ErrorType.NotFound);
            }

            var result = await taskRepository.GetUserTasksAsync(appUser.Id, request.pageNumber, request.pageSize, request.searchTerm, request.statusOfTask, request.sortOrder);

            var taskDtos = result.Items.Select(task => new TaskGetDto
            {
                Id = task.Id,
                Name = task.Name,
                Description = task.Description,
                StartDate = task.StartDate,
                EndDate = task.EndDate,
                Status = task.Status,
                Address = task.AddressEntity is null ? null! : new AddressGetDto
                {
                    Id = task.AddressEntity.Id,
                    City = task.AddressEntity.City,
                    Street = task.AddressEntity.Street,
                    Number = task.AddressEntity.Number,
                    ZipCode = task.AddressEntity.ZipCode
                },
                EmployeeLists = task.EmployeeListsEntities.Select(employeeList => new EmployeeListsGetDto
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
                Vehicles = task.VehicleEntities.Select(vehicle => new VehicleGetDto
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
            }).ToList();

            var paginatedResult = new PaginatedList<TaskGetDto>(taskDtos, result.TotalItems, result.PageIndex, request.pageSize);

            return Result<PaginatedList<TaskGetDto>>.Success(paginatedResult);
        }
    }
}