using EpsilonWebApp.Controllers;
using EpsilonWebApp.Data;
using EpsilonWebApp.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Security.Claims;

namespace EpsilonWebApp.Tests.ControllersTest
{
    public class AuthControllerTests : IDisposable
    {
        private readonly EpsilonWebAppContext _context;

        public AuthControllerTests()
        {
            var options = new DbContextOptionsBuilder<EpsilonWebAppContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            _context = new EpsilonWebAppContext(options);
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }

        private AuthController CreateControllerWithHttpContext()
        {
            var services = new ServiceCollection();
            services.AddLogging();
            services
                .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme);
            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();

            var provider = services.BuildServiceProvider();

            var httpContext = new DefaultHttpContext {
                RequestServices = provider
            };

            var routeData = new Microsoft.AspNetCore.Routing.RouteData();
            var actionDescriptor = new Microsoft.AspNetCore.Mvc.Controllers.ControllerActionDescriptor();
            var actionContext = new ActionContext(httpContext, routeData, actionDescriptor);

            var controller = new AuthController(_context) {
                ControllerContext = new ControllerContext(actionContext),
                Url = new UrlHelper(actionContext)
            };

            return controller;
        }

        [Fact]
        public async Task Login_WithInvalidUsername_RedirectsToLoginWithError()
        {
            var controller = CreateControllerWithHttpContext();

            var result = await controller.Login("unknown", "pwd", null);

            var redirect = Assert.IsType<RedirectResult>(result);
            Assert.Equal("/login?error=Invalid username or password", redirect.Url);
        }

        [Fact]
        public async Task Login_WithInvalidPassword_RedirectsToLoginWithError()
        {
            var controller = CreateControllerWithHttpContext();

            var role = new Role { Id = Guid.NewGuid(), Name = "User" };
            var user = new User {
                Id = Guid.NewGuid(),
                Username = "testuser",
                Role = role
            };

            var hasher = new Microsoft.AspNetCore.Identity.PasswordHasher<User>();
            user.Password = hasher.HashPassword(user, "CorrectPassword");

            _context.Roles.Add(role);
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var result = await controller.Login("testuser", "WrongPassword", null);

            var redirect = Assert.IsType<RedirectResult>(result);
            Assert.Equal("/login?error=Invalid username or password", redirect.Url);
        }

        [Fact]
        public async Task Login_WithValidCredentials_AndNoReturnUrl_RedirectsToRoot()
        {
            var controller = CreateControllerWithHttpContext();

            var role = new Role { Id = Guid.NewGuid(), Name = "Admin" };
            var user = new User {
                Id = Guid.NewGuid(),
                Username = "admin",
                Role = role
            };

            var hasher = new Microsoft.AspNetCore.Identity.PasswordHasher<User>();
            user.Password = hasher.HashPassword(user, "admin123");

            _context.Roles.Add(role);
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var result = await controller.Login("admin", "admin123", null);

            var redirect = Assert.IsType<RedirectResult>(result);
            Assert.Equal("/", redirect.Url);
        }

        [Fact]
        public async Task Login_WithValidCredentials_AndLocalReturnUrl_RedirectsToReturnUrl()
        {
            var controller = CreateControllerWithHttpContext();

            var role = new Role { Id = Guid.NewGuid(), Name = "User" };
            var user = new User {
                Id = Guid.NewGuid(),
                Username = "user",
                Role = role
            };

            var hasher = new Microsoft.AspNetCore.Identity.PasswordHasher<User>();
            user.Password = hasher.HashPassword(user, "1234");

            _context.Roles.Add(role);
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var result = await controller.Login("user", "1234", "/");

            var redirect = Assert.IsType<RedirectResult>(result);
            Assert.Equal("/", redirect.Url);
        }

        [Fact]
        public async Task Logout_RedirectsToLogin()
        {
            var controller = CreateControllerWithHttpContext();

            var result = await controller.Logout();

            var redirect = Assert.IsType<RedirectResult>(result);
            Assert.Equal("/login", redirect.Url);
        }
    }
}