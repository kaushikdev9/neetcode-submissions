public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        var anagrams = new Dictionary<string, List<string>>();

        foreach (var str in strs) {
            var anaString = GetAnagramString(str);

            if (anagrams.ContainsKey(anaString)) {
                anagrams[anaString].Add(str);
            } 
            else {
                anagrams[anaString] = new List<string> { str };
            }
        }

        return anagrams.Select(x => x.Value).ToList();
    }

    private string GetAnagramString(string str) {

        var alpha = new int [26] ; 
        for (int i=0;i<str.Length;i++) {
            alpha[str[i] - 'a']++;
        }

        var ret = string.Empty;

        for (int i=0;i<26;i++) {
            ret += alpha[i] + ',';
        }

        return ret;
    }
}
