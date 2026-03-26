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
    public class ClienteRepository : IClienteRepository
    {
        private readonly AppDbContext _context;

        public ClienteRepository(AppDbContext appDbContext)
        {
            _context = appDbContext;
        }

        public async Task Add(Cliente cliente)
        {
            _context.clientes.Add(cliente);
            await _context.SaveChangesAsync();
        }

        public async Task Delete(int id)
        {
           var cliente = await _context.clientes.FindAsync(id);

           if(cliente != null)
           {
                _context.clientes.Remove(cliente);
                await _context.SaveChangesAsync();
           }
        }

        public async Task<IEnumerable<Cliente>> getAll()
        {
            return await _context.clientes.ToListAsync();
        }

        public async Task<Cliente?> getById(int id)
        {
            return await _context.clientes.FindAsync(id);
        }

        public async Task Update(Cliente cliente)
        {
            _context.clientes.Update(cliente);
            await _context.SaveChangesAsync();
        }
    }
}
