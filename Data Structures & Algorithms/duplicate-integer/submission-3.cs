public class Solution {
    public bool hasDuplicate(int[] nums) {
        
        HashSet<int> numsHash = new(nums);

        return nums.Length > numsHash.Count();
    }
}