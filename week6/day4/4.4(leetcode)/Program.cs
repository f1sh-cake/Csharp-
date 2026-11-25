namespace _4._4_leetcode_
{
    internal class Program
    {
        public class Solution
        {
            public IList<IList<string>> GroupAnagrams(string[] strs)
            {
                Dictionary<string, List<string>> groups = new Dictionary<string, List<string>>();
                foreach (string str in strs)
                {
                    char[] chars = str.ToCharArray();
                    Array.Sort(chars);
                    string key = new string(chars);

                    if (!groups.ContainsKey(key))
                    {
                        groups.Add(key, new List<string>());
                    }
                    groups[key].Add(str);

                }

                IList<IList<string>> results = new List<IList<string>>();

                foreach (List<string> list in groups.Values)
                {
                    results.Add(list);
                }

                return results;
            }
        }
    }
}
