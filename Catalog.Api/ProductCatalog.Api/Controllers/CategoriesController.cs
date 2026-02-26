using Microsoft.AspNetCore.Mvc;
using ProductCatalog.Core.Interfaces;
using ProductCatalog.Core.Models;
using ProductCatalog.Core.Utilities;

namespace ProductCatalog.Api.Controllers
{
    [ApiController]
    [Route("api/categories")]
    public class CategoriesController : ControllerBase
    {
        private readonly IRepository<CategoryDto> _categoryRepo;
        private readonly GenericFuzzySearchEngine<CategoryDto> _searchService;

        public CategoriesController(IRepository<CategoryDto> categoryRepo, GenericFuzzySearchEngine<CategoryDto> searchService) 
        {
            _categoryRepo = categoryRepo;
            _searchService = searchService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _categoryRepo.GetAllAsync());

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CategoryDto category)
        {
            if (!IsValidProduct(category,out string err))
            {
                return BadRequest(err);
            }
            
            await _categoryRepo.AddAsync(category);
            return CreatedAtAction(nameof(GetAll), new { id = category.Id }, category);
        }

        [HttpGet]
        [Route("tree")]
        public async Task<IActionResult> BuildTree()
        {
            var categories = await _categoryRepo.GetAllAsync();
            var tree = Core.Utilities.CategoryTreeBuilder.BuildTree(categories.ToList());
           return Ok(tree);
        }


        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string query)
        {
            var products = await _categoryRepo.GetAllAsync();
            var results = _searchService.Search(products, query, 0.1);
            return Ok(results);
        }


        private bool IsValidProduct(CategoryDto category, out string err)
        {
            err = string.Empty;
            if (category is null)
            {
                err = "category data is required.";
            }
            if (category?.Name == null)
            {
                err = "category name is required.";
            }
            if (category?.Description == null)
            {
                err = "category description is required.";
            }
            if(string.IsNullOrEmpty(category?.Description))         
            {
                err = "category description cannot null";
            }
            if(category?.ParentCategoryId != null) 
            {
                if (category.ParentCategoryId > 0)
                {
                    if (_categoryRepo.GetByIdAsync((int)category.ParentCategoryId).Result == null)
                    {
                        err = "invalid parent category Id.";
                    }
                }
            }

            if (!string.IsNullOrEmpty(err)) 
            {
                return false;
            }

            return true;
        }
    }
}
