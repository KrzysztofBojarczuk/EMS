using EMS.APPLICATION.Dtos;
using EMS.CORE.Common;
using EMS.CORE.Entities;
using EMS.INFRASTRUCTURE.Extensions;
using EMS.INFRASTRUCTURE.Repositories;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace EMS.APPLICATION.Features.Local.Queries
{
    public record GetUserLocalsQuery(string userName, int pageNumber, int pageSize, string searchTerm) : IRequest<Result<PaginatedList<LocalGetDto>>>;

    public class GetUserLocalsQueryHandler(ILocalRepository localRepository, UserManager<AppUserEntity> userManager) : IRequestHandler<GetUserLocalsQuery, Result<PaginatedList<LocalGetDto>>>
    {
        public async Task<Result<PaginatedList<LocalGetDto>>> Handle(GetUserLocalsQuery request, CancellationToken cancellationToken)
        {
            var appUser = await userManager.FindByNameAsync(request.userName);

            if (appUser is null)
            {
                return Result<PaginatedList<LocalGetDto>>.Failure("User not found.", ErrorType.NotFound);
            }

            var result = await localRepository.GetUserLocalsAsync(appUser.Id, request.pageNumber, request.pageSize, request.searchTerm);

            var localDtos = result.Items.Select(local => new LocalGetDto
            {
                Id = local.Id,
                Description = local.Description,
                LocalNumber = local.LocalNumber,
                Surface = local.Surface,
                NeedsRepair = local.NeedsRepair,
                Reservations = local.ReservationsEntities.Select(reservation => new ReservationGetDto
                {
                    Id = reservation.Id,
                    Description = reservation.Description,
                    CheckInDate = reservation.CheckInDate,
                    CheckOutDate = reservation.CheckOutDate
                }).ToList()
            }).ToList();

            var paginatedResult = new PaginatedList<LocalGetDto>(localDtos, result.TotalItems, result.PageIndex, request.pageSize);

            return Result<PaginatedList<LocalGetDto>>.Success(paginatedResult);
        }
    }
}