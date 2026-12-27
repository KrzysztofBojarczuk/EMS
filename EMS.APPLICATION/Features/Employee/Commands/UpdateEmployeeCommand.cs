using EMS.APPLICATION.Dtos;
using EMS.CORE.Common;
using EMS.CORE.Entities;
using EMS.CORE.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace EMS.APPLICATION.Features.Employee.Commands
{
    public record UpdateEmployeeCommand(Guid employeeId, string userName, EmployeeCreateDto employee) : IRequest<Result<EmployeeGetDto>>;

    public class UpdateEmployeeCommandHandler(IEmployeeRepository employeeRepository, UserManager<AppUserEntity> userManager, ILogsRepository logsRepository) : IRequestHandler<UpdateEmployeeCommand, Result<EmployeeGetDto>>
    {
        public async Task<Result<EmployeeGetDto>> Handle(UpdateEmployeeCommand request, CancellationToken cancellationToken)
        {
            var appUser = await userManager.FindByNameAsync(request.userName);

            if (appUser == null)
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
            };

            var result = await employeeRepository.UpdateEmployeeAsync(request.employeeId, appUser.Id, employee);

            await logsRepository.AddAsync(new LogEntity { UserId = appUser.Id, Username = appUser.UserName, Action = $"Updated employee {result.Id}" });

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