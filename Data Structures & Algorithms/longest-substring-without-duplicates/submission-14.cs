public class Solution {
    public int LengthOfLongestSubstring(string s) {

        int l = 0;
        int r = 0;
        int max = 0;

        HashSet<char> chars = new();
        
        while (r < s.Length)
        {
            if (!chars.Contains(s[r]))
            {
                max = Math.Max(max, r - l + 1);
                chars.Add(s[r]);
                r++;
            }
            else
            {
                chars.Remove(s[l]);
                l++;
            }
        }

        return max;
    }
}
