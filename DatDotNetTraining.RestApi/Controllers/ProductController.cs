using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DatDotNetTraining.RestApi.Controllers
{
    //https://localhost:7243/api/Product
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetProducts()
        {
            var products = new List<object>
            {
                new { Id = 1, Name = "Laptop", Price = 10.0 },
                new { Id = 2, Name = "Smartphone", Price = 20.0 },
                new { Id = 3, Name = "Tablet", Price = 30.0 }
            };
            return Ok(products);
        }
    }
}
