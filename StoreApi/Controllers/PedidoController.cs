using Application.Services;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using StoreApi.Contracts.Cliente;
using StoreApi.Contracts.Pedido;
using StoreApi.Contracts.Producto;

namespace StoreApi.Controllers
{
    [ApiController]
    [Route("api/pedidos")]
    public class PedidoController : Controller
    {
        private readonly PedidoService _pedidoService;

        public PedidoController(PedidoService pedidoService)
        {
            _pedidoService = pedidoService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var pedidos = await _pedidoService.getAll();
            var lstPedidos = new List<PedidoResponse>();
            foreach (var pedido in pedidos)
            {
                lstPedidos.Add(new PedidoResponse
                {
                    Id = pedido.Id,
                    ClienteId = pedido.ClienteId,
                    Cliente = new ClienteResponse
                    {
                        Id = pedido.Cliente.Id,
                        Nombre = pedido.Cliente.Nombre,
                        Email = pedido.Cliente.Email,
                        Telefono = pedido.Cliente.Telefono,
                        fechaRegistro = pedido.Cliente.fechaRegistro
                    },
                    Fecha = pedido.Fecha,
                    Total = pedido.Total,
                    Estado = pedido.Estado,
                    Detalles = pedido.Detalles
                    .Select(d => new DetallePedidoResponse
                    {
                        Id = d.Id,
                        PedidoId = d.Pedido.Id,
                        ProductoId = d.Producto.Id,
                        Producto = new ProductoResponse
                        {
                            Id = d.Producto.Id,
                            Nombre = d.Producto.Nombre,
                            Precio = d.Producto.Precio,
                            Stock = d.Producto.Stock,
                            Sku = d.Producto.Sku
                        },
                        Cantidad = d.Cantidad,
                        PrecioUnitario = d.PrecioUnitario
                    }).ToArray()
                });
            }

            return Ok(lstPedidos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var pedido = await _pedidoService.getById(id);

            if (pedido == null)
                return NotFound();

            var pedidoResp = new PedidoResponse
            {
                Id = pedido.Id,
                ClienteId = pedido.ClienteId,
                Cliente = new ClienteResponse
                {
                    Id = pedido.Cliente.Id,
                    Nombre = pedido.Cliente.Nombre,
                    Email = pedido.Cliente.Email,
                    Telefono = pedido.Cliente.Telefono,
                    fechaRegistro = pedido.Cliente.fechaRegistro
                },
                Fecha = pedido.Fecha,
                Total = pedido.Total,
                Estado = pedido.Estado,
                Detalles = pedido.Detalles
                    .Select(d => new DetallePedidoResponse
                    {
                        Id = d.Id,
                        PedidoId = d.Pedido.Id,
                        ProductoId = d.Producto.Id,
                        Producto = new ProductoResponse
                        {
                            Id = d.Producto.Id,
                            Nombre = d.Producto.Nombre,
                            Precio = d.Producto.Precio,
                            Stock = d.Producto.Stock,
                            Sku = d.Producto.Sku
                        },
                        Cantidad = d.Cantidad,
                        PrecioUnitario = d.PrecioUnitario
                    }).ToArray()
            };

            return Ok(pedidoResp);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] CreatePedidoRequest pedidoRequest)
        {
            var pedido = new Pedido
            {
                ClienteId = pedidoRequest.ClienteId,
                Detalles = pedidoRequest.Detalles
                .Select(d => new DetallePedido
                {
                    ProductoId = d.ProductoId,
                    Cantidad = d.Cantidad,
                    PrecioUnitario = d.PrecioUnitario
                }).ToArray()
            };

            await _pedidoService.Add(pedido);
            return CreatedAtAction(nameof(Get), new { id = pedidoRequest.Id }, pedidoRequest);
        }

        [HttpPost("{id}/confirmar")]
        public async Task<IActionResult> Confirmar(int id)
        {
            var pedido = await _pedidoService.getById(id);
            if (pedido == null)
            {
                return NotFound();
            }

            await _pedidoService.Confirmar(id);
            return Ok(new { Mensaje = $"Pedido {id} confirmado" });
        }
    }
}
