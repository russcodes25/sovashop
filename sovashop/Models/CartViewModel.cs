using System.Collections.Generic;
using System.Linq;

namespace sovashop.Models
{
    public class CartViewModel
    {
        public List<CartItem> CartItems { get; set; } = new List<CartItem>();

        public decimal Subtotal
        {
            get { return CartItems.Sum(item => item.TotalPrice); }
        }

        public decimal ShippingFee
        {
            get
            {
                // Free shipping for orders over $50, otherwise $5.99
                return Subtotal > 50 ? 0 : 5.99m;
            }
        }

        public decimal Tax
        {
            get
            {
                // Example: 8% tax rate
                return Subtotal * 0.08m;
            }
        }

        public decimal Total
        {
            get { return Subtotal + ShippingFee + Tax; }
        }

        public int TotalItems
        {
            get { return CartItems.Sum(item => item.Quantity); }
        }

        public bool IsEmpty
        {
            get { return !CartItems.Any(); }
        }

        // Additional useful properties
        public bool EligibleForFreeShipping
        {
            get { return Subtotal >= 50; }
        }

        public decimal AmountNeededForFreeShipping
        {
            get { return Subtotal >= 50 ? 0 : 50 - Subtotal; }
        }

        // Method to clear the cart
        public void Clear()
        {
            CartItems.Clear();
        }

        // Method to add item to cart
        public void AddItem(CartItem item)
        {
            var existingItem = CartItems.FirstOrDefault(ci => ci.ProductId == item.ProductId);
            if (existingItem != null)
            {
                existingItem.Quantity += item.Quantity;
            }
            else
            {
                CartItems.Add(item);
            }
        }

        // Method to remove item from cart
        public void RemoveItem(int productId)
        {
            var item = CartItems.FirstOrDefault(ci => ci.ProductId == productId);
            if (item != null)
            {
                CartItems.Remove(item);
            }
        }

        // Method to update item quantity
        public void UpdateQuantity(int productId, int quantity)
        {
            var item = CartItems.FirstOrDefault(ci => ci.ProductId == productId);
            if (item != null)
            {
                if (quantity <= 0)
                {
                    CartItems.Remove(item);
                }
                else
                {
                    item.Quantity = quantity;
                }
            }
        }
    }
}