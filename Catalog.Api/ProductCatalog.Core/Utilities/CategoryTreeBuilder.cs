using ProductCatalog.Core.Models;

namespace ProductCatalog.Core.Utilities
{
    public static class CategoryTreeBuilder
    {
        public static List<CategoryNode> BuildTree(List<CategoryDto> categories)
        {
            var lookup = categories.ToDictionary(c => c.Id, c => new CategoryNode
            {
                Id = c.Id,
                Name = c.Name,
                ParentId = c.ParentCategoryId,
                Children = new List<CategoryNode>()
            });
            var rootNodes = new List<CategoryNode>();
            foreach (var node in lookup.Values)
            {
                if (node.ParentId.HasValue && lookup.TryGetValue(node.ParentId.Value, out var parent))
                {
                    parent?.Children?.Add(node);
                }
                else
                {
                    rootNodes.Add(node);
                }
            }
            return rootNodes;
        }
    }
}
