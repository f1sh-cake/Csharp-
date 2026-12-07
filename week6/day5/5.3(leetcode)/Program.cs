namespace _5._3_leetcode_
{
    internal class Program
    {
        public class Solution
        {
            //暴力枚举
            public int MaxArea(int[] height)
            {
                int n = height.Length;
                int maxArea = 0;
                for(int left = 0;left<n-1;left++)
                {
                    for(int right = 1;right<n;right++)
                    {
                        int area = (right - left) * Math.Min(height[left], height[right]);
                        maxArea = Math.Max(maxArea, area);
                    }
                }

                return maxArea;
            }
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }
}
