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
                return Result<EmployeeListsGetDto>.Failure("User not found.", ErrorType.NotFound);
            }

            var result = await employeeRepository.GetEmployeeListByIdAsync(request.employeeListId, appUser.Id);

            if (result == null)
            {
                return Result<EmployeeListsGetDto>.Failure("Employee list not found.", ErrorType.NotFound);
            }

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
