using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Moq;
using SugarCreamly.Domain.Configuration;
using SugarCreamly.Domain.Entities;
using SugarCreamly.Domain.Interfaces;
using SugarCreamly.Orders.API.Controllers;
using Xunit;

namespace SugarCreamly.Tests.Controllers
{
    public class UsersApiControllerTests
    {
        private readonly Mock<IUserRepository> _mockUserRepo;
        private readonly IOptions<JwtSettings> _jwtOptions;
        private readonly UsersApiController _controller;

        public UsersApiControllerTests()
        {
            _mockUserRepo = new Mock<IUserRepository>();
            _jwtOptions = Options.Create(new JwtSettings
            {
                SecretKey = "SugarCreamlyPasteleriaDigital2026SecretKeyForJwtTokenSigning!",
                Issuer = "SugarCreamly",
                Audience = "SugarCreamlyUsers",
                ExpiryMinutes = 60
            });
            _controller = new UsersApiController(_mockUserRepo.Object, _jwtOptions);
        }

        [Fact]
        public async Task Login_ReturnsToken_WhenCredentialsValid()
        {
            var user = new UserAccount
            {
                Id = "U1",
                Email = "test@test.com",
                PasswordHash = "1234",
                Username = "TestUser",
                Role = "Cliente"
            };
            _mockUserRepo.Setup(r => r.GetByEmailAsync("test@test.com")).ReturnsAsync(user);

            var result = await _controller.Login(new LoginRequest
            {
                Email = "test@test.com",
                Password = "1234"
            });

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var response = Assert.IsType<LoginResponse>(okResult.Value);
            Assert.False(string.IsNullOrEmpty(response.Token));
            Assert.Equal("TestUser", response.Username);
            Assert.Equal("test@test.com", response.Email);
            Assert.Equal("Cliente", response.Role);
        }

        [Fact]
        public async Task Login_ReturnsUnauthorized_WhenCredentialsInvalid()
        {
            _mockUserRepo.Setup(r => r.GetByEmailAsync("wrong@test.com")).ReturnsAsync((UserAccount?)null);

            var result = await _controller.Login(new LoginRequest
            {
                Email = "wrong@test.com",
                Password = "wrong"
            });

            Assert.IsType<UnauthorizedObjectResult>(result.Result);
        }

        [Fact]
        public async Task Login_ReturnsBadRequest_WhenEmailEmpty()
        {
            var result = await _controller.Login(new LoginRequest
            {
                Email = "",
                Password = "1234"
            });

            Assert.IsType<BadRequestObjectResult>(result.Result);
        }

        [Fact]
        public async Task Register_CreatesUser_WhenEmailNotTaken()
        {
            _mockUserRepo.Setup(r => r.GetByEmailAsync("new@test.com")).ReturnsAsync((UserAccount?)null);
            _mockUserRepo.Setup(r => r.CreateAsync(It.IsAny<UserAccount>()))
                .Returns(Task.CompletedTask);

            var result = await _controller.Register(new RegisterRequest
            {
                Username = "NewUser",
                Email = "new@test.com",
                Password = "pass123",
                Role = "Cliente"
            });

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var response = Assert.IsType<LoginResponse>(okResult.Value);
            Assert.False(string.IsNullOrEmpty(response.Token));
            _mockUserRepo.Verify(r => r.CreateAsync(It.IsAny<UserAccount>()), Times.Once);
        }

        [Fact]
        public async Task Register_ReturnsConflict_WhenEmailAlreadyExists()
        {
            _mockUserRepo.Setup(r => r.GetByEmailAsync("existing@test.com"))
                .ReturnsAsync(new UserAccount { Email = "existing@test.com" });

            var result = await _controller.Register(new RegisterRequest
            {
                Username = "User",
                Email = "existing@test.com",
                Password = "pass"
            });

            Assert.IsType<ConflictObjectResult>(result.Result);
        }
    }
}
