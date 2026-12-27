public class Solution {
    public int Search(int[] nums, int target) {
        
        int l = 0;
        int r = nums.Length - 1;
        int mid = 0;

        // 0  1 2 3 4 5 6  7  8  9
        // -1 0 2 4 6 8 11 14 15 16
        // target 2;

        while (l <= r)
        {
            mid = r + l / 2;
            
            if (nums[mid] > target)
            {
                r = mid - 1;
            }
            else if (nums[mid] < target)
            {
                l = mid + 1;
            }
            else
            {
                return mid;
            }
        }

        return -1;
    }
}
