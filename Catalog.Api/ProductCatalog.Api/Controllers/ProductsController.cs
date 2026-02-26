using Microsoft.AspNetCore.Mvc;
using ProductCatalog.Core.Interfaces;
using ProductCatalog.Core.Models;
using ProductCatalog.Core.Utilities;

namespace ProductCatalog.Api.Controllers
{
    [ApiController]
    [Route("api/products")]
    public class ProductsController : ControllerBase
    {
        private readonly IRepository<ProductDto> _productRepo;
        private readonly IRepository<CategoryDto> _categoryRepo;
        private readonly GenericFuzzySearchEngine<ProductDto> _searchService; 

        public ProductsController(IRepository<ProductDto> productRepo, IRepository<CategoryDto> categoryRepo, GenericFuzzySearchEngine<ProductDto> searchService) 
        {
            _productRepo = productRepo;
            _searchService = searchService; 
            _categoryRepo = categoryRepo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _productRepo.GetAllAsync());

        [HttpGet("search")] 
        public async Task<IActionResult> Search([FromQuery] string query) 
        { 
            var products = await _productRepo.GetAllAsync();
            var results = _searchService.Search(products, query, 0.1); 
            return Ok(results); 
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromBody] ProductDto product,int id)
        {
            if(id <= 0)
            {
                return BadRequest("Invalid product ID.");
            }
            if (!IsValidProduct(product, out string err))
            {
                return BadRequest(err);
            }
            await _productRepo.UpdateAsync(product, id);
            return CreatedAtAction(nameof(GetAll), new { id = product.Id }, product);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0)
            {
                return BadRequest("Invalid product ID.");
            }
            var product = await _productRepo.GetByIdAsync(id);
            if (product is null)
            {
               return NotFound();
            }
            return Ok(await _productRepo.GetByIdAsync(id));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
            {
                return BadRequest("Invalid product ID.");
            }
            return Ok(_productRepo.DeleteAsync(id));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ProductDto product)
        {
            if (!IsValidProduct(product,out string err))
            {
                return BadRequest(err);
            }
            
            await _productRepo.AddAsync(product);
            return CreatedAtAction(nameof(GetAll), new { id = product.Id }, product);
        }

        private bool IsValidProduct(ProductDto product, out string err)
        {
            err = string.Empty;
            if (product is null)
            {
                err = "Product data is required.";
            }
            if (product?.Name == null)
            {
                err = "Product name is required.";
            }
            if (product?.Description == null)
            {
                err = "Product description is required.";
            }
            if (product?.Sku == null)
            {
                err = "Product SKU is required.";
            }
            if (product?.Price <= 0)
            {
                err = "Product price must be greater than zero.";
            }
            if (product?.Quantity <= 0)
            {
                err = "Product quantity must be greater than zero.";
            }
            if (product?.CategoryId <= 0)
            {
                err = "Product category ID must be greater than zero.";
            }
            if (_categoryRepo.GetByIdAsync(product.CategoryId).Result == null)
            {
                err = "Category Id is invalid /or does not exist in Category Table.";
            }
            if(!string.IsNullOrEmpty(err)) 
            {
                return false;
            }

            return true;
        }
    }
}
