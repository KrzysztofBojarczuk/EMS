using EMS.CORE.Entities;
using EMS.INFRASTRUCTURE.Extensions;

namespace EMS.CORE.Interfaces
{
    public interface IReservationRepository
    {
        Task<ReservationEntity> AddReservationAsync(ReservationEntity reservation);
        Task<ReservationEntity> GetUserReservationByIdAsync(Guid reservationId, string appUserId);
        Task<PaginatedList<ReservationEntity>> GetUserReservationsAsync(string appUserId, int pageNumber, int pageSize, string searchTerm, string sortOrder);
        Task<bool> IsLocalBusyAsync(Guid localId, DateTime? checkIn, DateTime? checkOut);
        Task<bool> DeleteReservationAsync(Guid reservationId, string appUserId);
    }
}