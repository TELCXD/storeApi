using System.Text.Json.Serialization;

namespace StoreApi.Contracts.Pedido
{
    public class CreatePedidoRequest
    {
        [JsonIgnore]
        public int Id { get; set; }
        public int ClienteId { get; set; }

        public ICollection<CreateDetallePedidoRequest> Detalles { get; set; } = new List<CreateDetallePedidoRequest>();
    }
}
