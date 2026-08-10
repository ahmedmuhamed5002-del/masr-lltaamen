using MyInternProject.DTOS;
using MyInternProject.Models;

namespace MyInternProject.Services;

    public interface IProductService
    {

    //Task<IEnumerable<Product>> GetAllAsync();
    Task<IEnumerable<ProductDTO>> GetAllAsync();



    //Task<Product?> GetByIdasync(int  id);
    Task<ProductDTO?> GetByIdasync(int id);


    //Task<bool> Addasync(Product product);


    Task<bool> Addasync(CreateProductDTO dto);


    Task<bool>Updateasync(int id,Product product);

    Task<bool> Deleteasync(int id);
    }
  

// Yehya and Ahmed 

// انا بقول للسيرفس لازم توفري عمليه تجيب كل البرودكتس   لكن السيرفس مش مهتمه ازاي الداتا اتجابت 

