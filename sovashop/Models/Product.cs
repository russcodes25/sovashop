namespace sovashop.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string ShortDesc { get; set; }
        public decimal Price { get; set; }
        public decimal? OldPrice { get; set; }
        public string ImageUrl { get; set; }
        public bool IsNew { get; set; }
        public string BadgeText { get; set; }
        public bool HasDiscount { get; set; }
    }
}