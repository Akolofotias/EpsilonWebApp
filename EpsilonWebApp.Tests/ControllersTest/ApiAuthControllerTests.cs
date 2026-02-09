using EpsilonWebApp.Controllers;
using EpsilonWebApp.Data;
using EpsilonWebApp.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace EpsilonWebApp.Tests.ControllersTest
{
    public class ApiAuthControllerTests : IDisposable
    {
        private readonly EpsilonWebAppContext _context;
        private readonly ApiAuthController _controller;

        public ApiAuthControllerTests()
        {
            var options = new DbContextOptionsBuilder<EpsilonWebAppContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            _context = new EpsilonWebAppContext(options);

            var inMemorySettings = new Dictionary<string, string?>
            {
                { "Jwt:Key", "super_secret_test_key_12345678901234567890" },
                { "Jwt:Issuer", "TestIssuer" },
                { "Jwt:Audience", "TestAudience" },
                { "Jwt:ExpiryMinutes", "60" }
            };

            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(inMemorySettings)
                .Build();

            _controller = new ApiAuthController(_context, configuration);
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }

        [Fact]
        public async Task Login_WithValidCredentials_ReturnsToken()
        {
            var user = new User {
                Id = Guid.NewGuid(),
                Username = "testuser",
                Role = new Role { Id = Guid.NewGuid(), Name = "Admin" }
            };

            var hasher = new PasswordHasher<User>();
            user.Password = hasher.HashPassword(user, "Password123");

            _context.Roles.Add(user.Role);
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var request = new LoginRequest {
                Username = "testuser",
                Password = "Password123"
            };

            var result = await _controller.Login(request);
            var okResult = Assert.IsType<OkObjectResult>(result);
            var tokenProperty = okResult.Value!.GetType().GetProperty("token");
            Assert.NotNull(tokenProperty);
            var tokenValue = tokenProperty!.GetValue(okResult.Value) as string;
            Assert.False(string.IsNullOrWhiteSpace(tokenValue));
        }

        [Fact]
        public async Task Login_WithInvalidUsername_ReturnsUnauthorized()
        {
            var request = new LoginRequest {
                Username = "unknown",
                Password = "anything"
            };

            var result = await _controller.Login(request);
            var unauthorized = Assert.IsType<UnauthorizedObjectResult>(result);
            Assert.Equal("Invalid username or password", unauthorized.Value);
        }

        [Fact]
        public async Task Login_WithInvalidPassword_ReturnsUnauthorized()
        {
            var user = new User {
                Id = Guid.NewGuid(),
                Username = "testuser2",
                Role = new Role { Id = Guid.NewGuid(), Name = "User" }
            };

            var hasher = new PasswordHasher<User>();
            user.Password = hasher.HashPassword(user, "CorrectPassword!");

            _context.Roles.Add(user.Role);
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var request = new LoginRequest {
                Username = "testuser2",
                Password = "WrongPassword"
            };

            var result = await _controller.Login(request);
            var unauthorized = Assert.IsType<UnauthorizedObjectResult>(result);
            Assert.Equal("Invalid username or password", unauthorized.Value);
        }
    }
}