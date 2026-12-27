public class Solution {
    public int Search(int[] nums, int target) {
        
        int l = 0;
        int r = nums.Length - 1;

        int mid = 0;
        while (l <= r)
        {
            mid = l + (r - l) / 2;
            
            if (nums[mid] > target)
            {
                r--;
            }
            else if (nums[mid] < target)
            {
                l++;
            }
            else
            {
                return mid;
            }
        }

        return -1;
    }
}
