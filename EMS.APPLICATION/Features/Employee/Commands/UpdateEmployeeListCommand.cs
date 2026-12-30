using EMS.APPLICATION.Dtos;
using EMS.CORE.Common;
using EMS.CORE.Entities;
using EMS.CORE.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace EMS.APPLICATION.Features.Employee.Commands
{
    public record UpdateEmployeeListCommand(Guid employeeListId, string userName, EmployeeListsCreateDto employeeList) : IRequest<Result<EmployeeListsGetDto>>;

    public class UpdateEmployeeListCommandHandler(IEmployeeRepository employeeRepository, UserManager<AppUserEntity> userManager, ILogsRepository logsRepository) : IRequestHandler<UpdateEmployeeListCommand, Result<EmployeeListsGetDto>>
    {
        public async Task<Result<EmployeeListsGetDto>> Handle(UpdateEmployeeListCommand request, CancellationToken cancellationToken)
        {
            var appUser = await userManager.FindByNameAsync(request.userName);

            if (appUser is null)
            {
                return Result<EmployeeListsGetDto>.Failure("User not found.", ErrorType.NotFound);
            }

            var employeeList = new EmployeeListsEntity
            {
                Name = request.employeeList.Name
            };

            var exists = await employeeRepository.EmployeeListExistsForUpdateAsync(employeeList.Name, appUser.Id, request.employeeListId);

            if (exists)
            {
                return Result<EmployeeListsGetDto>.Failure("A list with that name already exists.", ErrorType.BadRequest);
            }

            var result = await employeeRepository.UpdateEmployeeListAsync(request.employeeListId, appUser.Id, employeeList, request.employeeList.EmployeeIds);

            await logsRepository.AddAsync(new LogEntity { UserId = appUser.Id, Username = appUser.UserName, Action = $"Updated employee list {result.Id}" });

            return Result<EmployeeListsGetDto>.Success(new EmployeeListsGetDto
            {
                Id = result.Id,
                Name = result.Name,
                Employees = result.EmployeesEntities.Select(employee => new EmployeeGetDto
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
            });
        }
    }
}