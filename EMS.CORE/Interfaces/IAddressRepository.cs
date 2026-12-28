using EMS.CORE.Entities;
using EMS.INFRASTRUCTURE.Extensions;

namespace EMS.CORE.Interfaces
{
    public interface IAddressRepository
    {
        Task<AddressEntity> AddAddressAsync(AddressEntity entity);
        Task<AddressEntity> GetUserAddressByIdAsync(Guid addressId, string appUserId);
        Task<PaginatedList<AddressEntity>> GetUserAddressesAsync(string appUserId, int pageNumber, int pageSize, string searchTerm);
        Task<IEnumerable<AddressEntity>> GetUserAddressesForTaskAsync(string appUserId, string searchTerm);
        Task<AddressEntity> UpdateAddressAsync(Guid addressId, string appUserId, AddressEntity entity);
        Task<bool> DeleteAddressAsync(Guid addressId, string appUserId);
    }
}