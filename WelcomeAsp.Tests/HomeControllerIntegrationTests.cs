using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using Xunit;

namespace WelcomeAsp.Tests
{
    public class HomeControllerIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;
        private readonly HttpClient _client;

        public HomeControllerIntegrationTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
            _client = _factory.CreateClient();
        }

        [Fact]
        public async Task Welcome_ShouldReturnSuccessStatusCode()
        {
            // Act
            var response = await _client.GetAsync("/Home/Welcome");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task Welcome_ShouldReturnHtmlContent()
        {
            // Act
            var response = await _client.GetAsync("/Home/Welcome");
            var content = await response.Content.ReadAsStringAsync();

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Contains("Welcome to ASP.NET Core!", content);
            Assert.Contains("Welcome to ASP.NET", content);
        }

        [Fact]
        public async Task Root_ShouldRedirectToWelcome()
        {
            // Act
            var response = await _client.GetAsync("/");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task Welcome_ShouldContainBootstrapStyling()
        {
            // Act
            var response = await _client.GetAsync("/Home/Welcome");
            var content = await response.Content.ReadAsStringAsync();

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Contains("bootstrap", content);
            Assert.Contains("card", content);
        }

        [Fact]
        public async Task Welcome_ShouldContainCurrentTime()
        {
            // Act
            var response = await _client.GetAsync("/Home/Welcome");
            var content = await response.Content.ReadAsStringAsync();

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Contains("Current time:", content);
        }
    }
}
