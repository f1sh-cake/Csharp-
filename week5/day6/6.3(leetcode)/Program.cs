public class Solution
{
    public void Swap(ref int a, ref int b)
    {
        int temp = a;
        a = b;
        b = temp;
    }

    public void SortColors(int[] nums)
    {
        int left = 0;
        int current = 0;
        int right = nums.Length - 1;

        while (current <= right)
        {
            if (nums[current] == 0)
            {
                Swap( ref nums[left],ref nums[current]);
                left++;
                current++;

            }

            else if (nums[current] == 1)
            {
                current++;
            }

            else if (nums[current] == 2)
            {
                Swap(ref nums[current],ref nums[right]);

                right--;
            }

        }
    }
}
