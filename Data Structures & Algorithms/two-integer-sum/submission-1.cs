public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        //Array.Sort(nums);
        Dictionary<int, int> res = new Dictionary<int, int>();
        
        for (int i=0;i< nums.Length;i++) {
            int otherNum = target - nums[i];

            if (res.ContainsKey(otherNum))
            {
                return i < res[otherNum] ?
                new [] {i, res[otherNum]} :
                new [] {res[otherNum], i};
            }

            res[nums[i]] = i;
        }

        /*int i=0, j=nums.Length - 1;

        while (i < j) {
            if (nums[i] + nums[j] == target) {
                return new [] { i, j};
            }
            else if (nums[i] + nums[j] < target) {
                i++;
            }
            else {
                j--;
            }
        }*/

        return [];
    }
}
