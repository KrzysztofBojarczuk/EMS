using EMS.APPLICATION.Dtos;
using EMS.CORE.Common;
using EMS.CORE.Entities;
using EMS.CORE.Interfaces;
using EMS.INFRASTRUCTURE.Extensions;
using MediatR;

namespace EMS.APPLICATION.Features.Employee.Queries
{
    public record GetAllEmployeesQuery(int pageNumber, int pageSize, string searchTerm, string sortOrder) : IRequest<Result<PaginatedList<EmployeeGetDto>>>;

    public class GetAllEmployeesQueryHandler(IEmployeeRepository employeeRepository) : IRequestHandler<GetAllEmployeesQuery, Result<PaginatedList<EmployeeGetDto>>>
    {
        public async Task<Result<PaginatedList<EmployeeGetDto>>> Handle(GetAllEmployeesQuery request, CancellationToken cancellationToken)
        {
            var result = await employeeRepository.GetAllEmployeesAsync(request.pageNumber, request.pageSize, request.searchTerm, request.sortOrder);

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