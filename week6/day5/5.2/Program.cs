namespace _5._2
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
        static void ReverseRange<T>(List<T> items, int left, int right)
        {
            if (left < 0 || left >= items.Count)
                throw new ArgumentOutOfRangeException(nameof(left), "left超出范围");

            if (right < 0 || right >= items.Count)
                throw new ArgumentOutOfRangeException(nameof(right), "right超出范围");

            if (left > right)
                throw new ArgumentException("left不能大于right");

            while (left < right)
            {
                T temp = items[left];
                items[left] = items[right];
                items[right] = temp;

                left++;
                right--;
            }
        }

        static void Main(string[] args)
        {
            List<int> ids = new List<int> { 10, 20, 30, 40, 50 };
            List<string> names = new List<string> { "A", "B", "C", "D" };

            Circle circle = new Circle("圆形", 5);
            Rectangle rectangle = new Rectangle("矩形", 4, 6);

            List<Shape> shapes = new List<Shape> { circle, rectangle };

            // 1. 反转 int 类型的 1..4
            ReverseRange(ids, 1, 4);

            Console.WriteLine("int类型：");
            foreach (int id in ids)
            {
                Console.Write(id + " ");
            }

            Console.WriteLine("\n");

            // 2. 反转 string 类型的 1..2
            ReverseRange(names, 1, 2);

            Console.WriteLine("string类型：");
            foreach (string name in names)
            {
                Console.Write(name + " ");
            }

            Console.WriteLine("\n");

            // 3. 反转 Shape 类型的全部元素
            ReverseRange(shapes, 0, shapes.Count - 1);

            Console.WriteLine("Shape类型：");
            foreach (Shape shape in shapes)
            {
                Console.WriteLine(
                    $"名称：{shape.Name}"
                );

                if (shape is Circle c)
                {
                    Console.WriteLine($"面积：{c.GetArea():F2}");
                }
                else if (shape is Rectangle r)
                {
                    Console.WriteLine($"面积：{r.GetArea():F2}");
                }
            }
        }
    }
}
