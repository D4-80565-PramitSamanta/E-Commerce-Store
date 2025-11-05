using API.RequestHelpers;
using Core.Entities;
using Core.Interfaces;
using Core.Specifications;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    public class ProductsController : BaseAPIController
    {
        private readonly IGenericRepository<Product> _genericRepo;

        public ProductsController(IGenericRepository<Product> genericRepo)
        {
            _genericRepo = genericRepo;
        }

        [HttpGet("all")]
        public async Task<ActionResult<Pagination<Product>>> GetProducts([FromQuery] ProductSpecParams specParams)
        {
            ProductSpecification spec = new ProductSpecification(specParams);

            Pagination<Product> pagination = await CreatePageResult<Product>(_genericRepo, spec, specParams.PageIndex, specParams.PageSize);        
            return Ok(pagination);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Product>> GetProduct(int id)
        {
            var product = await _genericRepo.GetByIdAsync(id);

            if (product == null)
                return NotFound();

            return Ok(product);
        }

        [HttpPost]
        public async Task<ActionResult<Product>> CreateProduct(Product product)
        {
            _genericRepo.Add(product);
            await _genericRepo.SaveAllAsync();

            return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult> UpdateProduct(int id, Product product)
        {
            if (id != product.Id || !_genericRepo.Exists(id))
                return BadRequest();

            _genericRepo.Update(product);
            await _genericRepo.SaveAllAsync();

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> DeleteProduct(int id)
        {
            var product = await _genericRepo.GetByIdAsync(id);
            
            if (product == null)
            {
                return NotFound();
            }
            _genericRepo.Remove(product);

            if ( await _genericRepo.SaveAllAsync() == true)
            {
                return NoContent();
            }
            return BadRequest("Problem deleting product");
        }

        [HttpGet("brands")]
        public async Task<ActionResult<IEnumerable<string>>> GetBrands()
        {
            BrandListSpecification spec = new BrandListSpecification();
            var brands = await _genericRepo.ListAsync<string>(spec);
            return Ok(brands);
        }

        [HttpGet("types")]
        public async Task<ActionResult<IEnumerable<string>>> GetTypes()
        {
            TypeListSpecification spec = new TypeListSpecification();
            var types = await _genericRepo.ListAsync<string>(spec);
            return Ok(types);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetProductsByFilter([FromQuery] ProductSpecParams specParams)
        {
            ProductSpecification spec = new ProductSpecification(specParams);
            var product = await _genericRepo.GetEntityWithSpec(spec);

            if (product == null)
                return NotFound("No products found matching the specified filters.");

            return Ok(product);
        }
    }
}
    