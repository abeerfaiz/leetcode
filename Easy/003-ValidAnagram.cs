// Time: O(n), Space: O(1)
public class Solution {
    public bool IsAnagram(string s, string t) {

        if (t.Length != s.Length) {
            return false;
        }

        var checkMap = new Dictionary<char, int>();
        for (int i = 0; i < s.Length; i++) {
            if (checkMap.ContainsKey(s[i])) {
                checkMap[s[i]]++;
            } else {
                checkMap[s[i]] = 1;
            }
        }

        for (int i = 0; i < t.Length; i++) {
            if (checkMap.ContainsKey(t[i])) {
                checkMap[t[i]]--;
            } else {
                return false;
            }
        }

        foreach (int count in checkMap.Values) {
            if (count != 0) {
                return false;
            }
        }

        return true;
    }
}