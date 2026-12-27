using EMS.APPLICATION.Dtos;
using EMS.CORE.Common;
using EMS.CORE.Entities;
using EMS.CORE.Interfaces;
using EMS.INFRASTRUCTURE.Extensions;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace EMS.APPLICATION.Features.Employee.Queries
{
    public record GetUserEmployeesQuery(string userName, int pageNumber, int pageSize, string searchTerm, string sortOrder) : IRequest<Result<PaginatedList<EmployeeGetDto>>>;

    public class GetUserEmployeesQueryHandler(IEmployeeRepository employeeRepository, UserManager<AppUserEntity> userManager) : IRequestHandler<GetUserEmployeesQuery, Result<PaginatedList<EmployeeGetDto>>>
    {
        public async Task<Result<PaginatedList<EmployeeGetDto>>> Handle(GetUserEmployeesQuery request, CancellationToken cancellationToken)
        {
            var appUser = await userManager.FindByNameAsync(request.userName);

            if (appUser == null)
            {
                return Result<PaginatedList<EmployeeGetDto>>.Failure("User not found.", ErrorType.NotFound);
            }

            var result = await employeeRepository.GetUserEmployeesAsync(appUser.Id, request.pageNumber, request.pageSize, request.searchTerm, request.sortOrder);

            var employeeDtos = result.Items.Select(employee => new EmployeeGetDto
            {
                Id = employee.Id,
                Name = employee.Name,
                Email = employee.Email,
                Phone = employee.Phone,
                Salary = employee.Salary,
                DateOfBirth = employee.DateOfBirth,
                EmploymentDate = employee.EmploymentDate,
                MedicalCheckValidUntil = employee.MedicalCheckValidUntil
            }).ToList();

            var paginatedResult = new PaginatedList<EmployeeGetDto>(employeeDtos, result.TotalItems, result.PageIndex, request.pageSize);

            return Result<PaginatedList<EmployeeGetDto>>.Success(paginatedResult);
        }
    }
}