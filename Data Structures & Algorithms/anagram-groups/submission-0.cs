public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        Dictionary<string, List<string>> dict = new();

        foreach (var s in strs)
        {
            char[] count = new char[26];
            foreach (var c in s)
            {
                count[c - 'a']++;
            }

            string key = new string(count);

            if (!dict.ContainsKey(key))
            {
                dict[key] = new List<string>();
            }
            dict[key].Add(s);
        }

        return dict.Values.ToList();
    }
}
