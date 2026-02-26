using ProductCatalog.Core.Interfaces;

namespace ProductCatalog.Core.Models
{
    public record CategoryDto : IEntity
    {
        public int Id { get; set; }
        public string Name { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public int? ParentCategoryId { get; init; }
    }
}