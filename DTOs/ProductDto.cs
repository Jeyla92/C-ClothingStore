namespace ClothingStore.API.DTOs
{
    public class ProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public decimal Price { get; set; }
        public string Image { get; set; } = null!;
        public string Slug { get; set; } = null!;

        // För att kunna visa vilken kategori produkten tillhör
        public int CategoryId { get; set; }
    }
}
