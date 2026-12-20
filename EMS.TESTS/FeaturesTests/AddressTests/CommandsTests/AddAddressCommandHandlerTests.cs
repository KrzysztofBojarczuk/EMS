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
    public class AddAddressCommandHandlerTests
    {
        private Mock<IAddressRepository> _mockAddressRepository;
        private Mock<UserManager<AppUserEntity>> _mockUserManager;
        private Mock<ILogsRepository> _mockLogsRepository;
        private AddAddressCommandHandler _handler;

        [TestInitialize]
        public void Setup()
        {
            _mockAddressRepository = new Mock<IAddressRepository>();
            _mockLogsRepository = new Mock<ILogsRepository>();
            var store = new Mock<IUserStore<AppUserEntity>>();
            _mockUserManager = new Mock<UserManager<AppUserEntity>>(store.Object, null, null, null, null, null, null, null, null);
            _handler = new AddAddressCommandHandler(_mockAddressRepository.Object, _mockUserManager.Object, _mockLogsRepository.Object);
        }

        [TestMethod]
        public async Task Handle_AddAddress_And_Returns_Address()
        {
            // Arrange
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
                ZipCode = "00-001",
            };

            var addressId = Guid.NewGuid();

            _mockUserManager.Setup(x => x.FindByNameAsync(userName)).ReturnsAsync(appUser);

            _mockAddressRepository.Setup(x => x.AddAddressAsync(It.IsAny<AddressEntity>()))
                .ReturnsAsync((AddressEntity address) =>
                {
                    address.Id = addressId;
                    return address;
                });

            var command = new AddAddressCommand(addressDto, userName);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual(addressId, result.Value.Id);
            Assert.AreEqual(addressDto.City, result.Value.City);
            Assert.AreEqual(addressDto.Street, result.Value.Street);
            Assert.AreEqual(addressDto.Number, result.Value.Number);
            Assert.AreEqual(addressDto.ZipCode, result.Value.ZipCode);
            Assert.IsTrue(result.IsSuccess);
            _mockUserManager.Verify(x => x.FindByNameAsync(userName), Times.Once);
            _mockAddressRepository.Verify(x => x.AddAddressAsync(It.IsAny<AddressEntity>()), Times.Once);
        }
    }
}