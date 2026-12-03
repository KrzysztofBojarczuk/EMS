using EMS.APPLICATION.Dtos;
using EMS.CORE.Common;
using EMS.CORE.Entities;
using EMS.CORE.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace EMS.APPLICATION.Features.Address.Queries
{
    public record GetAddressByIdQuery(Guid addressId, string userName) : IRequest<Result<AddressGetDto>>;

    public class GetAddressByIdQueryHandler(IAddressRepository addressRepository, UserManager<AppUserEntity> userManager) : IRequestHandler<GetAddressByIdQuery, Result<AddressGetDto>>
    {
        public async Task<Result<AddressGetDto>> Handle(GetAddressByIdQuery request, CancellationToken cancellationToken)
        {
            var appUser = await userManager.FindByNameAsync(request.userName);

            if (appUser == null)
            {
                return Result<AddressGetDto>.Failure("User not found.");
            }

            var address = await addressRepository.GetAddressByIdAsync(request.addressId, appUser.Id);

            if (address == null)
            {
                return Result<AddressGetDto>.Failure("Address not found.");
            }

            var addressDto = new AddressGetDto
            {
                Id = address.Id,
                City = address.City,
                Street = address.Street,
                Number = address.Number,
                ZipCode = address.ZipCode
            };

            return Result<AddressGetDto>.Success(addressDto);
        }
    }
}