
public class Solution {
    public bool IsAnagram(string s, string t) {

        if (s.Length != t.Length) {
            return false;
        }

        Dictionary<char, int> ana = new Dictionary<char, int>();

        for (int i = 0;i< s.Length;i++) {
            if (ana.ContainsKey(s[i])) {
                ana[s[i]]++;
            }
            else {
                ana.Add(s[i], 1);
            }

            if(ana.ContainsKey(t[i])) {
                ana[t[i]]--;
            }
            else {
                ana.Add(t[i], -1);
            }
        }

        foreach (var kv in ana) {
            if (kv.Value != 0) {
                return false;
            }
        }

        

        return true;

    }
}
