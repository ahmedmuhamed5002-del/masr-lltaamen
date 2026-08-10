using System.ComponentModel.DataAnnotations;

namespace MyInternProject.DTOS
{
    public class CreateProductDTO
    {
        [Required]
        public string Name { get; set; }
        public string? Description { get; set; }  // Allow Null 
        [Range(0,double.MaxValue)]
        public decimal Price { get; set; }
        [Range(0, int.MaxValue)]
        public int QuantityInStock { get; set; }
        public bool IsActive { get; set; }
    }
}
