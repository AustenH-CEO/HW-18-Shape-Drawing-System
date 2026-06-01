// This program will demonstrate how to use an abstract class
// Austen Hernandez
// 6/1/26

public class Program
{
    public static void Main()
    {
        Circle circle = new Circle();
        Rectangle rectangle = new Rectangle();
        Triangle triangle = new Triangle();
        circle.Draw(circle);
        rectangle.Draw(rectangle);
        triangle.Draw(triangle);


    }

}
public abstract class Shape
{ 
    public void Draw(Shape shape)
    {
        Console.WriteLine("Drawing a " + shape);
    }
}
public class Circle : Shape
{
    private double radius;
    public double Radius
    {
        get { return radius; }
        set { radius = value; }
    }
}
public class Rectangle : Shape
{
    private int length;
    private int width;
    public int Length { get; set; }
    public int Width { get; set; }

}
public class Triangle : Shape
{
    private double height;
    public double Height { get; set; }
}

