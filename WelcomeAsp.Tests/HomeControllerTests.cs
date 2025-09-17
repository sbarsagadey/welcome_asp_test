using Microsoft.AspNetCore.Mvc;
using WelcomeAsp.Controllers;
using Xunit;

namespace WelcomeAsp.Tests
{
    public class HomeControllerTests
    {
        private readonly HomeController _controller;

        public HomeControllerTests()
        {
            _controller = new HomeController();
        }

        [Fact]
        public void Welcome_ShouldReturnViewResult()
        {
            // Act
            var result = _controller.Welcome();

            // Assert
            Assert.IsType<ViewResult>(result);
        }

        [Fact]
        public void Welcome_ShouldSetViewBagMessage()
        {
            // Act
            var result = _controller.Welcome() as ViewResult;

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Welcome to ASP.NET Core!", result.ViewBag.Message);
        }

        [Fact]
        public void Welcome_ShouldSetViewBagCurrentTime()
        {
            // Act
            var result = _controller.Welcome() as ViewResult;

            // Assert
            Assert.NotNull(result);
            Assert.NotNull(result.ViewBag.CurrentTime);
            Assert.IsType<string>(result.ViewBag.CurrentTime);
        }

        [Fact]
        public void Index_ShouldRedirectToWelcome()
        {
            // Act
            var result = _controller.Index();

            // Assert
            Assert.IsType<RedirectToActionResult>(result);
            var redirectResult = result as RedirectToActionResult;
            Assert.Equal("Welcome", redirectResult.ActionName);
        }
    }
}