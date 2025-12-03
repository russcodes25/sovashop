using System;
using System.Collections.Generic;

namespace sovashop.Models
{
    public class OrderConfirmationViewModel
    {
        public string OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public string CustomerName { get; set; }
        public string Email { get; set; }
        public string ShippingAddress { get; set; }
        public CartViewModel Cart { get; set; }
        public string PaymentMethod { get; set; }
        public string TrackingNumber { get; set; }
        public decimal TotalAmount { get; set; }
    }
}