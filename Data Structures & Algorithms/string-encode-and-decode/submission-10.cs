public class Solution {

    public string Encode(IList<string> strs) {

        if (strs.Count == 0) {
            return string.Empty;
        }

        var str = string.Empty;

        foreach (var subStr in strs ) {
            str += subStr.Length;
            str += "#";
            str += subStr;
        }

        Console.WriteLine(str);

        return str;
    }

    public List<string> Decode(string s) {

        if (string.IsNullOrEmpty(s))
        {
            return new List<string>();
        }

        var lists = new List<string>();

        for (int i=0;i<s.Length;) {
            
            string lenStr = GetStringLength(s, i);
            int len = int.Parse(lenStr);
            i = i + lenStr.Length + 1;
            Console.WriteLine(len);
            Console.WriteLine(i);
            
            if (len == 0) {
                lists.Add(string.Empty);
                continue;
            }
            var str = s.Substring(i, len);
            
            lists.Add(str);
            i = i + len;  
            Console.WriteLine(str);
             
            Console.WriteLine(i);
        }

        return lists;
   }

   private string GetStringLength(string s, int index) {
        string len = string.Empty;
        for (int i=index;i<s.Length;i++) {

            if(s[i] == '#') {
                break;
            }
            len += s[i];
        }

        return len;
   }
}
