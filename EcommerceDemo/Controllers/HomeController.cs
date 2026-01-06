using Microsoft.AspNetCore.Mvc;
using EcommerceDemo.Models;
using EcommerceDemo.Data;
using System.Linq;

namespace EcommerceDemo.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        // Add a test product
        public IActionResult AddProduct()
        {
            Product p = new Product
            {
                Name = "Laptop",
                Price = 50000,
                ImageUrl = "/images/laptop.png"
            };

            _context.Products.Add(p);
            _context.SaveChanges();

            return Content("Product Saved");
        }

        // Display all products
        public IActionResult Index()
        {
            var products = _context.Products.ToList(); // fetch all products
            return View(products); // pass to view
        }
    }
}
