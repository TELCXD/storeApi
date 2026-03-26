using Domain.Entities;
using StoreApi.Contracts.Cliente;

namespace StoreApi.Contracts.Pedido
{
    public class PedidoResponse
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public ClienteResponse Cliente { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Total { get; set; }
        public string Estado { get; set; }

        public ICollection<DetallePedidoResponse> Detalles { get; set; } = new List<DetallePedidoResponse>();
    }
}
