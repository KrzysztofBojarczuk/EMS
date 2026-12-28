using EMS.APPLICATION.Dtos;
using EMS.CORE.Common;
using EMS.CORE.Entities;
using EMS.CORE.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace EMS.APPLICATION.Features.Address.Queries
{
    public record GetUserAddressByIdQuery(Guid addressId, string userName) : IRequest<Result<AddressGetDto>>;

    public class GetUserAddressByIdQueryHandler(IAddressRepository addressRepository, UserManager<AppUserEntity> userManager) : IRequestHandler<GetUserAddressByIdQuery, Result<AddressGetDto>>
    {
        public async Task<Result<AddressGetDto>> Handle(GetUserAddressByIdQuery request, CancellationToken cancellationToken)
        {
            var appUser = await userManager.FindByNameAsync(request.userName);

            if (appUser == null)
            {
                return Result<AddressGetDto>.Failure("User not found.", ErrorType.NotFound);
            }

            var result = await addressRepository.GetUserAddressByIdAsync(request.addressId, appUser.Id);

            if (result == null)
            {
                return Result<AddressGetDto>.Failure("Address not found.", ErrorType.NotFound);
            }

            return Result<AddressGetDto>.Success(new AddressGetDto
            {
                Id = result.Id,
                City = result.City,
                Street = result.Street,
                Number = result.Number,
                ZipCode = result.ZipCode
            });
        }
    }
}