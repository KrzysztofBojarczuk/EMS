using EMS.APPLICATION.Dtos;
using EMS.CORE.Common;
using EMS.CORE.Entities;
using EMS.CORE.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace EMS.APPLICATION.Features.Employee.Queries
{
    public record GetEmployeeByIdQuery(Guid employeeId, string userName) : IRequest<Result<EmployeeGetDto>>;

    public class GetEmployeeByIdQueryHandler(IEmployeeRepository employeeRepository, UserManager<AppUserEntity> userManager) : IRequestHandler<GetEmployeeByIdQuery, Result<EmployeeGetDto>>
    {
        public async Task<Result<EmployeeGetDto>> Handle(GetEmployeeByIdQuery request, CancellationToken cancellationToken)
        {
            var appUser = await userManager.FindByNameAsync(request.userName);

            if (appUser == null)
            {
                return Result<EmployeeGetDto>.Failure("User not found.");
            }

            var employee = await employeeRepository.GetEmployeeByIdAsync(request.employeeId, appUser.Id);

            if (employee == null)
            {
                return Result<EmployeeGetDto>.Failure("Employee not found.");
            }

            var employeeDto = new EmployeeGetDto
            {
                Id = employee.Id,
                Name = employee.Name,
                Email = employee.Email,
                Phone = employee.Phone,
                Salary = employee.Salary,
                DateOfBirth = employee.DateOfBirth,
                EmploymentDate = employee.EmploymentDate,
                MedicalCheckValidUntil = employee.MedicalCheckValidUntil
            };

            return Result<EmployeeGetDto>.Success(employeeDto);
        }
    }
}
