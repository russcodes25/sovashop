using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using sovashop.Models;

namespace sovashop.Controllers
{
    public class HomeController : Controller
    {
        private List<Product> GetMockProducts()
        {
            return new List<Product> {
                new Product {
                    Id=1,
                    Title="iPhone 17 pro",
                    ShortDesc="A18 chip. Superfast.",
                    Price=57990,
                    ImageUrl="/Content/images/hero_image.jpeg",
                    IsNew=true,
                    BadgeText="Limited edition",
                    HasDiscount = false
                },
                new Product {
                    Id=2,
                    Title="Air-Pad Pro Max",
                    ShortDesc="AI powered",
                    Price=27990,
                    ImageUrl="/Content/images/product_1.jpeg",
                    IsNew=true,
                    BadgeText = "Limited edition",
                    HasDiscount = true,
                    OldPrice = 32990
                },
                new Product {
                    Id=3,
                    Title="Galaxy Ultra X",
                    ShortDesc="120Hz AMOLED",
                    Price=41990,
                    ImageUrl="/Content/images/product_2.jpeg",
                    IsNew=true,
                    HasDiscount = false
                },
                new Product {
                    Id=4,
                    Title="Sneaker Aero 2",
                    ShortDesc="Lightweight comfort",
                    Price=5990,
                    ImageUrl="/Content/images/product_3.jpeg",
                    IsNew=true,
                    HasDiscount = false
                },
                new Product {
                    Id=5,
                    Title="Smartwatch Z",
                    ShortDesc="Health tracking",
                    Price=8990,
                    ImageUrl="/Content/images/product_4.jpeg",
                    IsNew=true,
                    HasDiscount = false
                }
            };
        }

        public ActionResult Index()
        {
            var model = GetMockProducts();
            return View(model);
        }

        public ActionResult Product(int id)
        {
            var product = GetMockProducts().Find(p => p.Id == id);
            if (product == null) return HttpNotFound();
            return View(product);
        }

        // ADD THIS SEARCH ACTION - FIXES YOUR 404
        public ActionResult Search(string q)
        {
            var allProducts = GetMockProducts();
            var searchResults = new List<Product>();

            if (!string.IsNullOrEmpty(q))
            {
                searchResults = allProducts
                    .Where(p => p.Title.ToLower().Contains(q.ToLower()) ||
                               p.ShortDesc.ToLower().Contains(q.ToLower()))
                    .ToList();
            }

            ViewBag.SearchQuery = q;
            return View(searchResults);
        }
    }
}