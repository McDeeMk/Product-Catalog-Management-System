using ProductCatalog.Core.Models;
using ProductCatalog.Core.Utilities;

namespace ProductCatalog.Tests
{
    [TestFixture]
    public class GenericFuzzySearchEngineTests
    {
        private GenericFuzzySearchEngine<ProductDto> _searchEngine;
        private List<ProductDto> _products;

        [SetUp]
        public void Setup()
        {
            _searchEngine = new GenericFuzzySearchEngine<ProductDto>();

            // Fake product data
            _products = new List<ProductDto>
            {
                new ProductDto { Id = 1, Name = "Laptop", Description = "Gaming laptop", Sku = "LAP123", Price = 1200, Quantity = 10, CategoryId = 1 },
                new ProductDto { Id = 2, Name = "Mouse", Description = "Wireless mouse", Sku = "MOU456", Price = 25, Quantity = 50, CategoryId = 1 },
                new ProductDto { Id = 3, Name = "Keyboard", Description = "Mechanical keyboard", Sku = "KEY789", Price = 75, Quantity = 20, CategoryId = 1 }
            };
        }

        [Test]
        public void Search_WithFuzzyTerm_ShouldReturnMatchingProduct()
        {
            // Act: search with a typo "lptop" instead of "Laptop"
            var results = _searchEngine.Search(_products, "lptop", threshold: 0.5).ToList();

            // Assert: should find the Laptop product
            Assert.That(results.Count, Is.EqualTo(1));
            Assert.That(results[0].Item.Name, Is.EqualTo("Laptop"));
            Assert.That(results[0].Score, Is.GreaterThanOrEqualTo(0.5));
        }

        [Test]
        public void Search_WithExactMatch_ShouldReturnProduct()
        {
            var results = _searchEngine.Search(_products, "Mouse").ToList();

            Assert.That(results.Count, Is.EqualTo(1));
            Assert.That(results[0].Item.Name, Is.EqualTo("Mouse"));
        }

        [Test]
        public void Search_WithNoMatch_ShouldReturnEmpty()
        {
            var results = _searchEngine.Search(_products, "Tablet").ToList();

            Assert.That(results, Is.Empty);
        }
    }
}
