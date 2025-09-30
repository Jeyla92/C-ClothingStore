namespace ClothingStore.API.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public decimal Price { get; set; }
        public string Image { get; set; } = null!;
        public string Slug { get; set; } = null!;

        // Foreign key till Category
        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;
    }
}
