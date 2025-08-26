// Task08 - Practical Solutions
using System;
using System.Collections.Generic;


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


