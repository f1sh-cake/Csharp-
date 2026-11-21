namespace _1._3_补录week5_day7leetcode_
{
    public class Solution
    {
        public int MaxSubArray(int[] nums)
        {
            int maxSum = nums[0];
            int currentSum = nums[0];

            for(int i = 1;i<nums.Length;i++)
            {
                currentSum = Math.Max(nums[i], currentSum + nums[i]);

                maxSum  = Math.Max(maxSum, currentSum);
            }
            return maxSum;
        }
    }

    public class Solution2
    {
        public int MaxProfit(int[] prices)
        {
            int maxProfit = 0;
            int minPrice = prices[0];

            for(int i = 1;i<prices.Length;i++)
            {
                if (prices[i]<minPrice) minPrice = prices[i];
                maxProfit = Math.Max(maxProfit, prices[i]-minPrice);
                
            }
            return maxProfit;
        }
    }
}