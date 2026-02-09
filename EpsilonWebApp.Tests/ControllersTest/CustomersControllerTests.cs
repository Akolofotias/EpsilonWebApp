using EpsilonWebApp.Controllers;
using EpsilonWebApp.Data;
using EpsilonWebApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace EpsilonWebApp.Tests.ControllersTest
{
    public class CustomersControllerTests : IDisposable
    {
        private readonly EpsilonWebAppContext _context;
        private readonly CustomersController _controller;

        public CustomersControllerTests()
        {
            var options = new DbContextOptionsBuilder<EpsilonWebAppContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new EpsilonWebAppContext(options);
            _controller = new CustomersController(_context);
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }

        #region GetCustomer Tests

        [Fact]
        public async Task GetCustomer_ReturnsAllCustomers()
        {
            var customers = new List<Customer>
            {
                new Customer { Id = Guid.NewGuid(), CompanyName = "Company A", ContactName = "Contact A" },
                new Customer { Id = Guid.NewGuid(), CompanyName = "Company B", ContactName = "Contact B" },
                new Customer { Id = Guid.NewGuid(), CompanyName = "Company C", ContactName = "Contact C" }
            };

            await _context.Customer.AddRangeAsync(customers);
            await _context.SaveChangesAsync();

            var result = await _controller.GetCustomer();
            var actionResult = Assert.IsType<ActionResult<IEnumerable<Customer>>>(result);
            var returnValue = Assert.IsAssignableFrom<IEnumerable<Customer>>(actionResult.Value);
            Assert.Equal(3, returnValue.Count());
        }

        [Fact]
        public async Task GetCustomer_ReturnsEmptyList_WhenNoCustomers()
        {            
            var result = await _controller.GetCustomer();
            var actionResult = Assert.IsType<ActionResult<IEnumerable<Customer>>>(result);
            var returnValue = Assert.IsAssignableFrom<IEnumerable<Customer>>(actionResult.Value);
            Assert.Empty(returnValue);
        }

        #endregion

        #region GetCustomer(Guid id) Tests

        [Fact]
        public async Task GetCustomer_WithValidId_ReturnsCustomer()
        {
            var customerId = Guid.NewGuid();
            var customer = new Customer {
                Id = customerId,
                CompanyName = "Test Company",
                ContactName = "Test Contact"
            };

            await _context.Customer.AddAsync(customer);
            await _context.SaveChangesAsync();
   
            var result = await _controller.GetCustomer(customerId);
            var actionResult = Assert.IsType<ActionResult<Customer>>(result);
            var returnValue = Assert.IsType<Customer>(actionResult.Value);
            Assert.Equal(customerId, returnValue.Id);
            Assert.Equal("Test Company", returnValue.CompanyName);
        }

        [Fact]
        public async Task GetCustomer_WithInvalidId_ReturnsNotFound()
        {
            
            var nonExistentId = Guid.NewGuid();
            var result = await _controller.GetCustomer(nonExistentId);
            Assert.IsType<NotFoundResult>(result.Result);
        }

        #endregion

        #region PutCustomer Tests

        [Fact]
        public async Task PutCustomer_WithValidData_ReturnsNoContent()
        {
            
            var customerId = Guid.NewGuid();
            var customer = new Customer {
                Id = customerId,
                CompanyName = "Original Company",
                ContactName = "Original Contact"
            };

            await _context.Customer.AddAsync(customer);
            await _context.SaveChangesAsync();

            _context.Entry(customer).State = EntityState.Detached;

            var updatedCustomer = new Customer {
                Id = customerId,
                CompanyName = "Updated Company",
                ContactName = "Updated Contact"
            };

            
            var result = await _controller.PutCustomer(customerId, updatedCustomer);
            Assert.IsType<NoContentResult>(result);
            var dbCustomer = await _context.Customer.FindAsync(customerId);
            Assert.Equal("Updated Company", dbCustomer?.CompanyName);
            Assert.Equal("Updated Contact", dbCustomer?.ContactName);
        }

        [Fact]
        public async Task PutCustomer_WithMismatchedId_ReturnsBadRequest()
        {
            var customerId = Guid.NewGuid();
            var differentId = Guid.NewGuid();
            var customer = new Customer {
                Id = differentId,
                CompanyName = "Test Company"
            };
            var result = await _controller.PutCustomer(customerId, customer);
            Assert.IsType<BadRequestResult>(result);
        }

        [Fact]
        public async Task PutCustomer_WithNonExistentId_ReturnsNotFound()
        {
            var nonExistentId = Guid.NewGuid();
            var customer = new Customer {
                Id = nonExistentId,
                CompanyName = "Test Company"
            };
            var result = await _controller.PutCustomer(nonExistentId, customer);
            Assert.IsType<NotFoundResult>(result);
        }

        #endregion

        #region PostCustomer Tests

        [Fact]
        public async Task PostCustomer_WithValidData_ReturnsCreatedAtAction()
        {
            var customer = new Customer {
                Id = Guid.NewGuid(),
                CompanyName = "New Company",
                ContactName = "New Contact",
                Address = "123 Main St",
                City = "Test City",
                Country = "Test Country"
            };
            var result = await _controller.PostCustomer(customer);
            var actionResult = Assert.IsType<ActionResult<Customer>>(result);
            var createdAtActionResult = Assert.IsType<CreatedAtActionResult>(actionResult.Result);
            var returnValue = Assert.IsType<Customer>(createdAtActionResult.Value);

            Assert.Equal(customer.Id, returnValue.Id);
            Assert.Equal("New Company", returnValue.CompanyName);

            var dbCustomer = await _context.Customer.FindAsync(customer.Id);
            Assert.NotNull(dbCustomer);
            Assert.Equal("New Company", dbCustomer.CompanyName);
        }

        [Fact]
        public async Task PostCustomer_AddsCustomerToDatabase()
        {
            var initialCount = await _context.Customer.CountAsync();
            var customer = new Customer {
                Id = Guid.NewGuid(),
                CompanyName = "Another Company"
            };
            await _controller.PostCustomer(customer);
            var finalCount = await _context.Customer.CountAsync();
            Assert.Equal(initialCount + 1, finalCount);
        }
        #endregion

        #region DeleteCustomer Tests

        [Fact]
        public async Task DeleteCustomer_WithValidId_ReturnsNoContent()
        {
            var customerId = Guid.NewGuid();
            var customer = new Customer {
                Id = customerId,
                CompanyName = "To Delete Company"
            };

            await _context.Customer.AddAsync(customer);
            await _context.SaveChangesAsync();

            var result = await _controller.DeleteCustomer(customerId);
            Assert.IsType<NoContentResult>(result);
            var dbCustomer = await _context.Customer.FindAsync(customerId);
            Assert.Null(dbCustomer);
        }

        [Fact]
        public async Task DeleteCustomer_WithInvalidId_ReturnsNotFound()
        {
            var nonExistentId = Guid.NewGuid();
            var result = await _controller.DeleteCustomer(nonExistentId);
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task DeleteCustomer_RemovesCustomerFromDatabase()
        {
            
            var customerId = Guid.NewGuid();
            var customer = new Customer {
                Id = customerId,
                CompanyName = "Delete Test Company"
            };

            await _context.Customer.AddAsync(customer);
            await _context.SaveChangesAsync();
            var initialCount = await _context.Customer.CountAsync();
            await _controller.DeleteCustomer(customerId);
            var finalCount = await _context.Customer.CountAsync();
            Assert.Equal(initialCount - 1, finalCount);
        }
        #endregion

        #region CustomerExists Tests

        [Fact]
        public async Task CustomerExists_WithValidId_ReturnsTrue()
        {
            var customerId = Guid.NewGuid();
            var customer = new Customer {
                Id = customerId,
                CompanyName = "Exists Company"
            };
            await _context.Customer.AddAsync(customer);
            await _context.SaveChangesAsync();
            var exists = _context.Customer.Any(e => e.Id == customerId);
            Assert.True(exists);
        }

        [Fact]
        public void CustomerExists_WithInvalidId_ReturnsFalse()
        {
            var nonExistentId = Guid.NewGuid();
            var exists = _context.Customer.Any(e => e.Id == nonExistentId);
            Assert.False(exists);
        }
        #endregion
    }
}
