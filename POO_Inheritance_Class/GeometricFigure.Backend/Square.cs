namespace GeometricFigures.Backend;

public class Square : GeometricFigure
{
    // Fields
    private double _a;

    // Constructors
    public Square(string name, double a)
    { 
        Name = name; 
        A = a; 
    }

    // Properties
    public double A { get => _a; set => _a = ValidateA(value); }


    // Methods
    public override double GetArea() { return A * A; }

    public override double GetPerimeter() { return 4 * A; }

    private double ValidateA(double value)
    {
        if (value <= 0)
            throw new ArgumentException($"A must be greater than 0.");

        return value;
    }
}