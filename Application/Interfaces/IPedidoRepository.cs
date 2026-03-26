using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IPedidoRepository
    {
        Task<Pedido?> getById(int id);
        Task<IEnumerable<Pedido>> getAll();
        Task Add(Pedido pedido);
        Task<bool> updateTotal(int id, decimal total); 
    }
}
