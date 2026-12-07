namespace CalculationEngineDemo;

[CalcCategory("Geometry")]
public class GeometryCalc
{
    [CalcMethod("Computes the area of a circle (pi * r^2)")]
    public double CircleArea(double radius)
    {
        return Math.PI * radius * radius;
    }

    [CalcMethod("Computes the perimeter of a rectangle (2 * (w + h))")]
    public double RectanglePerimeter(double width, double height)
    {
        return 2.0 * (width + height);
    }

    [CalcMethod("Computes the hypotenuse of a right triangle")]
    public double Hypotenuse(double sideA, double sideB)
    {
        return Math.Sqrt((sideA * sideA) + (sideB * sideB));
    }

    // Answers Student Guide §14-4 Thought Question #1 (pp. 14-59 to 14-60):
    // a 0-parameter operation discovered and invoked with an empty argument array.
    [CalcMethod("Returns the mathematical constant Pi (0 parameters)")]
    public double PiConstant()
    {
        return Math.PI;
    }
}
