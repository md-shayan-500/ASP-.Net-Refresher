using System.Text.Json;
using System.Xml.Serialization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using MySecondWebApi.Models;
using MySecondWebApi.Services.Interfaces;             //java equivalen of import statement.

namespace MySecondWebApi.Controllers;       //java equivalent of package statement

[Route("api/products")]
[ApiController]
public class ProductController : ControllerBase
{
    private static List<Product> products = new List<Product>();


    //Get: Retrieve all products in json format
    [HttpGet]
    [Produces("application/json")]
    public ActionResult<List<Product>> GetAll(IServiceCreationLog myService)
    {
        myService.LogCreation("Get All Products");
        return products;    //default is JSON object in response
    }



    //Get: Retrieve all products in XML using ContentHttpResult response type
    [HttpGet("xml")]
    [Produces("application/json")]
    public ContentHttpResult GetAllProducts(IServiceCreationLog myService)
    {
        myService.LogCreation("Get All Products");
        //return products;    //default is JSON object in response
        //use XML serialization option to return an XML response
        var xmlSerializer = new XmlSerializer(typeof(List<Product>));
        var stringWriter = new StringWriter();
        xmlSerializer.Serialize(stringWriter, products);
        var xmlOutput = stringWriter.ToString();

        return TypedResults.Text(xmlOutput, "application/xml");
    }

    //GET by ID: retrieve single product and using custom json option like snakecase
    [HttpGet("{id}")]
    [Produces("application/json")]
    public ActionResult<Product> GetById(int id, IServiceCreationLog myService)
    {
        myService.LogCreation("Get Product By Id");

        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseUpper
        };
        var product = JsonSerializer.Serialize(products.FirstOrDefault(p => p.Id == id),options);
        return product != null ? Ok(product) : NotFound();
    }

    //Post Add new product
    [HttpPost]
    public ActionResult<Product> Create(Product newProduct)
    {
        newProduct.Id = products.Count + 1;
        products.Add(newProduct);
        return CreatedAtAction(nameof(GetById), new { id = newProduct.Id }, newProduct);
    }

    //PUT: Update an existing product
    [HttpPut("{id}")]
    public ActionResult Update(int id, Product updateProduct)
    {
        var product = products.FirstOrDefault(p => p.Id == id);
        if (product == null) return NotFound();

        product.Name = updateProduct.Name;
        product.Description = updateProduct.Description;
        product.Price = updateProduct.Price;
        return Ok(product);
    }

    //Delete: Remove a product
    [HttpDelete("{id}")]
    public ActionResult Delete(int id)
    {
        var product = products.FirstOrDefault(p => p.Id == id);
        if (product == null) return NotFound();

        products.Remove(product);
        return NoContent();

    }
}