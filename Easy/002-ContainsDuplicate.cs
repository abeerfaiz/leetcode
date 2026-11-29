// Time: O(n), Space: O(n)
public class Solution {
    public bool ContainsDuplicate(int[] nums) {
        
        var set = new HashSet<int>();

        foreach(int n in nums){
            if(!set.Add(n)){
                return true;
            }
        }
        return false;
    }
}