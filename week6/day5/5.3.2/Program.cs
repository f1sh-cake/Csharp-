namespace _5._3._2
{
    internal class Program
    {
        public class Solution
        {
            public int MaxArea(int[] height)
            {
                int left = 0;
                int right = height.Length - 1;
                int maxArea = 0;
                while (left < right)
                {
                    int area = (right-left)*Math.Min(height[left], height[right]);
                    maxArea = Math.Max(maxArea, area);
                    if (height[left] < height[right]) left++;
                    else right--;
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
