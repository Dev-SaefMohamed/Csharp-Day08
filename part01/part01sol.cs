// Task08 - Practical Solutions
using System;
using System.Collections.Generic;

#region Part01 - Practical Problems

#region Problem 1: IVehicle Interface
public interface IVehicle
{
    void StartEngine();
    void StopEngine();
}

public class Car : IVehicle
{
    public void StartEngine() => Console.WriteLine("Car engine started.");
    public void StopEngine() => Console.WriteLine("Car engine stopped.");
}

public class Bike : IVehicle
{
    public void StartEngine() => Console.WriteLine("Bike engine started.");
    public void StopEngine() => Console.WriteLine("Bike engine stopped.");
}
#endregion

#region Problem 2: Abstract Shape
public abstract class Shape
{
    public abstract double GetArea();
    public void Display() => Console.WriteLine($"Area: {GetArea()}");
}

public class Rectangle : Shape
{
    public double Width { get; set; }
    public double Height { get; set; }
    public Rectangle(double w, double h) { Width = w; Height = h; }
    public override double GetArea() => Width * Height;
}

public class Circle : Shape
{
    public double Radius { get; set; }
    public Circle(double r) { Radius = r; }
    public override double GetArea() => Math.PI * Radius * Radius;
}
#endregion

#region Problem 3: Product Sorting with IComparable
public class Product : IComparable<Product>
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }

    public int CompareTo(Product other)
    {
        return this.Price.CompareTo(other.Price);
    }
}
#endregion

#region Problem 4: Copy Constructor
public class Student
{
    public int Id { get; set; }
    public string Name { get; set; }
    public double Grade { get; set; }

    public Student(Student s)
    {
        Id = s.Id;
        Name = s.Name;
        Grade = s.Grade;
    }
}
#endregion

#region Problem 5: Explicit Interface Implementation
public interface IWalkable
{
    void Walk();
}

public class Robot : IWalkable
{
    void IWalkable.Walk()
    {
        Console.WriteLine("IWalkable Walk implementation.");
    }

    public void Walk()
    {
        Console.WriteLine("Robot's own Walk method.");
    }
}
#endregion

#region Problem 6: Struct with Encapsulation
public struct Account
{
    private int accountId;
    private string accountHolder;
    private decimal balance;

    public int AccountId { get => accountId; set => accountId = value; }
    public string AccountHolder { get => accountHolder; set => accountHolder = value; }
    public decimal Balance { get => balance; set => balance = value; }
}
#endregion

#region Problem 7: ILogger with Default Implementation
public interface ILogger
{
    void Log(string message)
    {
        Console.WriteLine($"Default Log: {message}");
    }
}

public class ConsoleLogger : ILogger
{
    public void Log(string message)
    {
        Console.WriteLine($"Console Logger: {message}");
    }
}
#endregion

#region Problem 8: Constructor Overloading
public class Book
{
    public string Title { get; set; }
    public string Author { get; set; }

    public Book() { Title = "Unknown"; Author = "Unknown"; }
    public Book(string title) { Title = title; Author = "Unknown"; }
    public Book(string title, string author) { Title = title; Author = author; }
}
#endregion

#endregion // End of Part01


#region Part02 - Practical Problems

#region Problem 1: Shape Series with Interface
public interface IShapeSeries
{
    double GetNextArea();
}

public class SquareSeries : IShapeSeries
{
    private int side = 1;
    public double GetNextArea()
    {
        double area = side * side;
        side++;
        return area;
    }
}

public class CircleSeries : IShapeSeries
{
    private int radius = 1;
    public double GetNextArea()
    {
        double area = Math.PI * radius * radius;
        radius++;
        return area;
    }
}
#endregion

#region Problem 2: Sorting Shapes with IComparable
public class ShapeWithCompare : IComparable<ShapeWithCompare>
{
    public double Area { get; set; }
    public ShapeWithCompare(double area) { Area = area; }

    public int CompareTo(ShapeWithCompare other)
    {
        return this.Area.CompareTo(other.Area);
    }
}
#endregion

#region Problem 3: GeometricShape Hierarchy
public abstract class GeometricShape
{
    public abstract double GetArea();
}

public class Triangle : GeometricShape
{
    public double Base { get; set; }
    public double Height { get; set; }
    public Triangle(double b, double h) { Base = b; Height = h; }
    public override double GetArea() => 0.5 * Base * Height;
}

public class MyRectangle : GeometricShape
{
    public double Width { get; set; }
    public double Height { get; set; }
    public MyRectangle(double w, double h) { Width = w; Height = h; }
    public override double GetArea() => Width * Height;
}
#endregion

#region Problem 4: SelectionSort for Shape Areas
public static class SortHelper
{
    public static void SelectionSort(ShapeWithCompare[] shapes)
    {
        for (int i = 0; i < shapes.Length - 1; i++)
        {
            int minIndex = i;
            for (int j = i + 1; j < shapes.Length; j++)
            {
                if (shapes[j].CompareTo(shapes[minIndex]) < 0)
                    minIndex = j;
            }
            var temp = shapes[i];
            shapes[i] = shapes[minIndex];
            shapes[minIndex] = temp;
        }
    }
}
#endregion

#region Problem 5: Factory Pattern
public static class ShapeFactory
{
    public static GeometricShape CreateShape(string type)
    {
        if (type == "Triangle") return new Triangle(10, 5);
        if (type == "Rectangle") return new MyRectangle(4, 6);
        throw new ArgumentException("Unknown shape type");
    }
}
#endregion

#endregion // End of Part02


