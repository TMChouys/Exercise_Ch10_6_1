namespace Exercise_Ch10_6_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Circle c = new Circle(15, 25, 20);
            Console.WriteLine("圓心(X,Y): (" + c.X + "," + c.Y + ")");
            Console.WriteLine("圓半徑： " + c.R);
            Console.WriteLine("圓面積： " + c.Area());
            Console.Read();

        }
    }
}
