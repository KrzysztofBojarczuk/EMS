using EMS.CORE.Entities;
using EMS.CORE.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace EMS.APPLICATION.Features.Reservation.Commands
{
    public record DeleteReservationCommand(Guid reservationId, string userName) : IRequest<bool>;

    public class DeleteReservationCommandHandler(IReservationRepository reservationRepositor, UserManager<AppUserEntity> userManager, ILogsRepository logsRepository) : IRequestHandler<DeleteReservationCommand, bool>
    {
        public async Task<bool> Handle(DeleteReservationCommand request, CancellationToken cancellationToken)
        {
            var appUser = await userManager.FindByNameAsync(request.userName);

            if (appUser is null)
            {
                return false;
            }

            var result = await reservationRepositor.DeleteReservationAsync(request.reservationId, appUser.Id);

            await logsRepository.AddAsync(new LogEntity { UserId = appUser.Id, Username = appUser.UserName, Action = $"Deleted reservation {request.reservationId}" });

            return result;
        }
    }
}