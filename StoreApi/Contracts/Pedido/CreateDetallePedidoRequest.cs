using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace StoreApi.Contracts.Pedido
{
    public class CreateDetallePedidoRequest
    {
        [JsonIgnore]
        public int Id { get; set; }

        public int ProductoId { get; set; }

        [Required(ErrorMessage = "La cantidad es obligatoria.")]
        [Range(0, double.MaxValue, ErrorMessage = "La cantidad debe ser un número positivo.")]
        [RegularExpression(@"^\d+(\.\d{1,2})?$", ErrorMessage = "La cantidad debe tener máximo 2 decimales.")]
        public decimal Cantidad { get; set; }

        [Required(ErrorMessage = "El precio unitario es obligatorio.")]
        [Range(0.01, 99999999.99, ErrorMessage = "El precio unitario debe ser mayor a cero.")]
        [RegularExpression(@"^\d+(\.\d{1,2})?$", ErrorMessage = "El precio unitario debe tener máximo 2 decimales.")]
        public decimal PrecioUnitario { get; set; }
    }
}
