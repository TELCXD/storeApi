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
    public class ProductoRepository : IProductoRepository
    {
        private readonly AppDbContext _context;

        public ProductoRepository(AppDbContext appDbContext)
        {
            _context = appDbContext;
        }

        public async Task Add(Producto producto)
        {
            _context.productos.Add(producto);
            await _context.SaveChangesAsync();
        }

        public async Task Delete(int id)
        {
            var producto = await _context.productos.FindAsync(id);

            if (producto != null)
            {
                _context.productos.Remove(producto);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Producto>> getAll()
        {
            return await _context.productos.ToListAsync();
        }

        public async Task<Producto?> getById(int id)
        {
            return await _context.productos.FindAsync(id);
        }

        public async Task Update(Producto producto)
        {
            _context.productos.Update(producto);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> UpdateStock(int id, decimal newStock)
        {
            var producto = await _context.productos.FirstOrDefaultAsync(p => p.Id == id);

            if (producto is null)
                return false;

            producto.Stock = newStock;

            await _context.SaveChangesAsync();
            return true;
        }
    }
}
