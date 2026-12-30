using EMS.APPLICATION.Dtos;
using EMS.CORE.Common;
using EMS.CORE.Entities;
using EMS.CORE.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace EMS.APPLICATION.Features.Reservation.Queries
{
    public record GetUserReservationByIdQuery(Guid reservationId, string userName) : IRequest<Result<ReservationGetDto>>;

    public class GetUserReservationByIdQueryHandler(IReservationRepository reservationRepository, UserManager<AppUserEntity> userManager) : IRequestHandler<GetUserReservationByIdQuery, Result<ReservationGetDto>>
    {
        public async Task<Result<ReservationGetDto>> Handle(GetUserReservationByIdQuery request, CancellationToken cancellationToken)
        {
            var appUser = await userManager.FindByNameAsync(request.userName);

            if (appUser is null)
            {
                return Result<ReservationGetDto>.Failure("User not found.", ErrorType.NotFound);
            }

            var reservation = await reservationRepository.GetUserReservationByIdAsync(request.reservationId, appUser.Id);

            if (reservation is null)
            {
                return Result<ReservationGetDto>.Failure("Reservation not found.", ErrorType.NotFound);
            }

            return Result<ReservationGetDto>.Success(new ReservationGetDto
            {
                Id = reservation.Id,
                Description = reservation.Description,
                CheckInDate = reservation.CheckInDate,
                CheckOutDate = reservation.CheckOutDate
            });
        }
    }
}
