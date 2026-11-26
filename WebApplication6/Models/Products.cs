using Microsoft.AspNetCore.Mvc;

namespace WebApplication6.Models
{

    public class Products
    {
        public Products(int id, string name, decimal price, string? category)
        {
            Id = id;
            Name = name;
            Price = price;
            Category = category;
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string? Category { get; set; }

    }

}
    