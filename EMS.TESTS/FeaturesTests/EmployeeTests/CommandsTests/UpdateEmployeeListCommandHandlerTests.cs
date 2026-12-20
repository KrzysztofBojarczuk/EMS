using EMS.APPLICATION.Dtos;
using EMS.APPLICATION.Features.Employee.Commands;
using EMS.CORE.Entities;
using EMS.CORE.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace EMS.TESTS.FeaturesTests.EmployeeTests.CommandsTests
{
    [TestClass]
    public class UpdateEmployeeListCommandHandlerTests
    {
        private Mock<IEmployeeRepository> _mockEmployeeRepository;
        private Mock<UserManager<AppUserEntity>> _mockUserManager;
        private Mock<ILogsRepository> _mockLogsRepository;
        private UpdateEmployeeListCommandHandler _handler;

        [TestInitialize]
        public void Setup()
        {
            _mockEmployeeRepository = new Mock<IEmployeeRepository>();
            _mockLogsRepository = new Mock<ILogsRepository>();
            var store = new Mock<IUserStore<AppUserEntity>>();
            _mockUserManager = new Mock<UserManager<AppUserEntity>>(store.Object, null, null, null, null, null, null, null, null);
            _handler = new UpdateEmployeeListCommandHandler(_mockEmployeeRepository.Object, _mockUserManager.Object, _mockLogsRepository.Object);
        }

        [TestMethod]
        public async Task Handle_UpdateEmployeeList_When_ListAlreadyExists_Returns_Failure()
        {
            // Arrange
            var employeeListId = Guid.NewGuid();
            var userName = "test-user";
            var appUserId = "user-id-123";

            var appUser = new AppUserEntity
            {
                Id = appUserId,
                UserName = userName
            };

            var updatedEmployeeListDto = new EmployeeListsCreateDto
            {
                Name = "EmployeeList",
                EmployeeIds = new List<Guid> { Guid.NewGuid(), Guid.NewGuid() }
            };

            _mockUserManager.Setup(x => x.FindByNameAsync(userName)).ReturnsAsync(appUser);

            _mockEmployeeRepository.Setup(x => x.EmployeeListExistsForUpdateAsync(updatedEmployeeListDto.Name, appUserId, employeeListId)).ReturnsAsync(true);

            var command = new UpdateEmployeeListCommand(employeeListId, userName, updatedEmployeeListDto);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsFalse(result.IsSuccess);
            Assert.AreEqual("A list with that name already exists.", result.Error);
            _mockUserManager.Verify(x => x.FindByNameAsync(userName), Times.Once);
            _mockEmployeeRepository.Verify(x => x.EmployeeListExistsForUpdateAsync(updatedEmployeeListDto.Name, appUserId, employeeListId), Times.Once);
            _mockEmployeeRepository.Verify(x => x.UpdateEmployeeListAsync(It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<EmployeeListsEntity>(), It.IsAny<List<Guid>>()), Times.Never);
        }

        [TestMethod]
        public async Task Handle_UpdateEmployeeList_And_Returns_EmployeeList_Successful_Result()
        {
            // Arrange
            var employeeListId = Guid.NewGuid();
            var userName = "test-user";
            var appUserId = "user-id-123";

            var appUser = new AppUserEntity
            {
                Id = appUserId,
                UserName = userName
            };

            var updatedEmployeeListDto = new EmployeeListsCreateDto
            {
                Name = "EmployeeList",
                EmployeeIds = new List<Guid> { Guid.NewGuid(), Guid.NewGuid() }
            };

            var updatedEmployeeList = new EmployeeListsEntity
            {
                Id = employeeListId,
                Name = updatedEmployeeListDto.Name,
            };

            _mockUserManager.Setup(x => x.FindByNameAsync(userName)).ReturnsAsync(appUser);

            _mockEmployeeRepository.Setup(x => x.EmployeeListExistsForUpdateAsync(updatedEmployeeListDto.Name, appUserId, employeeListId)).ReturnsAsync(false);

            _mockEmployeeRepository.Setup(x => x.UpdateEmployeeListAsync(employeeListId, appUserId, It.Is<EmployeeListsEntity>(x => x.Name == updatedEmployeeListDto.Name), updatedEmployeeListDto.EmployeeIds))
                .ReturnsAsync(updatedEmployeeList);

            var command = new UpdateEmployeeListCommand(employeeListId, userName, updatedEmployeeListDto);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual(updatedEmployeeList.Id, result.Value.Id);
            Assert.AreEqual(updatedEmployeeList.Name, result.Value.Name);
            _mockUserManager.Verify(x => x.FindByNameAsync(userName), Times.Once);
            _mockEmployeeRepository.Verify(x => x.EmployeeListExistsForUpdateAsync(updatedEmployeeListDto.Name, appUserId, employeeListId), Times.Once);
            _mockEmployeeRepository.Verify(x => x.UpdateEmployeeListAsync(employeeListId, appUserId, It.IsAny<EmployeeListsEntity>(), updatedEmployeeListDto.EmployeeIds), Times.Once);
        }
    }
}
