namespace ClothingStore.API.DTOs
{
    public class CategoryDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Image { get; set; } = null!;
        public string Slug { get; set; } = null!;

        // Lista med produkter i kategorin
        public List<ProductDto> Products { get; set; } = new();
    }
}
