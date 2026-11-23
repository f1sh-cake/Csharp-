namespace _3._4._2
{
    internal class Program
    {
        public class Solution
        {
            public int[] ProductExceptSelf(int[] nums)
            {
                int n = nums.Length;
                int[]answers = new int[n];

                int left = 1;

                for (int i = 0; i < n; i++)
                {
                    answers[i] = left;
                    left *= nums[i];
                }

                int right = 1;
                for(int j = n-1;j>=0;j--)
                {
                    answers[j] *= right;
                    right *= nums[j];
                }

                return answers;
            }
        }
    }
}
