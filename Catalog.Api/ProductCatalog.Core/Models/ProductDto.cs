using ProductCatalog.Core.Interfaces;

namespace ProductCatalog.Core.Models
{
    public record ProductDto : IEntity, IComparable<ProductDto>
    {
        public int Id { get; set; }
        public string Name { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public string Sku { get; init; } = string.Empty;
        public decimal Price { get; init; }
        public int Quantity { get; init; }
        public int CategoryId { get; init; }
        public DateTime CreatedAt { get; init; }
        public DateTime UpdatedAt { get; init; } = System.DateTime.Now;
        public int CompareTo(ProductDto? other)
        {
            if (other is null) return 1;
            int priceComparison = Price.CompareTo(other.Price);
            if (priceComparison != 0) return priceComparison;

            return string.Compare(Name, other.Name, StringComparison.OrdinalIgnoreCase);
        }
    }
}
