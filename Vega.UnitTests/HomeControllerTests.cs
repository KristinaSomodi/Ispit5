using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vega.Controllers;

namespace Vega.UnitTests
{
    public class HomeControllerTests
    {
        private readonly HomeController _controller;

        public HomeControllerTests()
        {
            _controller = new HomeController();
        }

        [Fact]
        public void CheckCountValue_ShouldThrowException_WhenNumberIsGreaterThat20()
        {
            int testnumber = 500;

            var exception = Assert.Throws<Exception>(() => _controller.CheckCountValue(testnumber));
            Assert.Equal("Broj je izvan raspona", exception.Message);
        }

        [Fact]
        public void CheckCountValue_WhenNumberIsLessThan20_DisplaySuccessMessage()
        {
            int testnumber = 2;

            var result = _controller.CheckCountValue(testnumber);

            Assert.Equal("Broj je unutar raspona", _controller.ViewBag.Message);
        }

        [Theory]
        [InlineData(2, "Broj je unutar raspona")]
        [InlineData(500, "Broj je izvan raspona")]
        [InlineData(20, "Broj je izvan raspona")]
        public void CheckCountValue_ParametrizedTest(int testNumber, string expectedMessage)
        {
            try
            {
                _controller.CheckCountValue(testNumber);
                Assert.Equal(expectedMessage, _controller.ViewBag.Message);
            }
            catch (Exception ex)
            {
                Assert.Equal(expectedMessage, ex.Message);
            }
        }
    }
}

