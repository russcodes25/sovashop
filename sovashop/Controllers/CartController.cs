using System.Web.Mvc;
using System.Collections.Generic;
using sovashop.Models;
using sovashop.Services;

namespace sovashop.Controllers
{
    public class CartController : Controller
    {
        private readonly UserService _userService = new UserService();

        // GET: Cart
        public ActionResult Index()
        {
            var cartItems = GetCartItems();
            return View(cartItems);
        }

        [HttpPost]
        public ActionResult AddToCart(int productId, string title, string shortDesc, decimal price, string imageUrl, int quantity = 1)
        {
            var cartItem = new CartItem
            {
                ProductId = productId,
                Title = title,
                ShortDesc = shortDesc,
                Price = price,
                ImageUrl = imageUrl,
                Quantity = quantity
            };

            // Add to cart logic here
            SaveCart();
            return RedirectToAction("Index");
        }

        [HttpPost]
        public ActionResult UpdateQuantity(int productId, int quantity)
        {
            // Update quantity logic here
            SaveCart();
            return RedirectToAction("Index");
        }

        [HttpPost]
        public ActionResult RemoveFromCart(int productId)
        {
            // Remove item logic here
            SaveCart();
            return RedirectToAction("Index");
        }

        [HttpPost]
        public ActionResult Checkout()
        {
            var transactionId = ProcessTransaction();
            SaveCart();
            return View("OrderConfirmation");
        }

        // Private helper methods
        private List<CartItem> GetCartItems()
        {
            // Implementation to get cart items from session/database
            return new List<CartItem>();
        }

        private void SaveCart()
        {
            // Implementation to save cart to session/database
        }

        private string ProcessTransaction()
        {
            return "TXN_" + Guid.NewGuid().ToString().Substring(0, 8);
        }
    }
}