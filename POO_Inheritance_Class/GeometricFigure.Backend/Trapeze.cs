namespace GeometricFigures.Backend;

public class Trapeze: Triangle
{
    // Fields
    private double _d;

    // Constructors
    public Trapeze(string name, double a, double b, double h, double c, double d) : base(name, a, b, h, c)
    {
        D = d;
    }

    // Properties
    public double D { get => _d; set => _d = ValidateD(value); }

    // Methods
    public override double GetArea() { return (B + D) * H / 2;}

    public override double GetPerimeter() { return A + B + C + D; }

    private double ValidateD(double value)
    {
        if (value <= 0)
            throw new ArgumentException($"D must be greater than 0.");

        return value;
    }
}
