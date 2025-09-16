using Microsoft.AspNetCore.Mvc;

namespace Net9_WebAPI_Application.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<Product>> GetProducts()
    {
        var products = new List<Product>
        {
            new Product { Id = 1, Name = "Laptop", Price = 999.99m, Category = "Electronics" },
            new Product { Id = 2, Name = "Smartphone", Price = 699.99m, Category = "Electronics" },
            new Product { Id = 3, Name = "Coffee Mug", Price = 12.99m, Category = "Home & Kitchen" },
            new Product { Id = 4, Name = "Wireless Headphones", Price = 199.99m, Category = "Electronics" },
            new Product { Id = 5, Name = "Desk Chair", Price = 249.99m, Category = "Furniture" }
        };

        return Ok(products);
    }

    [HttpGet("{id}")]
    public ActionResult<Product> GetProduct(int id)
    {
        var products = new List<Product>
        {
            new Product { Id = 1, Name = "Laptop", Price = 999.99m, Category = "Electronics" },
            new Product { Id = 2, Name = "Smartphone", Price = 699.99m, Category = "Electronics" },
            new Product { Id = 3, Name = "Coffee Mug", Price = 12.99m, Category = "Home & Kitchen" },
            new Product { Id = 4, Name = "Wireless Headphones", Price = 199.99m, Category = "Electronics" },
            new Product { Id = 5, Name = "Desk Chair", Price = 249.99m, Category = "Furniture" }
        };

        var product = products.FirstOrDefault(p => p.Id == id);
        
        if (product == null)
        {
            return NotFound($"Product with ID {id} not found.");
        }

        return Ok(product);
    }

    [HttpPost]
    public ActionResult<Product> CreateProduct(Product product)
    {
        // In a real application, you would save to a database
        // For this mock, we'll just return the product with a generated ID
        product.Id = new Random().Next(1000, 9999);
        
        return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
    }
}

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Category { get; set; } = string.Empty;
}
