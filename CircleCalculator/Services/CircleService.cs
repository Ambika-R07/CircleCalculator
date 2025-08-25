using System;

namespace CircleCalculator.Services
{
    public class CircleService : ICircleCalculator
    {
        public double GetArea(double radius) => Math.PI * radius * radius;

        public double GetPerimeter(double radius) => 2 * Math.PI * radius;
    }
}
