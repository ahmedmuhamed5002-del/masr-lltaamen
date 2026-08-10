using MyInternProject.Models;
namespace MyInternProject.Repositories;

public interface IProductRepository
{
    Task<IEnumerable<Product>> GetAllAsync();

    // product is model 
    // IEnumerable<Product>  collection from products 
    // حاجه اقدر الف عليها واقرا عناصرها واحده واحده 
    // من الاخر هرجعلك مجموعه برودكتس تتعامل معاه ك كولكشن 

    // task 
    //  عقبال ما تخلص مش هعطل الثريد عليك هروح اكمل شغل لحد ما تخلص 


    Task< Product?> GetByIdasync(int id); 

    Task<bool>Addasync(Product product);

    Task<bool>Updateasync(int id ,Product product);

    Task<bool>Deleteasync(int id);
}
 