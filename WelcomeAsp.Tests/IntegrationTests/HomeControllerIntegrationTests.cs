using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using Xunit;
using FluentAssertions;

namespace WelcomeAsp.Tests.IntegrationTests
{
    public class HomeControllerIntegrationTests : IClassFixture<TestWebApplicationFactory>
    {
        private readonly TestWebApplicationFactory _factory;
        private readonly HttpClient _client;

        public HomeControllerIntegrationTests(TestWebApplicationFactory factory)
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
            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task Welcome_ShouldReturnHtmlContent()
        {
            // Act
            var response = await _client.GetAsync("/Home/Welcome");
            var content = await response.Content.ReadAsStringAsync();

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            content.Should().Contain("Welcome to ASP.NET Core!");
            content.Should().Contain("Welcome to ASP.NET");
        }

        [Fact]
        public async Task Root_ShouldRedirectToWelcome()
        {
            // Act
            var response = await _client.GetAsync("/");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task Welcome_ShouldContainBootstrapStyling()
        {
            // Act
            var response = await _client.GetAsync("/Home/Welcome");
            var content = await response.Content.ReadAsStringAsync();

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            content.Should().Contain("bootstrap");
            content.Should().Contain("card");
        }

        [Fact]
        public async Task Welcome_ShouldContainCurrentTime()
        {
            // Act
            var response = await _client.GetAsync("/Home/Welcome");
            var content = await response.Content.ReadAsStringAsync();

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            content.Should().Contain("Current time:");
        }
    }
}
