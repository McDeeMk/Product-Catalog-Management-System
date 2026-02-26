using ProductCatalog.Core.Models;

namespace ProductCatalog.Core.Interfaces
{
    public interface IFuzzySearchEngine<T>
    {
        IEnumerable<SearchResult<T>> Search(
            IEnumerable<T> source,
            string searchTerm,
            double threshold = 0.5);
    }
}
