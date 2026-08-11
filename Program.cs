Circle c = new Circle("red", 5);
Rectangle r = new Rectangle("blue", 4, 6);
Triangle t = new Triangle("green", 3, 8);

c.Display();
r.Display();
t.Display();

Console.WriteLine(c.GetColor());
Console.WriteLine(c.Area());

interface IShape
{
    double Area();
}

class Shape
{
    protected string Color; 
    public  Shape(string color)
    {
        Color = color;
    }

    public string GetColor()
    {
       return  Color;
    }

    public virtual void Display()
    {
        Console.WriteLine("I am a " + Color + " shape");
    }

}

class Circle : Shape, IShape
{
    public double Radius;

    public Circle(string color, double radius) : base(color)
    {
        Radius = radius;
    }

    public double Area()
    {
        return 3.14 * Radius * Radius;
    }

    public override void Display()
    {
        Console.WriteLine("I am a " + Color +" Circle with radius " + Radius + " , area: " + Area());
    }
}

class Rectangle : Shape, IShape
{
    public double Width;
    public double Height;

    public Rectangle(string color, double width, double height) :base(color)
    {
        Width = width;
        Height = height;
    }

    public double Area()
    {
        return Width * Height;
    }

    public override void Display()
    {
        Console.WriteLine("I am a " + Color +" Rectraingle with width " + Width + " , height " + Height + " , area: " + Area());
    }
}

class Triangle : Shape, IShape
{
    public double Base;
    public double Height;

    public Triangle(string color, double base1, double height) : base(color)
    {
        Base = base1;
        Height =height;
    }

public double Area()
    {
        return 0.5 * Base * Height;
    }

    public override void Display()
    {
        Console.WriteLine("I am a " + Color +" Traigle with base " + Base + " , height " + Height + " , area: " + Area());
    }

}