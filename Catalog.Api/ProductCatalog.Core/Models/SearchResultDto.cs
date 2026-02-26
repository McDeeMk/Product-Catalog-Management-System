namespace ProductCatalog.Core.Models
{
    public sealed record SearchResult<T>(
        T Item,
        double Score
    );
}
