using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IProductoRepository
    {
        Task<IEnumerable<Producto>> getAll();
        Task<Producto?> getById(int id);
        Task Add(Producto producto);
        Task Update(Producto producto);
        Task Delete(int id);
        Task<bool> UpdateStock(int id, decimal newStock);
    }
}
