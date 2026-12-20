using EMS.APPLICATION.Dtos;
using EMS.APPLICATION.Features.Address.Commands;
using EMS.CORE.Entities;
using EMS.CORE.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace EMS.TESTS.Features.AddressTests.CommandsTests
{
    [TestClass]
    public class UpdateAddressCommandHandlerTests
    {
        private Mock<IAddressRepository> _mockAddressRepository;
        private Mock<UserManager<AppUserEntity>> _mockUserManager;
        private Mock<ILogsRepository> _mockLogsRepository;
        private UpdateAddressCommandHandler _handler;

        [TestInitialize]
        public void Setup()
        {
            _mockAddressRepository = new Mock<IAddressRepository>();
            _mockLogsRepository = new Mock<ILogsRepository>();
            var store = new Mock<IUserStore<AppUserEntity>>();
            _mockUserManager = new Mock<UserManager<AppUserEntity>>(store.Object, null, null, null, null, null, null, null, null);
            _handler = new UpdateAddressCommandHandler(_mockAddressRepository.Object, _mockUserManager.Object, _mockLogsRepository.Object);
        }

        [TestMethod]
        public async Task Handle_UpdateAddress_Returns_UpdatedAddress()
        {
            // Arrange
            var addressId = Guid.NewGuid();
            var userName = "test-user";
            var appUserId = "user-id-123";

            var appUser = new AppUserEntity
            {
                Id = appUserId,
                UserName = userName
            };

            var addressDto = new AddressCreateDto
            {
                City = "Address",
                Street = "Address",
                Number = "1",
                ZipCode = "00-001"
            };

            var updatedAddress = new AddressEntity
            {
                Id = addressId,
                City = addressDto.City,
                Street = addressDto.Street,
                Number = addressDto.Number,
                ZipCode = addressDto.ZipCode
            };

            _mockUserManager.Setup(x => x.FindByNameAsync(userName)).ReturnsAsync(appUser);

            _mockAddressRepository.Setup(x => x.UpdateAddressAsync(addressId, appUserId, It.IsAny<AddressEntity>()))
                .ReturnsAsync(updatedAddress);

            var command = new UpdateAddressCommand(addressId, userName, addressDto);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual(updatedAddress.City, result.Value.City);
            Assert.AreEqual(updatedAddress.Street, result.Value.Street);
            Assert.AreEqual(updatedAddress.Number, result.Value.Number);
            Assert.AreEqual(updatedAddress.ZipCode, result.Value.ZipCode);
            _mockUserManager.Verify(x => x.FindByNameAsync(userName), Times.Once);
            _mockAddressRepository.Verify(x => x.UpdateAddressAsync(addressId, appUserId, It.IsAny<AddressEntity>()), Times.Once);
        }
    }
}