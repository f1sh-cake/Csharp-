namespace _3._3
{
    internal class Program
    {
        public interface IResizable
        {
            void Scale(double factor);
        }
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

        class Circle : Shape, IResizable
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

            public void Scale(double factor)
            {
                if (factor < 0) throw new ArgumentOutOfRangeException(nameof(factor), "变化比例不能小于0");
                Radius *= factor;
            }
            public override double GetArea()
            {
                return Math.PI * Radius * Radius;
            }
        }

        class Rectangle : Shape, IResizable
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

            public void Scale(double factor)
            {
                if (factor < 0) throw new ArgumentOutOfRangeException(nameof(factor), "变化比例不能小于0");
                Width *= factor;
                Height *= factor;
            }

            public override double GetArea()
            {
                return Height * Width;
            }
        }

        static void Main(string[] args)
        {
            Circle circle = new Circle("圆形", 2);
            Rectangle rectangle = new Rectangle("长方形", 3, 4);

            Shape[] shapes = { circle, rectangle };
            IResizable[] resizables = { circle, rectangle };

            foreach (Shape shape in shapes)
            {
                Console.WriteLine(shape.GetSummary());
            }

            foreach (IResizable resizable in resizables)
            {
                resizable.Scale(0.5);
            }

            Console.WriteLine("----缩放后---");
            foreach (Shape shape in shapes)
            {
                Console.WriteLine($"{shape.GetSummary()}");
            }

        }
    }
}