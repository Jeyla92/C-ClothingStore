namespace ClothingStore.API.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Slug { get; set; } = null!;
        public string Image { get; set; } = null!;

        // Navigation Property
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
