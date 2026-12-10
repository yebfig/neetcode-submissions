public class Solution {
    public bool IsAnagram(string s, string t) {
        if (s.Length != t.Length) return false;

        Dictionary<char,int> d = s.GroupBy(c=>c)
                                  .ToDictionary(x => x.Key, x => x.Count() );

        return t.GroupBy(c => c).All(g => d.TryGetValue(g.Key, out int count) && count == g.Count());
    }
}
