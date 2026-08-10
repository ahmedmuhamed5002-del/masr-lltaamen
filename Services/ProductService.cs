using MyInternProject.DTOS;
using MyInternProject.Mappings;
using MyInternProject.Models;
using MyInternProject.Repositories;
using MyInternProject.Mappings;
namespace MyInternProject.Services;
//   الخدمه تعتمد ع العقد مش علي التنفيذ 
public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;

    public ProductService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    //public async Task<IEnumerable<Product>> GetAllAsync()
    //{
    //    return await _productRepository.GetAllAsync();
    //}

    public async Task<IEnumerable<ProductDTO>> GetAllAsync()
    {
        // ريبو جاب البيانات من دب 
       var Products = await _productRepository.GetAllAsync();
        //خد كل البرودكت وحوله 
        return Products.Select(p => p.ToDTO());
    }

    //public async Task<Product?> GetByIdasync(int id)
    //{
    //    return await _productRepository.GetByIdasync(id);
    //}

    public async Task<ProductDTO?> GetByIdasync(int id)
    {

        var Product = await _productRepository.GetByIdasync(id);
        //خد كل البرودكت وحوله 
        return Product.ToDTO();     
    }



    //public async Task<bool> Addasync(Product product)
    //{
    //    return await _productRepository.Addasync(product);
    //}

    public async Task<bool> Addasync(CreateProductDTO dto)
    {
       var product = dto.ToProduct();
        return await _productRepository.Addasync(product);
    }

    public async Task<bool>Updateasync(int id,Product product)
    {
       
        return await _productRepository.Updateasync(id,product);
    }
    public async Task<bool> Deleteasync(int id)
    {
        return await _productRepository.Deleteasync(id);
    }

}



// service is between controller and Repository !
// buusiness logic is in service 