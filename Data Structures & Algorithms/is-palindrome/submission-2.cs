public class Solution {
    public bool IsPalindrome(string s) {
        string lowerS = s.ToLower();
        int len = s.Length;
        int i =0, j = len - 1;
        Console.WriteLine(lowerS);
        while (i < j) {
            Console.WriteLine($"i:{lowerS[i]}, j: {lowerS[j]}");
            if(!IsAlphaNumeric(lowerS[i])) {
                i++;
                continue;
            }

            if (!IsAlphaNumeric(lowerS[j])) {
                j--;
                continue;
            }

            if (lowerS[i] == lowerS[j]) {
                i++;
                j--;
                continue;
            }

            return false;
        }

        return true;
    }

    private bool IsAlphaNumeric(char c) {
        return char.IsLetterOrDigit(c);
    }
}
