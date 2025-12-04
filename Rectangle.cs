public class Rectangle
{
    private double length;
    private double breadth;
    public double Length
    {
        get => length;
        set => length = value;
    }

    public double Breadth
    {
        get => breadth;
        set => breadth = value;
    }

    // Method to compute area
    public double Area() => Length * Breadth;
    
    // Method to compute perimeter
    public double Perimeter() => 2 * (Length + Breadth);

}