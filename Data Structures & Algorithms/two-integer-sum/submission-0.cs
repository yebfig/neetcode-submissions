public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        Dictionary<int, int> dict = [];

        for(int i = 0; i < nums.Length; ++i)
        {
            dict[nums[i]] = i;
        }

        for(int i=0; i< nums.Length; ++i)
        {
            int diff = target - nums[i];
            if(dict.ContainsKey(diff) && i != dict[diff])
            {
                return new int[]{i, dict[diff]};
            }
        }

        return new int[0];
    }
}
