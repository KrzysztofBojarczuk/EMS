using EMS.APPLICATION.Dtos;
using EMS.CORE.Common;
using EMS.CORE.Entities;
using EMS.CORE.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace EMS.APPLICATION.Features.Employee.Queries
{
    public record GetUserEmployeeListsForTaskUpdateQuery(string userName, Guid taskId, string searchTerm) : IRequest<Result<IEnumerable<EmployeeListsGetDto>>>;

    public class GetUserEmployeeListsForTaskUpdateQueryHandler(IEmployeeRepository employeeRepository, UserManager<AppUserEntity> userManager) : IRequestHandler<GetUserEmployeeListsForTaskUpdateQuery, Result<IEnumerable<EmployeeListsGetDto>>>
    {
        public async Task<Result<IEnumerable<EmployeeListsGetDto>>> Handle(GetUserEmployeeListsForTaskUpdateQuery request, CancellationToken cancellationToken)
        {
            var appUser = await userManager.FindByNameAsync(request.userName);

            if (appUser == null)
            {
                return Result<IEnumerable<EmployeeListsGetDto>>.Failure("User not found.", ErrorType.NotFound);
            }

            var employeeLists = await employeeRepository.GetUserEmployeeListsForTaskUpdateAsync(appUser.Id, request.taskId, request.searchTerm);

            var employeeListDtos = employeeLists.Select(employeeList => new EmployeeListsGetDto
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
            });

            return Result<IEnumerable<EmployeeListsGetDto>>.Success(employeeListDtos);
        }
    }
}
