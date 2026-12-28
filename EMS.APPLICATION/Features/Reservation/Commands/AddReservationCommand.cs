using EMS.APPLICATION.Dtos;
using EMS.CORE.Common;
using EMS.CORE.Entities;
using EMS.CORE.Interfaces;
using EMS.INFRASTRUCTURE.Repositories;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace EMS.APPLICATION.Features.Reservation.Commands
{
    public record AddReservationCommand(ReservationCreateDto reservation, string userName) : IRequest<Result<ReservationGetDto>>;

    public class AddReservationCommandHandler(IReservationRepository reservationRepository, ILocalRepository localRepository, UserManager<AppUserEntity> userManager) : IRequestHandler<AddReservationCommand, Result<ReservationGetDto>>
    {
        public async Task<Result<ReservationGetDto>> Handle(AddReservationCommand request, CancellationToken cancellationToken)
        {
            var appUser = await userManager.FindByNameAsync(request.userName);

            if (appUser == null)
            {
                return Result<ReservationGetDto>.Failure("User not found.", ErrorType.NotFound);
            }

            var reservation = new ReservationEntity
            {
                Description = request.reservation.Description,
                CheckInDate = request.reservation.CheckInDate,
                CheckOutDate = request.reservation.CheckOutDate,
                LocalId = request.reservation.LocalId,
                AppUserId = appUser.Id
            };

            var local = await localRepository.GetUserLocalByIdAsync(reservation.LocalId, appUser.Id);

            if (local == null)
            {
                return Result<ReservationGetDto>.Failure("Local not found.", ErrorType.NotFound);
            }

            if (local.NeedsRepair)
            {
                return Result<ReservationGetDto>.Failure("Local is under repair.", ErrorType.BadRequest);
            }

            var isBusy = await reservationRepository.IsLocalBusyAsync(reservation.LocalId, reservation.CheckInDate.ToLocalTime(), reservation.CheckOutDate.ToLocalTime());

            if (isBusy)
            {
                return Result<ReservationGetDto>.Failure("Local is already reserved in the given time period.", ErrorType.BadRequest);
            }

            var savedReservation = await reservationRepository.AddReservationAsync(reservation);

            return Result<ReservationGetDto>.Success(new ReservationGetDto
            {
                Id = savedReservation.Id,
                Description = savedReservation.Description,
                CheckInDate = savedReservation.CheckInDate,
                CheckOutDate = savedReservation.CheckOutDate
            });
        }
    }
}