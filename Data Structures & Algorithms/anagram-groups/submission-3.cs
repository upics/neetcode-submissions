public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        Dictionary<string, List<string>> groupedAnagrams = new();

        foreach (var anagram in strs) {
            Char[] letters = anagram.ToCharArray();
            Array.Sort(letters);
            string sortedS = new string(letters);
            if (!groupedAnagrams.ContainsKey(sortedS))
                groupedAnagrams[sortedS] = new List<string>();
            
            groupedAnagrams[sortedS].Add(anagram);
        }

        return groupedAnagrams.Values.ToList();
    }
}