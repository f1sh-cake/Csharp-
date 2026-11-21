namespace _6._1
{
    internal class Program
    {
        class Student
        {
            private readonly int studentId;
            public int StudentId
            {
                get
                {
                    return studentId;
                }
            }
            private string name = "";
            public string Name
            {
                get
                {
                    return name;
                }
                set
                {
                    if (string.IsNullOrWhiteSpace(value))
                    {
                        throw new ArgumentException(nameof(value), "姓名不能为空");
                    }
                    name = value.Trim();
                }
            }

            private int score;
            public int Score
            {
                get
                {
                    return score;
                }
                set
                {
                    if (value > 100 || value < 0)
                    {
                        throw new ArgumentOutOfRangeException(nameof(value), "分数0-100内");
                    }
                    score = value;
                }
            }

            public bool IsPass
            {
                get
                {
                    return score >= 60;
                }
            }

            public string GetGrade()
            {
                if (score >= 90) return "A";
                else if (score >= 80) return "B";
                else if (score >= 70) return "C";
                else if (score >= 60) return "D";
                else return "F";
            }

            public Student(int studentId, string name, int score)
            {
                this.studentId = studentId;
                Name = name;
                Score = score;
            }
        }

        static void AddStudent(Student[] students, ref int count)
        {
            if (count == students.Length)
            {
                Console.WriteLine("学生人数已满！");
                return;
            }

            Console.Write("请输入学号：");
            if (!int.TryParse(Console.ReadLine(), out int studentId))
            {
                Console.WriteLine("学号输入错误！");
                return;
            }

            Console.Write("请输入姓名：");
            string name = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("姓名不能为空！");
                return;
            }

            name = name.Trim();

            // 检查学号是否重复
            for (int i = 0; i < count; i++)
            {
                if (students[i].StudentId == studentId)
                {
                    Console.WriteLine("学号已经存在！");
                    return;
                }
            }

            // 检查姓名是否重复
            for (int i = 0; i < count; i++)
            {
                if (students[i].Name == name)
                {
                    Console.WriteLine("姓名已经存在！");
                    return;
                }
            }

            Console.Write("请输入成绩：");
            if (!int.TryParse(Console.ReadLine(), out int score))
            {
                Console.WriteLine("成绩输入错误！");
                return;
            }

            if (score < 0 || score > 100)
            {
                Console.WriteLine("成绩必须在 0-100 之间！");
                return;
            }

            students[count++] = new Student(studentId, name, score);

            Console.WriteLine("添加成功！");
        }

        static int FindStudent(Student[] students, int count, string name)
        {
            for (int i = 0; i < count; i++)
            {
                if (students[i].Name == name)
                {
                    return i;
                }
            }

            return -1;
        }
        static void DeleteStudent(Student[] students, ref int count, string name)
        {
            int index = FindStudent(students, count, name);

            if (index == -1)
            {
                Console.WriteLine("没有找到该学生！");
                return;
            }

            for (int i = index; i < count - 1; i++)
            {
                students[i] = students[i + 1];
            }

            Array.Clear(students, count - 1, 1);

            count--;

            Console.WriteLine("删除成功！");
        }

        static void SortByDescending(Student[] students, int count)
        {
            for (int i = 0; i < count - 1; i++)
            {
                bool isSwapped = false;
                for (int j = 0; j < count - 1 - i; j++)
                {
                    if (students[j].Score < students[j + 1].Score)
                    {
                        Student temp = students[j];
                        students[j] = students[j + 1];
                        students[j + 1] = temp;
                        isSwapped = true;
                    }
                }
                if (!isSwapped) break;
            }
        }

        static double GetAverage(Student[] students, int count)
        {
            if (count == 0)
            {
                return 0;
            }

            int sum = 0;

            for (int i = 0; i < count; i++)
            {
                sum += students[i].Score;
            }

            return (double)sum / count;
        }

        static void GetMaxAndMin(
    Student[] students,
    int count,
    out int max,
    out int min)
        {
            max = students[0].Score;
            min = students[0].Score;

            for (int i = 1; i < count; i++)
            {
                if (students[i].Score > max)
                {
                    max = students[i].Score;
                }

                if (students[i].Score < min)
                {
                    min = students[i].Score;
                }
            }
        }

        static int GetPassCount(Student[] students, int count)
        {
            int passCount = 0;

            for (int i = 0; i < count; i++)
            {
                if (students[i].IsPass)
                {
                    passCount++;
                }
            }

            return passCount;
        }

        static void ShowAll(Student[] students, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("当前没有学生！");
                return;
            }

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine(
                    $"学号：{students[i].StudentId} " +
                    $"姓名：{students[i].Name} " +
                    $"成绩：{students[i].Score} " +
                    $"等级：{students[i].GetGrade()}");
            }
        }
        static void Main(string[] args)
        {
            const int MAX_STUDENTS = 30;

            Student[] students = new Student[MAX_STUDENTS];
            int count = 0;

            AddStudent(students, ref count);
            AddStudent(students, ref count);

            ShowAll(students, count);

        }
    }
}
