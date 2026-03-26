using Application.Services;
using Microsoft.AspNetCore.Mvc;
using StoreApi.Contracts.RepPrdTopVenta;

namespace StoreApi.Controllers
{
    [ApiController]
    [Route("api/reportes")]
    public class ReporteController : Controller
    {
        private readonly RepPrdTopVentaService _RepPrdTopVentaService;

        public ReporteController(RepPrdTopVentaService repPrdTopVentaService)
        {
            _RepPrdTopVentaService = repPrdTopVentaService;
        }

        [HttpGet("top-productos")]
        public async Task<IActionResult> GetTopProductos([FromQuery] DateTime from, [FromQuery] DateTime to)
        {
            var productos = await _RepPrdTopVentaService.getAll(from, to);
            var lstProducts = new List<PrdTopVentaResponse>();
            foreach (var producto in productos)
            {
                lstProducts.Add(new PrdTopVentaResponse
                {
                   Id = producto.Id,
                   Sku = producto.Sku,
                   Nombre = producto.Nombre,
                   Cantidad = producto.Cantidad,
                   Total = producto.Total
                });
            }

            return Ok(lstProducts);
        }
    }
}
