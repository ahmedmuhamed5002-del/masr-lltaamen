using MyInternProject.DTOS;
using MyInternProject.Models;

namespace MyInternProject.Mappings;

    public  static class ProductMapping
    {
        
            public static ProductDTO ToDTO(this Product product)
            {
                return new ProductDTO
                {
                    Id = product.Id,
                    Name = product.Name,
                    Description = product.Description,
                    Price = product.Price,
                    QuantityInStock = product.QuantityInStock,
                    IsActive = product.IsActive
                };
            }

            public static Product ToProduct(this CreateProductDTO dto)
            {
                return new Product
                {
                    Name = dto.Name,
                    Description = dto.Description,
                    Price = dto.Price,
                    QuantityInStock = dto.QuantityInStock,
                    IsActive = dto.IsActive,
                    CreatedAt = DateTime.UtcNow
                    
                };
            }



}

