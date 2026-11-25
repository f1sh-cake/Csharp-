
using System;
using System.Collections.Generic;

namespace _4._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<int, string> comboCatalog =
                new Dictionary<int, string>();

            // 1. Add 添加三个连招
            comboCatalog.Add(1, "打击");
            comboCatalog.Add(2, "防御");
            comboCatalog.Add(3, "痛击");

            // 2. 再次添加相同键，观察异常
            Console.WriteLine("再次添加相同键，观察异常");

            try
            {
                comboCatalog.Add(1, "铁波斩");
            }
            catch (ArgumentException)
            {
                Console.WriteLine("添加失败：该编号已经存在！");
            }

            // 3. 用索引器修改已有名称
            Console.WriteLine("修改已有名称");
            comboCatalog[3] = "平和";

            // 4. 用索引器新增一个编号
            comboCatalog[4] = "究极打击";

            // 5. TryGetValue 查询存在的编号
            if (comboCatalog.TryGetValue(1, out string comboName))
            {
                Console.WriteLine($"已找到：{comboName}");
            }
            else
            {
                Console.WriteLine("该连招未登记");
            }

            // TryGetValue 查询不存在的编号
            if (comboCatalog.TryGetValue(5, out string missingName))
            {
                Console.WriteLine($"已找到：{missingName}");
            }
            else
            {
                Console.WriteLine("编号 5 未登记");
            }

            // 6. ContainsKey 查询
            if (comboCatalog.ContainsKey(2))
                Console.WriteLine("编号 2 已登记");
            else
                Console.WriteLine("编号 2 未登记");

            // 7. 删除前遍历 KeyValuePair
            Console.WriteLine("删除前");

            foreach (KeyValuePair<int, string> combo in comboCatalog)
            {
                Console.WriteLine($"{combo.Key}->{combo.Value}");
            }

            // 8. 删除一个连招
            Console.WriteLine("删除编号 3");
            comboCatalog.Remove(3);

            // 9. 复制键到 List，排序后输出
            List<int> comboId = new List<int>(comboCatalog.Keys);

            comboId.Sort();

            Console.WriteLine("排序后");

            foreach (int id in comboId)
            {
                Console.WriteLine($"{id}->{comboCatalog[id]}");
            }
        }
    }
}
