using EMS.APPLICATION.Dtos;
using EMS.APPLICATION.Features.Budget.Commands;
using EMS.CORE.Entities;
using EMS.CORE.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace EMS.TESTS.Features.BudgetTests.CommandsTests
{
    [TestClass]
    public class AddBudgetCommandHandlerTests
    {
        private Mock<IBudgetRepository> _mockBudgetRepository;
        private Mock<UserManager<AppUserEntity>> _mockUserManager;
        private Mock<ILogsRepository> _mockLogsRepository;
        private AddBudgetCommandHandler _handler;

        [TestInitialize]
        public void Setup()
        {
            _mockBudgetRepository = new Mock<IBudgetRepository>();
            _mockLogsRepository = new Mock<ILogsRepository>();
            var store = new Mock<IUserStore<AppUserEntity>>();
            _mockUserManager = new Mock<UserManager<AppUserEntity>>(store.Object, null, null, null, null, null, null, null, null);
            _handler = new AddBudgetCommandHandler(_mockBudgetRepository.Object, _mockUserManager.Object, _mockLogsRepository.Object);
        }

        [TestMethod]
        public async Task Handle_AddBudget_And_Returns_Budget()
        {
            // Arrange
            var user = new AppUserEntity
            {
                Id = "user-id-123",
                UserName = "test-user"
            };

            var createDto = new BudgetCreateDto
            {
                Budget = 5000.00m
            };

            var expectedId = Guid.NewGuid();

            _mockUserManager.Setup(x => x.FindByNameAsync(user.UserName)).ReturnsAsync(user);

            _mockBudgetRepository.Setup(x => x.AddBudgetAsync(It.IsAny<BudgetEntity>()))
                .ReturnsAsync((BudgetEntity budget) =>
                {
                    budget.Id = expectedId;
                    return budget;
                });

            _mockLogsRepository.Setup(x => x.AddAsync(It.IsAny<LogEntity>())).Returns(Task.CompletedTask);

            var command = new AddBudgetCommand(createDto, user.UserName);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual(expectedId, result.Value.Id);
            Assert.AreEqual(createDto.Budget, result.Value.Budget);
            _mockBudgetRepository.Verify(x => x.AddBudgetAsync(It.Is<BudgetEntity>(budget => budget.AppUserId == user.Id && budget.Budget == createDto.Budget)), Times.Once);
            _mockUserManager.Verify(x => x.FindByNameAsync(user.UserName), Times.Once);
            _mockLogsRepository.Verify(x => x.AddAsync(It.IsAny<LogEntity>()), Times.Once);
        }
    }
}
