using Filters_Web_API.Models.Entities;

namespace Filters_Web_API.Services
{
    public static class ProductDataService
    {
        public static IList<Product> Products = [
              new Product { Id = 1, Name = "Defter", Price = 10.99m, Stock = 12330 },
              new Product { Id = 2, Name = "Kitap", Price = 33.99m, Stock = 30 },
              new Product { Id = 3, Name = "Defter", Price = 456.99m, Stock = 10 },
            ];
    }
}
