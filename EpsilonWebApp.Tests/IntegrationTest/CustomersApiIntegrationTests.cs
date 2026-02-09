using EpsilonWebApp.Models;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.VisualStudio.Web.CodeGeneration.Design;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Xunit;


namespace EpsilonWebApp.Tests.IntegrationTest
{
    public class CustomersApiIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;

        public CustomersApiIntegrationTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task GetCustomers_WithoutAuth_ReturnsUnauthorized()
        {
            var client = _factory.CreateClient();

            var response = await client.GetAsync("/api/customers");

            Assert.Equal(System.Net.HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task GetCustomers_WithValidJWT_ReturnsSuccess()
        {
            var client = _factory.CreateClient();

            // Login to get JWT token
            var loginResponse = await client.PostAsJsonAsync("/api/auth/login", new {
                Username = "admin",
                Password = "admin123"
            });

            var loginResult = await loginResponse.Content.ReadFromJsonAsync<LoginResult>();

            // Use token to call API
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", loginResult!.Token);

            var response = await client.GetAsync("/api/customers");

            Assert.True(response.IsSuccessStatusCode);
        }
        [Fact]
        public async Task PostAndDeleteCustomers_WithValidJWT_ReturnsSuccess()
        {
            var CustomerId = Guid.NewGuid();
            var client = _factory.CreateClient();

            // Login to get JWT token
            var loginResponse = await client.PostAsJsonAsync("/api/auth/login", new {
                Username = "admin",
                Password = "admin123"
            });

            var loginResult = await loginResponse.Content.ReadFromJsonAsync<LoginResult>();

            // Use token to call API
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", loginResult!.Token);

            var customer = new Customer {
                Id = CustomerId,
                CompanyName = "Epsilon Solutions (New Name)",
                ContactName = "Γιώργος Παπαχαραλαμπους",
                Address = "Λεωφόρος Κηφισίας 100",
                City = "Αθήνα",
                Region = "Αττική",
                PostalCode = "11526",
                Country = "Ελλάδα",
                Phone = "6900000000"
            };

            var response = await client.PostAsJsonAsync("/api/customers",customer);
            
            Assert.True(response.IsSuccessStatusCode);
            var deleteResponse = await client.DeleteAsync($"/api/customers/{CustomerId}");

            Assert.True(deleteResponse.IsSuccessStatusCode);
        }
    }

    public record LoginResult(string Token);
}
