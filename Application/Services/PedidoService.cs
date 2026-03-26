using Application.Common.Models;
using Application.Interfaces;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class PedidoService
    {
        private readonly IPedidoRepository _PedidoRepository;
        private readonly IProductoRepository _ProductoRepository;

        public PedidoService(IPedidoRepository pedidoRepository, IProductoRepository productoRepository)
        {
            _PedidoRepository = pedidoRepository;
            _ProductoRepository = productoRepository;
        }

        public async Task<Pedido?> getById(int id)
        {
            return await _PedidoRepository.getById(id);
        }

        public async Task<IEnumerable<Pedido>> getAll()
        {
            return await _PedidoRepository.getAll();
        }

        public async Task Add(Pedido pedido)
        {
            pedido.Fecha = DateTime.Now;
            pedido.Estado = "Pendiente";
            //pedido.Total = pedido.Detalles.Sum(d => d.Cantidad * d.PrecioUnitario);
            await _PedidoRepository.Add(pedido);
        }

        public async Task<Result> Confirmar(int id)
        {
            var pedido = await _PedidoRepository.getById(id);

            foreach (var dtp in pedido!.Detalles)
            {
                if(dtp.Producto.Stock < dtp.Cantidad)
                {
                    return Result.Fail($"El producto '{dtp.Producto.Nombre}' tiene stock insuficiente.");
                }
            }

            var Total = pedido.Detalles.Sum(d => d.Cantidad * d.PrecioUnitario);
            await _PedidoRepository.updateTotal(id, Total);

            foreach (var dtp in pedido!.Detalles)
            {
                var newStock = dtp.Producto.Stock - dtp.Cantidad;
                await _ProductoRepository.UpdateStock(dtp.Producto.Id, newStock);
            }

            return Result.Ok();
        }
    }
}
