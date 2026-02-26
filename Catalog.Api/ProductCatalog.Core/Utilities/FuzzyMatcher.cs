namespace ProductCatalog.Core.Utilities
{
    public static class FuzzyMatcher
    {
        public static double CalculateSimilarity(string source, string target)
        {
            if (string.IsNullOrWhiteSpace(source) ||
                string.IsNullOrWhiteSpace(target))
                return 0;

            source = source.ToLowerInvariant();
            target = target.ToLowerInvariant();

            int distance = LevenshteinDistance(source, target);
            int maxLength = Math.Max(source.Length, target.Length);

            if (maxLength == 0)
                return 1;

            return 1.0 - (double)distance / maxLength;
        }

        private static int LevenshteinDistance(string s, string t)
        {
            var dp = new int[s.Length + 1, t.Length + 1];

            for (int i = 0; i <= s.Length; i++)
                dp[i, 0] = i;

            for (int j = 0; j <= t.Length; j++)
                dp[0, j] = j;

            for (int i = 1; i <= s.Length; i++)
            {
                for (int j = 1; j <= t.Length; j++)
                {
                    int cost = s[i - 1] == t[j - 1] ? 0 : 1;

                    dp[i, j] = Math.Min(
                        Math.Min(
                            dp[i - 1, j] + 1,
                            dp[i, j - 1] + 1),
                        dp[i - 1, j - 1] + cost);
                }
            }

            return dp[s.Length, t.Length];
        }
    }
}
