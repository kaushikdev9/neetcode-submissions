public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        var anagrams = new Dictionary<string, List<string>>();

        foreach (var str in strs) {
            var anaString = GetAnagramString(str);

            //Console.WriteLine(anaString);

            if (anagrams.ContainsKey(anaString)) {
                anagrams[anaString].Add(str);
            } 
            else {
                anagrams[anaString] = new List<string> { str };
            }
        }

        /*foreach (var test in anagrams) {
            res.Add(test.Value);
        }*/

        return anagrams.Select(x => x.Value).ToList();
    }

    private string GetAnagramString(string str) {

        var alpha = new int [26] ; 
        for (int i=0;i<str.Length;i++) {
            alpha[str[i] - 'a']++;
            //Console.WriteLine(alpha[str[i] - 'a']);
        }

        var ret = string.Empty;

        for (int i=0;i<26;i++) {
            ret += alpha[i] + ',';
        }

        return ret;
    }
}
