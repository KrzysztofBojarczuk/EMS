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
            var userName = "test-user";
            var appUserId = "user-id-123";

            var appUser = new AppUserEntity
            {
                Id = appUserId,
                UserName = userName
            };

            var createDto = new BudgetCreateDto
            {
                Budget = 5000.00m
            };

            var expectedId = Guid.NewGuid();

            _mockUserManager.Setup(x => x.FindByNameAsync(userName)).ReturnsAsync(appUser);

            _mockBudgetRepository.Setup(x => x.AddBudgetAsync(It.IsAny<BudgetEntity>()))
                .ReturnsAsync((BudgetEntity budget) =>
                {
                    budget.Id = expectedId;
                    return budget;
                });

            _mockLogsRepository.Setup(x => x.AddAsync(It.IsAny<LogEntity>())).Returns(Task.CompletedTask);

            var command = new AddBudgetCommand(createDto, userName);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual(expectedId, result.Value.Id);
            Assert.AreEqual(createDto.Budget, result.Value.Budget);
            _mockBudgetRepository.Verify(x => x.AddBudgetAsync(It.IsAny<BudgetEntity>()), Times.Once);
            _mockUserManager.Verify(x => x.FindByNameAsync(userName), Times.Once);
        }
    }
}
