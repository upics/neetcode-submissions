public class Solution {
    public bool IsAnagram(string s, string t) {

        Dictionary<char, int> characters = new();

        for (int i = 0; i < s.Length; i++) {
            
            int totals = characters.GetValueOrDefault(s[i], 0);
            totals++;
            characters[s[i]] = totals;
        }

        for (int i = 0; i < t.Length; i++) {
            int totals = characters.GetValueOrDefault(t[i], 0);
            if (totals == 0)
                return false;
            
            totals--;
            characters[t[i]] = totals;
        }

        foreach (var c in characters.Values) {             
            if (c != 0)
                return false;
        }

        return true;


    }
}
