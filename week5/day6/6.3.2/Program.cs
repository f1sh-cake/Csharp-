namespace _6._3._2
{
    //两次遍历
    public class Solution
    {
        public void SortColors(int[] nums)
        {
            int count0 = 0;
            int count1 = 0;
            int count2 = 0;

            foreach (int x in nums)
            {
                if (x == 0) count0++;
                else if(x==1) count1++;
                else count2++;
            }

            int index = 0;

            for (int i = 0; i < count0; i++)
            {
                nums[index++] = 0;
            }

            for (int i = 0; i < count1; i++)
            {
                nums[index++] = 1;
            }

            for (int i = 0; i < count2; i++)
            {
                nums[index++] = 2;
            }
        }
    }
}
