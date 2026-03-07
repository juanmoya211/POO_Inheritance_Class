using System.Globalization;

namespace GeometricFigures.Backend;

public abstract class GeometricFigure
{
    // Properties
    public string Name { get; set; } = null!;

    // Abstractact Methods
    public abstract double GetArea();

    public abstract double GetPerimeter();

    public override string ToString()
    {
        return $"{Name,-15}" +
       $"\t=> Area.....:\t {GetArea().ToString("N5", CultureInfo.InvariantCulture),-12}" +
       $"\tPerimeter:\t {GetPerimeter().ToString("N5", CultureInfo.InvariantCulture),-12}";

        return $"{Name,-15}" +
          $"\t=> Area.....:\t {GetArea(),-12:N5}" +
          $"\tPerimeter:\t {GetPerimeter(),-12:N5}";

    }
}