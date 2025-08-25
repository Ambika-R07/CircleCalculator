using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Microsoft.AspNetCore.Mvc;
using CircleCalculator.Controllers;
using CircleCalculator.Services;

namespace CircleCalculator.Tests
{
    [TestClass]
    public class CircleControllerTests
    {
        [TestMethod]
        public void GetCircleReport_ShouldReturnOk_WhenRadiusIsValid()
        {
           
            var mock = new Mock<ICircleCalculator>();
            mock.Setup(x => x.GetArea(5)).Returns(78.54);
            mock.Setup(x => x.GetPerimeter(5)).Returns(31.42);

            var controller = new CircleController(mock.Object);

            
            var result = controller.GetCircleReport(5) as OkObjectResult;

            
            Assert.IsNotNull(result);
            Assert.IsInstanceOfType(result.Value, typeof(object));
        }

        [TestMethod]
        public void GetCircleReport_ShouldReturnBadRequest_WhenRadiusIsInvalid()
        {
            
            var mock = new Mock<ICircleCalculator>();
            var controller = new CircleController(mock.Object);

         
            var result = controller.GetCircleReport(0) as BadRequestObjectResult;

           
            Assert.IsNotNull(result);
            Assert.AreEqual("Radius must be greater than zero.", result.Value);
        }
    }
}
