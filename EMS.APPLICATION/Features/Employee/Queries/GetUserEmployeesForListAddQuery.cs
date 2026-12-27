using EMS.APPLICATION.Dtos;
using EMS.CORE.Common;
using EMS.CORE.Entities;
using EMS.CORE.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace EMS.APPLICATION.Features.Employee.Queries
{
    public record GetUserEmployeesForListAddQuery(string userName, string searchTerm) : IRequest<Result<IEnumerable<EmployeeGetDto>>>;

    public class GetUserEmployeesForListAddQueryHandler(IEmployeeRepository employeeRepository, UserManager<AppUserEntity> userManager) : IRequestHandler<GetUserEmployeesForListAddQuery, Result<IEnumerable<EmployeeGetDto>>>
    {
        public async Task<Result<IEnumerable<EmployeeGetDto>>> Handle(GetUserEmployeesForListAddQuery request, CancellationToken cancellationToken)
        {
            var appUser = await userManager.FindByNameAsync(request.userName);

            if (appUser == null)
            {
                return Result<IEnumerable<EmployeeGetDto>>.Failure("User not found.", ErrorType.NotFound);
            }

            var employees = await employeeRepository.GetUserEmployeesForListAddAsync(appUser.Id, request.searchTerm);

            var employeeDtos = employees.Select(employee => new EmployeeGetDto
            {
                Id = employee.Id,
                Name = employee.Name,
                Email = employee.Email,
                Phone = employee.Phone,
                Salary = employee.Salary,
                DateOfBirth = employee.DateOfBirth,
                EmploymentDate = employee.EmploymentDate,
                MedicalCheckValidUntil = employee.MedicalCheckValidUntil
            });

            return Result<IEnumerable<EmployeeGetDto>>.Success(employeeDtos);
        }
    }
}
