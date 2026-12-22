public class Solution {
    public int[] ProductExceptSelf(int[] nums) {
        int mul = 1;
        var res = new int[nums.Length];
        int zeroNum = 0;
        for (int i =0;i<nums.Length;i++) {
            if (nums[i] != 0) {
                mul = mul*nums[i];
            }
            else {
                zeroNum++;
            }
        }

        if (zeroNum > 1) {
            return new int [nums.Length];
        }
        else if (zeroNum == 1) {
            for (int i =0;i<nums.Length;i++) {
                if (nums[i] != 0) {
                    res[i] = 0;
                }
                else {
                    res[i] = mul;
                }
            }
        }
        else 
        {
            for (int i =0;i<nums.Length;i++) {
                {
                    res[i] = mul / nums[i];
                }
            }
        }

        return res;
    }
}
