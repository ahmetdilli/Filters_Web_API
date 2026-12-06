using Filters_Web_API.Filters;
using Filters_Web_API.Models.DTO;
using Filters_Web_API.Models.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Filters_Web_API.Controllers
{
    [Route("api/[controller]")]
    [ServiceFilter(typeof(AuthorizationAPIFilter))]
    [ServiceFilter(typeof(ActionAPIFilter))]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IList<Product> _productsList = Services.ProductDataService.Products;
        public ProductController()
        {

        }

        [HttpGet]
        public IActionResult GetAllProducts()
        {

            return Ok(_productsList);
        }

        [ServiceFilter(typeof(ResourceAPIFilter))]
        [HttpGet("{id}")]
        public IActionResult GetProductById(int id)
        {
            var product = _productsList.FirstOrDefault(x => x.Id == id);

            return Ok(product);
        }

        [HttpDelete("{id}")]
        public IActionResult ProductDelete(int id)
        {
            var product = _productsList.First(x => x.Id == id);
            _productsList.Remove(product);

            return Ok(_productsList);
        }

        [ServiceFilter(typeof(WrapResultAPIFilter))]
        [HttpPost]
        public IActionResult ProductAdd([FromBody] ProductDto product)
        {
            if (_productsList.Any())
            {
                _productsList.Add(new Product
                {
                    Id = _productsList.Count + 1,
                    Name = product.Name,
                    Price = product.Price,
                    Stock = product.Stock
                });
            }
            else
            {
                Services.ProductDataService.Products = new List<Product>() { new Product
                {
                    Id = 1,
                    Name = product.Name,
                    Price = product.Price,
                    Stock = product.Stock
                }};
            }

            return Ok(_productsList);
        }
    }
}