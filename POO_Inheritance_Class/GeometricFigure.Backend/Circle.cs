namespace GeometricFigures.Backend;

public class Circle : GeometricFigure
{
    // Field
    private double _r;

    // Constructor
    public Circle(string name, double r)
    {
        Name = name;
        R = r;
    }

    // Property
    public double R
    {
        get => _r;
        set => _r = ValidateR(value);
    }

    // Methods
    public override double GetArea()
    {
        return Math.PI * R * R;
    }

    public override double GetPerimeter()
    {
        return 2 * Math.PI * R;
    }

    private double ValidateR(double value)
    {
        if (value <= 0)
            throw new ArgumentException("R must be greater than 0.");

        return value;
    }
}