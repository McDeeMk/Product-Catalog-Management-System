namespace ProductCatalog.Core.Utilities
{
    using ProductCatalog.Core.Interfaces;
    using ProductCatalog.Core.Models;
    using System.Reflection;

    public class GenericFuzzySearchEngine<T> : IFuzzySearchEngine<T>
    {
        private static readonly PropertyInfo[] _properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

        public IEnumerable<SearchResult<T>> Search(IEnumerable<T> source, string searchTerm, double threshold = 0.5)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return Enumerable.Empty<SearchResult<T>>();

            var results = new List<SearchResult<T>>();

            foreach (var item in source)
            {
                double bestScore = 0;

                foreach (var prop in _properties)
                {
                    var value = prop.GetValue(item);
                    if (value == null)
                        continue;

                    string text = value.ToString()!;
                    double score = FuzzyMatcher.CalculateSimilarity(text, searchTerm);

                    if (score > bestScore)
                        bestScore = score;
                }

                if (bestScore >= threshold)
                {
                    results.Add(new SearchResult<T>(item, bestScore));
                }
            }

            return results.OrderByDescending(r => r.Score).ToList();
        }
    }
}
