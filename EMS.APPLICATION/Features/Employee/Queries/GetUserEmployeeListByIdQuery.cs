using EMS.APPLICATION.Dtos;
using EMS.CORE.Common;
using EMS.CORE.Entities;
using EMS.CORE.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace EMS.APPLICATION.Features.Employee.Queries
{
    public record GetUserEmployeeListByIdQuery(Guid employeeListId, string userName) : IRequest<Result<EmployeeListsGetDto>>;

    public class GetUserEmployeeListByIdQueryHandler(IEmployeeRepository employeeRepository, UserManager<AppUserEntity> userManager) : IRequestHandler<GetUserEmployeeListByIdQuery, Result<EmployeeListsGetDto>>
    {
        public async Task<Result<EmployeeListsGetDto>> Handle(GetUserEmployeeListByIdQuery request, CancellationToken cancellationToken)
        {
            var appUser = await userManager.FindByNameAsync(request.userName);

            if (appUser == null)
            {
                return Result<EmployeeListsGetDto>.Failure("User not found.", ErrorType.NotFound);
            }

            var result = await employeeRepository.GetUserEmployeeListByIdAsync(request.employeeListId, appUser.Id);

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
