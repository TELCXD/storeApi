using StoreApi.Contracts.Producto;

namespace StoreApi.Contracts.Pedido
{
    public class DetallePedidoResponse
    {
        public int Id { get; set; }
        public int PedidoId { get; set; }
        public int ProductoId { get; set; }
        public ProductoResponse Producto { get; set; }
        public decimal Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
    }
}
