namespace ProductCatalog.Core.Models
{
    public class ProductRequestDto
    {
        public int pageno { get; set; }
        public int pageSize { get; set; }
        public string? name { get; set; }
        public string? category { get; set; }
    }
}
