public class Solution {
    public int FindMin(int[] nums) {
        int l = 0;
        int r = nums.Length - 1;

        int minium = nums.Max();
        int mid = 0;
        while (l <= r)
        {
            if (nums[l] < nums[r])
            {
                return Math.Min(minium, nums[l]);
            }

            mid = (l+r) / 2;
            if (nums[mid] >= nums[l])
            {
                minium = Math.Min (nums[mid], minium);
                l = mid + 1;
            }
            else
            {
                minium = Math.Min (nums[mid], minium);
                r = mid - 1;
            }
        }
        return minium;
    }
}
