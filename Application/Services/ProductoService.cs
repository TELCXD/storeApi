using Application.Interfaces;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class ProductoService
    {
        private readonly IProductoRepository _ProductoRepository;

        public ProductoService(IProductoRepository productoRepository)
        {
            _ProductoRepository = productoRepository;
        }

        public async Task<IEnumerable<Producto>> getAll()
        {
            return await _ProductoRepository.getAll();
        }

        public async Task<Producto?> getById(int Id)
        {
            return await _ProductoRepository.getById(Id);
        }

        public async Task Add(Producto producto)
        {
            await _ProductoRepository.Add(producto);
        }

        public async Task Update(Producto producto)
        {
            await _ProductoRepository.Update(producto);
        }

        public async Task Delete(int Id)
        {
            await _ProductoRepository.Delete(Id);
        }
    }
}
