namespace _3._1
{
    internal class Program
    {
        abstract class Shape
        {
            private string _name;

            public string Name
            {
                get { return _name; }
                private set
                {
                    if (string.IsNullOrWhiteSpace(value))
                        throw new ArgumentException("名称不能为空", nameof(value));
                    _name = value.Trim();
                }
            }

            public Shape(string name)
            {
                Name = name;   // 走 setter，校验生效
            }

            public abstract double GetArea();

            public string GetSummary()
            {
                return $"图形：{Name},面积:{GetArea():F2}";
            }
        }

        class Circle : Shape
        {
            private double _radius;

            public double Radius
            {
                get { return _radius; }
                private set
                {
                    if (value < 0)
                        throw new ArgumentOutOfRangeException(nameof(Radius), "半径不能小于0");
                    _radius = value;   // 赋字段，不是 Radius
                }
            }

            public Circle(string name, double radius) : base(name)
            {
                Radius = radius;       // 走 setter，校验生效
            }

            public override double GetArea()
            {
                return Math.PI * Radius * Radius;
            }
        }

        class Rectangle : Shape
        {
            private double _height;
            private double _width;

            public double Height
            {
                get { return _height; }
                private set
                {
                    if (value < 0)
                        throw new ArgumentOutOfRangeException(nameof(Height), "高不能小于0");
                    _height = value;   // 赋字段，不是 Height
                }
            }

            public double Width
            {
                get { return _width; }
                private set
                {
                    if (value < 0)
                        throw new ArgumentOutOfRangeException(nameof(Width), "宽不能小于0");
                    _width = value;    // 赋字段，不是 Width
                }
            }

            public Rectangle(string name, double height, double width) : base(name)
            {
                Height = height;       // 走 setter，校验生效
                Width = width;         // 走 setter，校验生效
            }

            public override double GetArea()
            {
                return Height * Width;
            }
        }

        static void Main(string[] args)
        {
            Circle circle = new Circle("训练圆环", 2);
            Rectangle rectangle = new Rectangle("木桩区域", 3, 4);

            Console.WriteLine(circle.GetSummary());
            Console.WriteLine(rectangle.GetSummary());
        }
    }
}