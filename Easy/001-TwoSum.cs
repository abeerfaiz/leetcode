// Time: O(n), Space: O(n)
public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        int[] result = new int[2];
        var seen = new Dictionary<int, int>();
        for(int i=0;i<nums.Length;i++){
            int complement = target - nums[i];
            if(seen.ContainsKey(complement)){
                result[0] = seen[complement];
                result[1] = i; 
                return result;
            }else{
                seen[nums[i]] = i;
            }
        }
        return result;
    }
}