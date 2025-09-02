using Moq;
using Xunit;
using User.API.Models;
using User.API.Repository;
using User.API.Services;

namespace UserApi.Tests
{
    public class UserServiceTest
    {

        [Fact]
        public async Task UserService_CreateUser_Success()
        {
            //Arrage
            var userRepoMock = new Mock<IUserRepository>();

            //userRepoMock.Setup(x => x.GetByAccountId(It.IsAny<Guid>())).ReturnsAsync((UserModelBase)null);

            userRepoMock.Setup(x => x.CreateUser(It.IsAny<UserModelBase>())).Returns(Task.CompletedTask);

            var testUserDto = new UserDto(Guid.NewGuid(), "art", "lit", "134566", "test user");

            //Act
            var userService = new UserService(userRepoMock.Object);

            await userService.CreateUser(testUserDto);

            // Assert
            userRepoMock.Verify(m => m.CreateUser(It.Is<UserModelBase>(u => u.AccountId == testUserDto.AccountId && u.FirstName == testUserDto.FirstName && u.LastName == testUserDto.LastName && u.Phone == testUserDto.Phone && u.Description == testUserDto.Description)), Times.Once);

        }

        [Fact]
        public async Task UserService_UpdateUser_Success()
        {
            //Arrage
            var userRepoMock = new Mock<IUserRepository>();
            var userModelBaseTest = new UserModelBase()
            {
                Id = Guid.NewGuid(),
                AccountId = Guid.NewGuid(),
                FirstName = "art",
                LastName = "lit",
                Phone = "12345678",
                Description = "test user"
            };
            userRepoMock.Setup(x => x.GetByAccountId(It.IsAny<Guid>())).ReturnsAsync(userModelBaseTest);

            userRepoMock.Setup(x => x.UpdateUser(It.IsAny<UserModelBase>())).Returns(Task.CompletedTask);

            var testUserDto = new UpdateUserDto(userModelBaseTest.AccountId, "artem", "litvinov", "134566", "new test user");

            var userService = new UserService(userRepoMock.Object);

            //Act
            await userService.UpdateUser(testUserDto);

            // Assert
            userRepoMock.Verify(m => m.UpdateUser(It.Is<UserModelBase>(u => u.FirstName == testUserDto.FirstName && u.LastName == testUserDto.LastName && u.Phone == testUserDto.Phone && u.Description == testUserDto.Description)), Times.Once);

        }

        [Fact]
        public async Task UserService_GetUserByAccountId_Success()
        {
            //Arrage
            var mockUserRepository = new Mock<IUserRepository>();

            var userModelBaseTest = new UserModelBase()
            {
                Id = Guid.NewGuid(),
                AccountId = Guid.NewGuid(),
                FirstName = "art",
                LastName = "lit",
                Phone = "12345678",
                Description = "test user"
            };

            mockUserRepository.Setup(x => x.GetByAccountId(It.IsAny<Guid>())).ReturnsAsync(userModelBaseTest);
            var userService = new UserService(mockUserRepository.Object);

            //Act
            var result = await userService.GetUserByAccountId(It.IsAny<Guid>());


            // Assert
            Assert.IsType<UserDto>(result);
            Assert.Equal(userModelBaseTest.Id, result.Id);
            Assert.Equal(userModelBaseTest.AccountId, result.AccountId);
            Assert.Equal(userModelBaseTest.FirstName, result.FirstName);
            Assert.Equal(userModelBaseTest.LastName, result.LastName);
            Assert.Equal(userModelBaseTest.Phone, result.Phone);
            Assert.Equal(userModelBaseTest.Description, result.Description);
            mockUserRepository.Verify(x => x.GetByAccountId(It.IsAny<Guid>()), Times.Once);

        }


        [Fact]
        public async Task UserService_GetAllUsers_Success()
        {
            //Arrage
            var mockUserRepository = new Mock<IUserRepository>();

            var userModelBaseTest1 = new UserModelBase()
            {
                Id = Guid.NewGuid(),
                AccountId = Guid.NewGuid(),
                FirstName = "art",
                LastName = "lit",
                Phone = "12345678",
                Description = "test user"
            };

            var userModelBaseTest2 = new UserModelBase()
            {
                Id = Guid.NewGuid(),
                AccountId = Guid.NewGuid(),
                FirstName = "leo",
                LastName = "lit",
                Phone = "12345678",
                Description = "test user 2"
            };

            var testUsersList = new List<UserModelBase>() { userModelBaseTest1, userModelBaseTest2 };
            mockUserRepository.Setup(x => x.GetAll()).ReturnsAsync(testUsersList);
            var userService = new UserService(mockUserRepository.Object);

            //Act
            var result = await userService.GetAllUsers();


            // Assert
            Assert.Equal(testUsersList.Count, result.Count());
            mockUserRepository.Verify(x => x.GetAll(), Times.Once);

        }

        [Fact]
        public async Task DeleteUser_ShouldDeleteUser_WhenUserExists()
        {
            // Arrange
            var mockUserRepository = new Mock<IUserRepository>();

            var userModelBaseTest = new UserModelBase()
            {
                Id = Guid.NewGuid(),
                AccountId = Guid.NewGuid(),
                FirstName = "art",
                LastName = "lit",
                Phone = "12345678",
                Description = "test user"
            };

            mockUserRepository.Setup(m => m.GetByAccountId(userModelBaseTest.Id)).ReturnsAsync(userModelBaseTest);

            mockUserRepository.Setup(m => m.DeleteUser(userModelBaseTest.Id)).Returns(Task.CompletedTask);

            var userService = new UserService(mockUserRepository.Object);

            // Act
            await userService.DeleteUser(userModelBaseTest.Id);

            // Assert
            mockUserRepository.Verify(m => m.DeleteUser(userModelBaseTest.Id), Times.Once);
        }
    }
}