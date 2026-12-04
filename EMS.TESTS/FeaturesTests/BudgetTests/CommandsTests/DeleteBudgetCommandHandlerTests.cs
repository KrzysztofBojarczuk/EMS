using EMS.APPLICATION.Features.Budget.Commands;
using EMS.CORE.Entities;
using EMS.CORE.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace EMS.TESTS.FeaturesTests.BudgetTests.CommandsTests
{
    [TestClass]
    public class DeleteBudgetCommandHandlerTests
    {
        private Mock<IBudgetRepository> _mockBudgetRepository;
        private Mock<UserManager<AppUserEntity>> _mockUserManager;
        private Mock<ILogsRepository> _mockLogsRepository;
        private DeleteBudgetCommandHandler _handler;

        [TestInitialize]
        public void Setup()
        {
            _mockBudgetRepository = new Mock<IBudgetRepository>();
            _mockLogsRepository = new Mock<ILogsRepository>();
            var store = new Mock<IUserStore<AppUserEntity>>();
            _mockUserManager = new Mock<UserManager<AppUserEntity>>(store.Object, null, null, null, null, null, null, null, null);
            _handler = new DeleteBudgetCommandHandler(_mockBudgetRepository.Object, _mockUserManager.Object, _mockLogsRepository.Object);
        }

        [TestMethod]
        public async Task Handle_ShouldReturnTrue_When_BudgetIsDeletedSuccessfully()
        {
            // Arrange
            var budgetId = Guid.NewGuid();
            var userName = "test-user";
            var appUserId = "user-id-123";
            var expectedResult = true;

            var appUser = new AppUserEntity
            {
                Id = appUserId,
                UserName = userName
            };

            _mockUserManager.Setup(x => x.FindByNameAsync(appUser.UserName))
                .ReturnsAsync(appUser);

            _mockBudgetRepository.Setup(x => x.DeleteBudgetAsync(budgetId, appUser.Id))
                .ReturnsAsync(expectedResult);


            var command = new DeleteBudgetCommand(budgetId, userName);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.IsTrue(result);
            _mockBudgetRepository.Verify(x => x.DeleteBudgetAsync(budgetId, appUser.Id), Times.Once);
        }

        [TestMethod]
        public async Task Handle_ShouldReturnFalse_When_BudgetDeletionFails()
        {
            // Arrange
            var budgetId = Guid.NewGuid();
            var userName = "test-user";
            var appUserId = "user-id-123";
            var expectedResult = false;

            var appUser = new AppUserEntity
            {
                Id = appUserId,
                UserName = userName
            };

            _mockUserManager.Setup(x => x.FindByNameAsync(appUser.UserName))
                .ReturnsAsync(appUser);

            _mockBudgetRepository.Setup(x => x.DeleteBudgetAsync(budgetId, appUser.Id))
                .ReturnsAsync(expectedResult);


            var command = new DeleteBudgetCommand(budgetId, userName);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.IsFalse(result);
            _mockBudgetRepository.Verify(x => x.DeleteBudgetAsync(budgetId, appUser.Id), Times.Once);
        }
    }
}
