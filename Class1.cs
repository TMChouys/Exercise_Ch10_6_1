using System;

public abstract class Shape
{
    public int X;
    public int Y;
    public Shape(int x, int y)
    {// 建構子
        X = x;
        Y = y;
    }
    public abstract double Area(); // 抽象方法
}
public class Circle : Shape
{ // 繼承抽象類別的子類別
    public int R;
    public Circle(int x, int y, int r) : base(x, y)
    {
        R = r;
    }
    public override double Area()
    {
        return (3.1415 * R * R);
    }
}

