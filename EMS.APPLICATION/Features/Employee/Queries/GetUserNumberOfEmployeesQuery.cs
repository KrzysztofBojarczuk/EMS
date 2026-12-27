using EMS.CORE.Common;
using EMS.CORE.Entities;
using EMS.CORE.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace EMS.APPLICATION.Features.Employee.Queries
{
    public record GetUserNumberOfEmployeesQuery(string userName) : IRequest<Result<int>>;

    public class GetUserNumberOfEmployeesQueryHandler(IEmployeeRepository employeeRepository, UserManager<AppUserEntity> userManager) : IRequestHandler<GetUserNumberOfEmployeesQuery, Result<int>>
    {
        public async Task<Result<int>> Handle(GetUserNumberOfEmployeesQuery request, CancellationToken cancellationToken)
        {
            var appUser = await userManager.FindByNameAsync(request.userName);

            if (appUser == null)
            {
                return Result<int>.Failure("User not found.", ErrorType.NotFound);
            }

            var count = await employeeRepository.GetUserNumberOfEmployeesAsync(appUser.Id);

            return Result<int>.Success(count);
        }
    }
}