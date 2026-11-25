
namespace _4._3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> comboSequence = new List<int>
            {
                1,
                2,
                3,
                1
            };

            Dictionary<int, string> comboCatalog = new Dictionary<int, string>
            {
                {1, "打击"},
                {2, "防御"},
                {3, "铁波斩"}
            };

            Console.WriteLine("按原序列顺序翻译输出");

            foreach (int combo in comboSequence)
            {
                Console.WriteLine($"{combo}->{comboCatalog[combo]}");
            }

            // 插入一个尚未登记的编号
            comboSequence.Insert(4, 4);

            Console.WriteLine("插入未登记编号后播放");

            foreach (int combo in comboSequence)
            {
                if (comboCatalog.ContainsKey(combo))
                {
                    Console.WriteLine($"{combo}->{comboCatalog[combo]}");
                }
                else
                {
                    Console.WriteLine($"{combo}->未登记");
                }
            }

            // 补登记
            comboCatalog.Add(4, "旋风斩");

            Console.WriteLine("补登记后再播放");

            foreach (int combo in comboSequence)
            {
                if (comboCatalog.ContainsKey(combo))
                {
                    Console.WriteLine($"{combo}->{comboCatalog[combo]}");
                }
                else
                {
                    Console.WriteLine($"{combo}->未登记");
                }
            }

            // 修改连招名称
            comboCatalog[3] = "痛击";

            // 删除一个图鉴条目
            comboCatalog.Remove(4);

            Console.WriteLine("删除图鉴条目后重新播放");

            foreach (int combo in comboSequence)
            {
                if (comboCatalog.ContainsKey(combo))
                {
                    Console.WriteLine($"{combo}->{comboCatalog[combo]}");
                }
                else
                {
                    Console.WriteLine($"{combo}->未登记");
                }
            }

            // 复制图鉴键并排序
            List<int> sortedKeys = new List<int>(comboCatalog.Keys);
            sortedKeys.Sort();

            Console.WriteLine("按排序后的图鉴键输出");

            foreach (int id in sortedKeys)
            {
                Console.WriteLine($"{id}->{comboCatalog[id]}");
            }
        }
    }
}
