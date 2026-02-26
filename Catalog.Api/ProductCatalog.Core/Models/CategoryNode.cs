namespace ProductCatalog.Core.Models
{
    public class CategoryNode
    {
        public int Id { get; set; }   
        public string? Name { get; set; }     
        public int? ParentId { get; set; }     
        public List<CategoryNode>? Children { get; set; } 
    }
}
