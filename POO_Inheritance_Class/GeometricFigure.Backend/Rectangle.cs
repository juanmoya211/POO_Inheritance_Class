namespace GeometricFigures.Backend;
public class Rectangle : Square
{

    // Fields
    private double _b;

    // Constructors
    public Rectangle(string name, double a, double b) : base(name, a)
    {
        Name = name;
        B = b;
    }

    // Properties
    public double B { get => _b; set => _b = ValidateB(value); }
  

    // Methods
    public override double GetArea() { return A * B; }

    public override double GetPerimeter() { return 2 * ( A + B ); }

    private double ValidateB(double value)
    {
        if (value <= 0)
            throw new ArgumentException($"B must be greater than 0.");

        return value;
    }
}



