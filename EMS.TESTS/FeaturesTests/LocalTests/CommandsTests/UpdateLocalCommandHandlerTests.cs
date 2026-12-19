using EMS.APPLICATION.Dtos;
using EMS.APPLICATION.Features.Local.Commands;
using EMS.CORE.Entities;
using EMS.CORE.Interfaces;
using EMS.INFRASTRUCTURE.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace EMS.TESTS.FeaturesTests.LocalTests.CommandsTests
{
    [TestClass]
    public class UpdateLocalCommandHandlerTests
    {
        private Mock<ILocalRepository> _mockLocalRepository;
        private Mock<UserManager<AppUserEntity>> _mockUserManager;
        private Mock<ILogsRepository> _mockLogsRepository;
        private UpdateLocalCommandHandler _handler;

        [TestInitialize]
        public void Setup()
        {
            _mockLocalRepository = new Mock<ILocalRepository>();
            _mockLogsRepository = new Mock<ILogsRepository>();
            var store = new Mock<IUserStore<AppUserEntity>>();
            _mockUserManager = new Mock<UserManager<AppUserEntity>>(store.Object, null, null, null, null, null, null, null, null);
            _handler = new UpdateLocalCommandHandler(_mockLocalRepository.Object, _mockUserManager.Object, _mockLogsRepository.Object);
        }

        [TestMethod]
        public async Task Handle_UpdateLocal_Returns_UpdatedLocal()
        {
            // Arrange
            var localId = Guid.NewGuid();

            var user = new AppUserEntity
            {
                Id = "user-id-123",
                UserName = "test-user"
            };

            var updateDto = new LocalCreateDto
            {
                Description = "Local",
                LocalNumber = 1,
                Surface = 250.0,
                NeedsRepair = false
            };

            var updatedLocal = new LocalEntity
            {
                Id = localId,
                Description = updateDto.Description,
                LocalNumber = updateDto.LocalNumber,
                Surface = updateDto.Surface,
                NeedsRepair = updateDto.NeedsRepair,
                AppUserId = user.Id
            };

            _mockUserManager.Setup(x => x.FindByNameAsync(user.UserName)).ReturnsAsync(user);

            _mockLocalRepository.Setup(x => x.UpdateLocalAsync(localId, user.Id, It.IsAny<LocalEntity>()))
                .ReturnsAsync(updatedLocal);

            var command = new UpdateLocalCommand(localId, user.UserName, updateDto);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual(updatedLocal.Id, result.Value.Id);
            Assert.AreEqual(updatedLocal.Description, result.Value.Description);
            Assert.AreEqual(updatedLocal.LocalNumber, result.Value.LocalNumber);
            Assert.AreEqual(updatedLocal.Surface, result.Value.Surface);
            Assert.AreEqual(updatedLocal.NeedsRepair, result.Value.NeedsRepair);
            _mockUserManager.Verify(x => x.FindByNameAsync(user.UserName), Times.Once);
            _mockLocalRepository.Verify(x => x.UpdateLocalAsync(localId, user.Id, It.IsAny<LocalEntity>()), Times.Once);
        }
    }
}