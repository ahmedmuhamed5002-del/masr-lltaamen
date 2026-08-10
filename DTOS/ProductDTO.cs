namespace MyInternProject.DTOS
{
    public class ProductDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }  // Allow Null 

        public decimal Price { get; set; }
        public int QuantityInStock { get; set; }
        public bool IsActive { get; set; }
    }
}
//  الشكل الل عايزين نبعتو للكلاينت
