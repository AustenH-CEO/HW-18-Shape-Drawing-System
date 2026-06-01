// This program will demonstrate how to use an abstract class
// Austen Hernandez
// 6/1/26

using System.Drawing;

public class Program
{
    public static void Main()
    {
        Shape circle = new Circle();
        Shape rectangle = new Rectangle();
        Shape triangle = new Triangle();
        circle.Draw();
        rectangle.Draw();
        triangle.Draw();
    }

}
public abstract class Shape
{
    public string Name { get; set; }
    public abstract void Draw();
}
public class Circle : Shape
{
        public override void Draw()
        {
            Console.WriteLine("Drawing a Cirlce.");
        }
}
public class Rectangle : Shape
{
        public override void Draw()
        {
            Console.WriteLine("Drawing a Rectangle.");
        }
}
public class Triangle : Shape
{
    public override void Draw()
    {
        Console.WriteLine("Drawing a Triangle.");
    }
}

