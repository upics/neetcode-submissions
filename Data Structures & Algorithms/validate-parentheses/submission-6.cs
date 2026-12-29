public class Solution {
    public bool IsValid(string s) {
        
        Dictionary<char, char> par = new(){
            {')', '('},
            {']', '['},
            {'}', '{'},
        };

        Stack<char> paren = new();
        for (int i = 0; i < s.Length; i++) {
            char cha = s[i];
            if (par.ContainsKey(cha))
            {
                if (paren.Count() > 0 && paren.TryPeek(out char openPar) && openPar == par[cha])
                    paren.Pop();
                else
                    return false;
                    
            }
            else
                paren.Push(cha);
        }

        return paren.Count() == 0;
    }
}
