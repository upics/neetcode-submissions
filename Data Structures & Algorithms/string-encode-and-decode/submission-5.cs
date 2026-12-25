public class Solution {

    public string Encode(IList<string> strs) {
        StringBuilder result = new();
        foreach (var str in strs) {
            result.Append($"{str.Length}");
            result.Append("$");
            result.Append(str);
        }
        return result.ToString();
    }

    public List<string> Decode(string s) {
        
        int l = 0;
        int last = 0;
        List<string> result = new();
        while(l < s.Length)
        {
            if (s[l] == '$')
            {

                int.TryParse(s.Substring(last, l-last), out int lenght);
                result.Add(s.Substring(l+1, lenght));
                last = l + 1 + lenght;
                l = last;
            }
            else
                l++;
            
        }

        return result;
   }
}
