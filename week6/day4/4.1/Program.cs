namespace _4._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> comboSequence = new List<int> { 101, 205, 101 };


            comboSequence.Add(306);
            comboSequence.Insert(1, 110);
            comboSequence[1] = 101;

            if (comboSequence.Contains(205)) Console.WriteLine("存在");
            else Console.WriteLine("不存在");

            Console.WriteLine($"101第一次出现在{comboSequence.IndexOf(101)}");

            comboSequence.Remove(101);
            comboSequence.RemoveAt(0);

            for (int i = 0; i < comboSequence.Count; i++)
            {
                Console.WriteLine(comboSequence[i]);
            }

            foreach (int id in comboSequence)
            {
                Console.WriteLine(id);
            }

            List<int> copy = new List<int>(comboSequence);
            copy.Sort();

            foreach (int id in comboSequence)
            {
                Console.WriteLine(id);
            }
            
        }
    }
}
