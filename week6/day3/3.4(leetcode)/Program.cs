namespace _3._4_leetcode_
{
    internal class Program
    {
        public class Solution
        {
            public int[] ProductExceptSelf(int[] nums)
            {
                if (nums.Length == 0)
                    return new int[0];

                int[] leftProducts = new int[nums.Length];
                leftProducts[0] = 1;

                for(int i = 1;i<leftProducts.Length;i++)
                {
                    leftProducts[i] = leftProducts[i - 1]*nums[i-1];
                }

                int[]rightProducts = new int[nums.Length];
                rightProducts[nums.Length-1] = 1;
                for(int j = nums.Length-2;j>=0;j--)
                {
                    rightProducts[j] = rightProducts[j+1]*nums[j+1];
                }

                int[]answers = new int[nums.Length];
                for(int k = 0;k<answers.Length;k++)
                {
                    answers[k] = leftProducts[k]*rightProducts[k];
                }

                return answers;
            }
        }
    }
}
