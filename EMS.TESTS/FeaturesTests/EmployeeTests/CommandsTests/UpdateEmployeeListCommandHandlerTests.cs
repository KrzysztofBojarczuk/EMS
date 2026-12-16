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

            var user = new AppUserEntity
            {
                Id = "user-id-123",
                UserName = "test-user"
            };

            var updatedEmployeeListDto = new EmployeeListsCreateDto
            {
                Name = "EmployeeList",
                EmployeeIds = new List<Guid> { Guid.NewGuid(), Guid.NewGuid() }
            };

            _mockUserManager.Setup(x => x.FindByNameAsync(user.UserName)).ReturnsAsync(user);

            _mockEmployeeRepository.Setup(x => x.EmployeeListExistsForUpdateAsync(updatedEmployeeListDto.Name, user.Id, employeeListId)).ReturnsAsync(true);

            var command = new UpdateEmployeeListCommand(employeeListId, user.UserName, updatedEmployeeListDto);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsFalse(result.IsSuccess);
            Assert.AreEqual("A list with that name already exists.", result.Error);
            _mockEmployeeRepository.Verify(x => x.EmployeeListExistsForUpdateAsync(updatedEmployeeListDto.Name, user.Id, employeeListId), Times.Once);
            _mockEmployeeRepository.Verify(x => x.UpdateEmployeeListAsync(It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<EmployeeListsEntity>(), It.IsAny<List<Guid>>()), Times.Never);
        }

        [TestMethod]
        public async Task Handle_UpdateEmployeeList_And_Returns_EmployeeList_Successful_Result()
        {
            // Arrange
            var employeeListId = Guid.NewGuid();

            var user = new AppUserEntity
            {
                Id = "user-id-123",
                UserName = "test-user"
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
                AppUserId = user.Id
            };

            _mockUserManager.Setup(x => x.FindByNameAsync(user.UserName)).ReturnsAsync(user);

            _mockEmployeeRepository.Setup(x => x.EmployeeListExistsForUpdateAsync(updatedEmployeeListDto.Name, user.Id, employeeListId)).ReturnsAsync(false);

            _mockEmployeeRepository.Setup(x => x.UpdateEmployeeListAsync(employeeListId, user.Id, It.Is<EmployeeListsEntity>(x => x.Name == updatedEmployeeListDto.Name), updatedEmployeeListDto.EmployeeIds))
                .ReturnsAsync(updatedEmployeeList);

            var command = new UpdateEmployeeListCommand(employeeListId, user.UserName, updatedEmployeeListDto);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual(updatedEmployeeList.Id, result.Value.Id);
            Assert.AreEqual(updatedEmployeeList.Name, result.Value.Name);
            _mockUserManager.Verify(x => x.FindByNameAsync(user.UserName), Times.Once);
            _mockEmployeeRepository.Verify(x => x.EmployeeListExistsForUpdateAsync(updatedEmployeeListDto.Name, user.Id, employeeListId), Times.Once);
            _mockEmployeeRepository.Verify(x => x.UpdateEmployeeListAsync(employeeListId, user.Id, It.Is<EmployeeListsEntity>(x => x.Name == updatedEmployeeListDto.Name), updatedEmployeeListDto.EmployeeIds), Times.Once);
        }
    }
}
