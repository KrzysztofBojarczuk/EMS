using EMS.APPLICATION.Features.Employee.Commands;
using EMS.CORE.Entities;
using EMS.CORE.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace EMS.TESTS.FeaturesTests.EmployeeTests.CommandsTests
{
    [TestClass]
    public class DeleteEmployeeListCommandHandleTests
    {
        private Mock<IEmployeeRepository> _mockEmployeeRepository;
        private Mock<UserManager<AppUserEntity>> _mockUserManager;
        private Mock<ILogsRepository> _mockLogsRepository;
        private DeleteEmployeeListCommandHandler _handler;

        [TestInitialize]
        public void Setup()
        {
            _mockEmployeeRepository = new Mock<IEmployeeRepository>();
            _mockLogsRepository = new Mock<ILogsRepository>();
            var store = new Mock<IUserStore<AppUserEntity>>();
            _mockUserManager = new Mock<UserManager<AppUserEntity>>(store.Object, null, null, null, null, null, null, null, null);
            _handler = new DeleteEmployeeListCommandHandler(_mockEmployeeRepository.Object, _mockUserManager.Object, _mockLogsRepository.Object);
        }

        [TestMethod]
        public async Task Handle_ShouldReturnTrue_When_EmployeeListIsDeletedSuccessfully()
        {
            // Arrange
            var employeeListId = Guid.NewGuid();
            var userName = "test-user";
            var appUserId = "user-id-123";
            var expectedResult = true;

            var user = new AppUserEntity
            {
                Id = appUserId,
                UserName = userName
            };

            _mockUserManager.Setup(x => x.FindByNameAsync(userName))
                .ReturnsAsync(user);

            _mockEmployeeRepository.Setup(x => x.DeleteEmployeeListsAsync(employeeListId, appUserId))
                .ReturnsAsync(expectedResult);

            var command = new DeleteEmployeeListCommand(employeeListId, userName);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.IsTrue(result);
            _mockUserManager.Verify(x => x.FindByNameAsync(user.UserName), Times.Once);
            _mockEmployeeRepository.Verify(x => x.DeleteEmployeeListsAsync(employeeListId, appUserId), Times.Once);
        }

        [TestMethod]
        public async Task Handle_ShouldReturnFalse_When_EmployeeListDeletionFails()
        {
            // Arrange
            var employeeListId = Guid.NewGuid();
            var userName = "test-user";
            var appUserId = "user-id-123";
            var expectedResult = false;

            var user = new AppUserEntity
            {
                Id = appUserId,
                UserName = userName
            };

            _mockUserManager.Setup(x => x.FindByNameAsync(userName))
                .ReturnsAsync(user);

            _mockEmployeeRepository.Setup(x => x.DeleteEmployeeListsAsync(employeeListId, appUserId))
                .ReturnsAsync(expectedResult);

            var command = new DeleteEmployeeListCommand(employeeListId, userName);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.IsFalse(result);
            _mockUserManager.Verify(x => x.FindByNameAsync(user.UserName), Times.Once);
            _mockEmployeeRepository.Verify(x => x.DeleteEmployeeListsAsync(employeeListId, appUserId), Times.Once);
        }
    }
}