public class Solution {
    public bool hasDuplicate(int[] nums) {
        
        HashSet<int> numsHash = new();

        for (int i = 0; i < nums.Length; i++) {
            numsHash.Add(nums[i]);
        }

        return nums.Length > numsHash.Count();
    }
}