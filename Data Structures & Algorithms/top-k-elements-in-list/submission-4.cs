public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {

        
        var ret = new int[k];
        var dict = new Dictionary<int, int> ();
        var highFreq = 0;
        
        for (int i=0; i< nums.Length; i++) {
            if (dict.ContainsKey(nums[i])) {
                dict[nums[i]]++;
            }
            else {
                dict[nums[i]] = 1;
            }
        }

        foreach (var kv in dict) {
            //Console.WriteLine($"({kv.Key},{kv.Value})");
            if (highFreq < kv.Value) {
                highFreq = kv.Value;
            }
        }

        var res = new List<int>[highFreq+1];

        foreach (var kv in dict) {
            if (res[kv.Value] == null) {
                res[kv.Value] = new List<int>();
            }

            res[kv.Value].Add(kv.Key);
        }

        /*for (int i = 0; i <= highFreq;i++) {
            if (res[i] != null) {
                foreach (var a in res[i]) {
                    
                    Console.Write(a);
                    Console.Write(",");
                    
                }
            }
            Console.WriteLine();
        }*/

        var z = 0;
        for (int i = highFreq;i>=0;i--) {

            var temp = res[i];
            if (temp != null) {
                foreach (var x in temp) {
                    ret[z] = x;
                    z++;
                } 
            }

            if (z==k) {
                break;
            }
        }

        return ret;
    }
}
