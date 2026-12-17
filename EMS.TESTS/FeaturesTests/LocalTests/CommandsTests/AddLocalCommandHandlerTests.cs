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
    public class AddLocalCommandHandlerTests
    {
        private Mock<ILocalRepository> _mockLocalRepository;
        private Mock<UserManager<AppUserEntity>> _mockUserManager;
        private Mock<ILogsRepository> _mockLogsRepository;
        private AddLocalCommandHandler _handler;

        [TestInitialize]
        public void Setup()
        {
            _mockLocalRepository = new Mock<ILocalRepository>();
            _mockLogsRepository = new Mock<ILogsRepository>();
            var store = new Mock<IUserStore<AppUserEntity>>();
            _mockUserManager = new Mock<UserManager<AppUserEntity>>(store.Object, null, null, null, null, null, null, null, null);
            _handler = new AddLocalCommandHandler(_mockLocalRepository.Object, _mockUserManager.Object, _mockLogsRepository.Object);
        }

        [TestMethod]
        public async Task Handle_AddLocal_And_Returns_Local()
        {
            // Arrange
            var user = new AppUserEntity
            {
                Id = "user-id-123",
                UserName = "test-user"
            };

            var localDto = new LocalCreateDto
            {
                Description = "Local",
                LocalNumber = 1,
                Surface = 250.0,
                NeedsRepair = false
            };

            var localId = Guid.NewGuid();

            _mockUserManager.Setup(x => x.FindByNameAsync(user.UserName)).ReturnsAsync(user);

            _mockLocalRepository.Setup(x => x.AddLocalAsync(It.IsAny<LocalEntity>()))
                .ReturnsAsync((LocalEntity local) =>
                {
                    local.Id = localId;
                    return local;
                });

            var command = new AddLocalCommand(localDto, user.UserName);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual(localId, result.Value.Id);
            Assert.AreEqual(localDto.Description, result.Value.Description);
            Assert.AreEqual(localDto.LocalNumber, result.Value.LocalNumber);
            Assert.AreEqual(localDto.Surface, result.Value.Surface);
            Assert.AreEqual(localDto.NeedsRepair, result.Value.NeedsRepair);
            _mockUserManager.Verify(x => x.FindByNameAsync(user.UserName), Times.Once);
            _mockLocalRepository.Verify(x => x.AddLocalAsync(It.IsAny<LocalEntity>()), Times.Once);
        }
    }
}