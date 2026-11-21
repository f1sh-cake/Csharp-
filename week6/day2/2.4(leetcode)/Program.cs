namespace _2._4_leetcode_
{
    internal class Program
    {
        public class Solution
        {
            public void Reverse(int[] nums,int left,int right)
            {

                while (left < right)
                {
                    int temp = nums[left];
                    nums[left++] = nums[right];
                    nums[right--] = temp;
                }
            }
            public void Rotate(int[] nums, int k)
            {
                k = k%nums.Length;
                Reverse(nums,0,nums.Length-1);
                Reverse(nums, 0, k - 1);
                Reverse(nums,k,nums.Length-1);
                Console.WriteLine(nums);
            }
        }
    }
}
