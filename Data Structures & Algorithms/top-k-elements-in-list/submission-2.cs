public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        Dictionary<int, int> frequency = new();

        foreach (var num in nums) {
            if (!frequency.ContainsKey(num))
                frequency[num] = 0;
            frequency[num]++;
        }

        return frequency.OrderByDescending(x => x.Value).Take(k).Select(x => x.Key).ToArray();
    }
}
