using Microsoft.AspNetCore.Mvc;
using MyInternProject.DTOS;
using MyInternProject.Models;
using MyInternProject.Services;

namespace MyInternProject.Controllers;
// خاص ب API 
[ApiController]
[Route("api/Products")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    //[HttpGet]
    //public async Task<ActionResult<IEnumerable<Product>>> GetAll()
    //{
    //    var products = await _productService.GetAllAsync();

    //    return Ok(products);
    //}


    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductDTO>>> GetAll()
    
    {
        var products = await _productService.GetAllAsync();

        return Ok(products);
    }

    //[HttpGet("{id}")]

    //public async Task<ActionResult<Product>> GetByID(int id)
    //{
    //    var Product = await _productService.GetByIdasync(id);

    //    return Ok(Product);

    //}

    [HttpGet("{id}")]

    public async Task<ActionResult<ProductDTO>> GetByID(int id)
    {
        var product = await _productService.GetByIdasync(id);
        if (product == null)
            return NotFound();

        return Ok(product);

    }

    //[HttpPost]
    //public async Task<ActionResult<bool>> AddProduct(Product product)
    //{
    //    if (product == null)
    //        return BadRequest();

    //    var result = await _productService.Addasync(product);

    //    if (result)
    //        return Ok(true);

    //    return BadRequest();
    //}

    [HttpPost]
    public async Task<ActionResult<bool>> AddProduct(CreateProductDTO dto)
    {
        if (dto == null)
            return BadRequest();

        var result = await _productService.Addasync(dto);

        if (result)
            return StatusCode(201,true);

        return BadRequest();



    }
    [HttpPut]
    public async Task<ActionResult<bool>> UpdateProduct(int id ,Product product)
    {


        var result = await _productService.Updateasync( id ,product);

        if (result)
            return NoContent();

        return NotFound();
    }


    [HttpDelete]
    public async Task<ActionResult<bool>> Deleteasync(int id)
    {
        var result = await _productService.Deleteasync(id);

        if (result)
        {
            return NoContent();
        }
        return NotFound();
    }


}


// action result 
// بتوصف نوع النتيجه اللي هترجع 