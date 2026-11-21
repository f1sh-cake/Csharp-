namespace _2._5
{
    internal class Program
    {
        public class Solution
        {
            public int MissingNumber(int[] nums)
            {
                int  n = nums.Length;
                int sum = ((1+n)*n)/2;
                foreach (int num in nums)
                {
                    sum -= num;
                }
                return sum;
            }
        }
    }
}
