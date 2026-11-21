namespace _2._3_补录week5_day1leetcode_
{
    internal class Program
    {
        public class Solution
        {
            public void Rotate(int[] nums, int k)
            {
                if (nums.Length == 0)
                    return;

                k = k % nums.Length;

                int[] moveNums = new int[k];

                int count = 0;

                // 1. 保存数组末尾的 k 个元素
                while (count < k)
                {
                    moveNums[count] = nums[nums.Length - k + count];
                    count++;
                }

                // 2. 将前面的元素整体向后移动 k 位
                for (int i = nums.Length - 1; i >= k; i--)
                {
                    nums[i] = nums[i - k];
                }

                // 3. 将保存的 k 个元素放到数组开头
                for (int j = 0; j < k; j++)
                {
                    nums[j] = moveNums[j];
                }
            }
        }
    }
}
