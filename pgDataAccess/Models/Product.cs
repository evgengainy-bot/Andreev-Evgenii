namespace pgDataAccess.Models
{
    public class Product
    {
        public string Article { get; set; } = "";
        public string Name { get; set; } = "";
        public string Unit { get; set; } = "";
        public decimal Price { get; set; }
        public decimal DiscountPercent { get; set; }
        public int StockQuantity { get; set; }
        public string Description { get; set; } = "";
        public string? PhotoPath { get; set; }
        public string FullPhotoPath { get; set; } = "";

        public decimal FinalPrice => Price - (Price * DiscountPercent / 100);
        public bool IsOutOfStock => StockQuantity == 0;
        public bool HasHighDiscount => DiscountPercent > 15;
    }
}