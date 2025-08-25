using Microsoft.AspNetCore.Mvc;
using CircleCalculator.Services;

namespace CircleCalculator.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CircleController : ControllerBase
    {
        private readonly ICircleCalculator _calculator;

        public CircleController(ICircleCalculator calculator)
        {
            _calculator = calculator;
        }

        [HttpGet("{radius}")]
        public IActionResult GetCircleReport(double radius)
        {
            if (radius <= 0)
                return BadRequest("Radius must be greater than zero.");

            var area = _calculator.GetArea(radius);
            var perimeter = _calculator.GetPerimeter(radius);

            return Ok(new
            {
                Radius = radius,
                Area = area,
                Perimeter = perimeter
            });
        }
    }
}
