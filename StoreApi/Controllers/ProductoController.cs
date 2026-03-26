using Application.Services;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using StoreApi.Contracts.Producto;

namespace StoreApi.Controllers
{
    [ApiController]
    [Route("api/productos")]
    public class ProductoController : Controller
    {
        private readonly ProductoService _productoService;
        
        public ProductoController(ProductoService productoService)
        {
            _productoService = productoService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var productos = await _productoService.getAll();
            var lstProducts = new List<ProductoResponse>();
            foreach (var producto in productos)
            {
                lstProducts.Add(new ProductoResponse
                {
                    Id = producto.Id,
                    Nombre = producto.Nombre,
                    Precio = producto.Precio,
                    Stock = producto.Stock,
                    Sku = producto.Sku
                });
            }

            return Ok(lstProducts);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var producto = await _productoService.getById(id);

            if (producto == null)
                return NotFound();

            var productResp = new ProductoResponse
            {
                Id = producto.Id,
                Nombre = producto.Nombre,
                Precio = producto.Precio,
                Stock = producto.Stock,
                Sku = producto.Sku
            };

            return Ok(productResp);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] CreateProductoRequest productoRequest)
        {
            var product = new Producto
            {
                Nombre = productoRequest.Nombre,
                Precio = productoRequest.Precio,
                Stock = productoRequest.Stock,
                Sku = productoRequest.Sku
            };

            await _productoService.Add(product);
            return CreatedAtAction(nameof(Get), new { id = product.Id }, product);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] CreateProductoRequest productoRequest)
        {
            var producto = await _productoService.getById(id);
            if (producto == null)
            {
                return NotFound();
            }

            producto.Nombre = productoRequest.Nombre;
            producto.Precio = productoRequest.Precio;
            producto.Stock = productoRequest.Stock;
            producto.Sku = productoRequest.Sku;

            if (id != producto.Id) return BadRequest();

            await _productoService.Update(producto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _productoService.Delete(id);
            return NoContent();
        }
    }
}
