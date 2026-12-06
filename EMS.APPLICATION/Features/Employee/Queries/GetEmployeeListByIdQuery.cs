using EMS.APPLICATION.Dtos;
using EMS.CORE.Common;
using EMS.CORE.Entities;
using EMS.CORE.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace EMS.APPLICATION.Features.Employee.Queries
{
    public record GetEmployeeListByIdQuery(Guid employeeListId, string userName) : IRequest<Result<EmployeeListsGetDto>>;

    public class GetEmployeeListByIdQueryHandler(IEmployeeRepository employeeRepository, UserManager<AppUserEntity> userManager) : IRequestHandler<GetEmployeeListByIdQuery, Result<EmployeeListsGetDto>>
    {
        public async Task<Result<EmployeeListsGetDto>> Handle(GetEmployeeListByIdQuery request, CancellationToken cancellationToken)
        {
            var appUser = await userManager.FindByNameAsync(request.userName);

            if (appUser == null)
            {
                return Result<EmployeeListsGetDto>.Failure("User not found.");
            }

            var employeeList = await employeeRepository.GetEmployeeListByIdAsync(request.employeeListId, appUser.Id);

            if (employeeList == null)
            {
                return Result<EmployeeListsGetDto>.Failure("Employee list not found.");
            }

            var employeeListDto = new EmployeeListsGetDto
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
            };

            return Result<EmployeeListsGetDto>.Success(employeeListDto);
        }
    }
}
