using System.Drawing;

namespace _5._1
{
    internal class Program
    {
        public class Shape
        {
            public string Name { get; set; }

            public Shape(string name)
            {
                Name = name;
            }
        }

        public class Circle : Shape
        {
            public double Radius { get; set; }

            public Circle(string name, double radius) : base(name)
            {
                Radius = radius;
            }

            public double GetArea()
            {
                return Math.PI * Radius * Radius;
            }
        }

        public class Rectangle : Shape
        {
            public double Width { get; set; }
            public double Height { get; set; }

            public Rectangle(string name, double width, double height) : base(name)
            {
                Width = width;
                Height = height;
            }

            public double GetArea()
            {
                return Width * Height;
            }
        }
        public static void Swap<T>(ref T left, ref T right)
        {
            T temp = left;
            left = right;
            right = temp;
        }
        static void Main(string[] args)
        {
            int a = 17, b = 42;
            Swap(ref a, ref b);
            Console.WriteLine(a + " " + b);

            string first = "裂地斩", second = "回旋踢";
            Swap(ref first, ref second);
            Console.WriteLine(first + " " + second);

            Shape circle = new Circle("训练圆环", 2);
            Shape rectangle = new Rectangle("木桩区域", 3, 4);
            Swap(ref circle, ref rectangle);
            Console.WriteLine(circle.Name);
            Console.WriteLine(rectangle.Name);
        }
    }
}
