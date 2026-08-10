namespace MyInternProject.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }  // Allow Null 

        public decimal Price { get; set; }
        public int QuantityInStock { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdateAt { get; set; }  // Allow Null 

    }
}
