public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        Dictionary<int, int> numbers = new();
        for (int i = 0; i < nums.Length; i++) {
            
            int search = target - nums[i];
            if (numbers.ContainsKey(search))
                return new int[]{numbers[search], i};
            
            numbers[nums[i]] = i;
        }
        
        return [];
    }
}
