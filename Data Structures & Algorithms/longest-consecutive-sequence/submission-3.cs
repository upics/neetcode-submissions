public class Solution {
    public int LongestConsecutive(int[] nums) {
        HashSet<int> longest = new();
        int measure = 0;
        for (int i = 0; i < nums.Length; i++) {
            longest.Add(nums[i]);
        }


        foreach (var item in longest) {
            if(!longest.Contains(item -1))
            {
                int l = 1;
                while(longest.Contains(item+l))
                {
                    l++;
                }
                measure = Math.Max(measure, l);    
            }
        }
        return measure;
    }
}
