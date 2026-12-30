using EMS.APPLICATION.Dtos;
using EMS.CORE.Common;
using EMS.CORE.Entities;
using EMS.CORE.Interfaces;
using EMS.INFRASTRUCTURE.Extensions;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace EMS.APPLICATION.Features.Reservation.Queries
{
    public record GetUserReservationsQuery(string userName, int pageNumber, int pageSize, string searchTerm, string sortOrder) : IRequest<Result<PaginatedList<ReservationGetDto>>>;

    public class GetUserReservationsQueryHandler(IReservationRepository reservationRepository, UserManager<AppUserEntity> userManager) : IRequestHandler<GetUserReservationsQuery, Result<PaginatedList<ReservationGetDto>>>
    {
        public async Task<Result<PaginatedList<ReservationGetDto>>> Handle(GetUserReservationsQuery request, CancellationToken cancellationToken)
        {
            var appUser = await userManager.FindByNameAsync(request.userName);

            if (appUser is null)
            {
                return Result<PaginatedList<ReservationGetDto>>.Failure("User not found.", ErrorType.NotFound);
            }

            var result = await reservationRepository.GetUserReservationsAsync(appUser.Id, request.pageNumber, request.pageSize, request.searchTerm, request.sortOrder);

            var reservationDtos = result.Items.Select(reservation => new ReservationGetDto
            {
                Id = reservation.Id,
                Description = reservation.Description,
                CheckInDate = reservation.CheckInDate,
                CheckOutDate = reservation.CheckOutDate
            }).ToList();

            var paginatedResult = new PaginatedList<ReservationGetDto>(reservationDtos, result.TotalItems, result.PageIndex, request.pageSize);

            return Result<PaginatedList<ReservationGetDto>>.Success(paginatedResult);
        }
    }
}
