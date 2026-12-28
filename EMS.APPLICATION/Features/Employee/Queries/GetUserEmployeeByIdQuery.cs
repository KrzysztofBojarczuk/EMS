using EMS.APPLICATION.Dtos;
using EMS.CORE.Common;
using EMS.CORE.Entities;
using EMS.CORE.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace EMS.APPLICATION.Features.Employee.Queries
{
    public record GetUserEmployeeByIdQuery(Guid employeeId, string userName) : IRequest<Result<EmployeeGetDto>>;

    public class GetUserEmployeeByIdQueryHandler(IEmployeeRepository employeeRepository, UserManager<AppUserEntity> userManager) : IRequestHandler<GetUserEmployeeByIdQuery, Result<EmployeeGetDto>>
    {
        public async Task<Result<EmployeeGetDto>> Handle(GetUserEmployeeByIdQuery request, CancellationToken cancellationToken)
        {
            var appUser = await userManager.FindByNameAsync(request.userName);

            if (appUser == null)
            {
                return Result<EmployeeGetDto>.Failure("User not found.", ErrorType.NotFound);
            }

            var result = await employeeRepository.GetUserEmployeeByIdAsync(request.employeeId, appUser.Id);

            if (result == null)
            {
                return Result<EmployeeGetDto>.Failure("Employee not found.", ErrorType.NotFound);
            }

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
