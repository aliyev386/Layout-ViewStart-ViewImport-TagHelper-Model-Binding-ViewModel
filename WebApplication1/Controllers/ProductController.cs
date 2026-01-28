using Microsoft.AspNetCore.Mvc;
using WebApplication1.Helpers;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class ProductController : Controller
    {
        public List<Product> Products { get; set; }

        public ProductController()
        {
            Products = ProductHelper.GetProducts();
        }

        public IActionResult Index()
        {
            return View();
        }


        public IActionResult GetAllProduct()
        {
            return View(Products);
        }
        public IActionResult GetProductById(Guid id)
        {
            var product = Products.FirstOrDefault(p => p.Id == id);
            if (product != null)
            {
                return View(product);
            }
            return NotFound("Product is not found!!!");
        }
        public IActionResult DeleteProductById(Guid id)
        {
            var product = Products.FirstOrDefault(x => x.Id == id);
            if (product != null)
            {
                Products.Remove(product);
                return RedirectToAction("GetAllProduct");
            }
            return NotFound("Product is not found!!!");
        }

    }
}
