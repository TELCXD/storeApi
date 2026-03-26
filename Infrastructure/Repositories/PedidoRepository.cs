using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class PedidoRepository : IPedidoRepository
    {

        private readonly AppDbContext _context;

        public PedidoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Pedido?> getById(int id)
        {
            return await _context.pedidos
                .Include(p => p.Cliente)
                .Include(p => p.Detalles)
                    .ThenInclude(d => d.Producto)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<Pedido>> getAll()
        {
            return await _context.pedidos
                .Include(p => p.Cliente)
                .Include(p => p.Detalles)
                .ThenInclude(d => d.Producto)
                .ToListAsync();
        }

        public async Task Add(Pedido pedido)
        {
            await _context.pedidos.AddAsync(pedido);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> updateTotal(int id, decimal total)
        {
            var pedido = await _context.pedidos.FirstOrDefaultAsync(p => p.Id == id);

            if (pedido is null)
                return false;

            pedido.Total = total;
            pedido.Estado = "Confirmado";

            await _context.SaveChangesAsync();
            return true;
        }
    }
}
