namespace LiquorShop.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string ImageUrl { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public decimal? SalePrice { get; set; }
        public string Badge { get; set; }
    }
}
