using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Asvanta.Models;

namespace Asvanta.Controllers
{
    public class HomeController : Controller
    {
        // Mock data to simulate DB until database is attached
        private static readonly List<Product> SampleProducts = new List<Product>
        {
            new Product { Id = 1, Name = "Ergonomic Desk Chair", Category = "Furniture", Price = 189.99m, ImageUrl = "https://via.placeholder.com/300x200?text=Ergonomic+Chair", Rating = 4.8 },
            new Product { Id = 2, Name = "Wireless Noise-Canceling Headphones", Category = "Electronics", Price = 129.50m, ImageUrl = "https://via.placeholder.com/300x200?text=Headphones", Rating = 4.9 },
            new Product { Id = 3, Name = "Stainless Steel Water Bottle", Category = "Lifestyle", Price = 24.99m, ImageUrl = "https://via.placeholder.com/300x200?text=Water+Bottle", Rating = 4.7 },
            new Product { Id = 4, Name = "Smart LED Desk Lamp", Category = "Electronics", Price = 45.00m, ImageUrl = "https://via.placeholder.com/300x200?text=Smart+Lamp", Rating = 4.6 }
        };

        public IActionResult Index()
        {
            ViewData["Title"] = "Home - Quality Meets Convenience";
            return View(SampleProducts);
        }

        public IActionResult Catalog()
        {
            ViewData["Title"] = "Shop All Products";
            return View(SampleProducts);
        }

        public IActionResult ProductDetail(int id)
        {
            var product = SampleProducts.Find(p => p.Id == id) ?? SampleProducts[0];
            return View(product);
        }

        public IActionResult About()
        {
            return View();
        }
    }
}
