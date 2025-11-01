using System.Collections.Generic;

namespace MyFancyCV.Services
{
    public class ProductService
    {
        private List<Product> Products = new List<Product>
        {
            new Product { Id = 1, Name = "Product 1", Price = 10.0m },
            new Product { Id = 2, Name = "Product 2", Price = 20.0m },
            new Product { Id = 3, Name = "Product 3", Price = 30.0m }
        };

        public List<Product> GetProducts()
        {
            return Products;
        }
    }
}
