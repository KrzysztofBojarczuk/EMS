using EMS.APPLICATION.Dtos;
using EMS.CORE.Common;
using EMS.CORE.Entities;
using EMS.CORE.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace EMS.APPLICATION.Features.Employee.Commands
{
    public record AddEmployeeCommand(EmployeeCreateDto employee, string userName) : IRequest<Result<EmployeeGetDto>>;

    public class AddEmployeeCommandHandler(IEmployeeRepository employeeRepository, UserManager<AppUserEntity> userManager, ILogsRepository logsRepository) : IRequestHandler<AddEmployeeCommand, Result<EmployeeGetDto>>
    {
        public async Task<Result<EmployeeGetDto>> Handle(AddEmployeeCommand request, CancellationToken cancellationToken)
        {
            var appUser = await userManager.FindByNameAsync(request.userName);

            if (appUser is null)
            {
                return Result<EmployeeGetDto>.Failure("User not found.", ErrorType.NotFound);
            }

            var employee = new EmployeeEntity
            {
                Name = request.employee.Name,
                Email = request.employee.Email,
                Phone = request.employee.Phone,
                Salary = request.employee.Salary,
                DateOfBirth = request.employee.DateOfBirth,
                EmploymentDate = request.employee.EmploymentDate,
                MedicalCheckValidUntil = request.employee.MedicalCheckValidUntil,
                EmployeeListId = request.employee.EmployeeListId,
                AppUserId = appUser.Id
            };

            var result = await employeeRepository.AddEmployeeAsync(employee);

            await logsRepository.AddAsync(new LogEntity { UserId = appUser.Id, Username = appUser.UserName, Action = $"Added employee {result.Id}" });

            return Result<EmployeeGetDto>.Success(new EmployeeGetDto
            {
                Id = result.Id,
                Name = result.Name,
                Email = result.Email,
                Phone = result.Phone,
                Salary = result.Salary,
                DateOfBirth = result.DateOfBirth,
                EmploymentDate = result.EmploymentDate,
                MedicalCheckValidUntil = result.MedicalCheckValidUntil
            });
        }
    }
}
