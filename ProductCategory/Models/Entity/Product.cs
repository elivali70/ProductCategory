namespace ProductCategory.Models.Entity
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Price { get; set; }
        public DateOnly ProduceDate { get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; }
    }
}
