using EMS.APPLICATION.Dtos;
using EMS.APPLICATION.Features.Budget.Queries;
using EMS.CORE.Entities;
using EMS.CORE.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace EMS.TESTS.FeaturesTests.BudgetTests.QueriesTests
{
    [TestClass]
    public class GetUserBudgetQueryHandlerTests
    {
        private Mock<IBudgetRepository> _mockBudgetRepository;
        private Mock<UserManager<AppUserEntity>> _mockUserManager;
        private GetUserBudgetQueryHandler _handler;

        [TestInitialize]
        public void Setup()
        {
            _mockBudgetRepository = new Mock<IBudgetRepository>();
            var store = new Mock<IUserStore<AppUserEntity>>();
            _mockUserManager = new Mock<UserManager<AppUserEntity>>(store.Object, null, null, null, null, null, null, null, null);
            _handler = new GetUserBudgetQueryHandler(_mockBudgetRepository.Object, _mockUserManager.Object);
        }

        [TestMethod]
        public async Task Handle_Returns_UserBudget()
        {
            // Arrange
            var userName = "test-user";
            var appUserId = "user-id-123";

            var appUser = new AppUserEntity
            {
                Id = appUserId,
                UserName = userName
            };

            var expectedBudget = new BudgetEntity
            {
                Id = Guid.NewGuid(),
                AppUserId = appUser.Id,
                Budget = 5000.00m,
            };

            _mockUserManager.Setup(x => x.FindByNameAsync(userName)).ReturnsAsync(appUser);

            _mockBudgetRepository.Setup(x => x.GetUserBudgetAsync(appUserId)).ReturnsAsync(expectedBudget);

            var query = new GetUserBudgetQuery(userName);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual(expectedBudget.Id, result.Value.Id);
            Assert.AreEqual(expectedBudget.Budget, result.Value.Budget);
            _mockBudgetRepository.Verify(x => x.GetUserBudgetAsync(appUserId), Times.Once);
        }

        [TestMethod]
        public async Task Handle_Returns_Failure_When_BudgetDoesNotExist()
        {
            // Arrange
            var userName = "test-user";
            var appUserId = "user-id-123";

            var appUser = new AppUserEntity
            {
                Id = appUserId,
                UserName = userName
            };

            _mockUserManager.Setup(x => x.FindByNameAsync(userName)).ReturnsAsync(appUser);

            _mockBudgetRepository.Setup(x => x.GetUserBudgetAsync(appUserId)).ReturnsAsync((BudgetEntity)null);

            var query = new GetUserBudgetQuery(userName);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.IsTrue(result.IsFailure);
            Assert.AreEqual("Budget not found.", result.Error);
            _mockBudgetRepository.Verify(x => x.GetUserBudgetAsync(appUserId), Times.Once);
        }
    }
}
