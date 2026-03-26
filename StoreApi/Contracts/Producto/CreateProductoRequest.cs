using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace StoreApi.Contracts.Producto
{
    public class CreateProductoRequest
    {
        [JsonIgnore]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [MaxLength(50, ErrorMessage = "El nombre no puede superar los 50 caracteres.")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El precio es obligatorio.")]
        [Range(0.01, 99999999.99, ErrorMessage = "El precio debe ser mayor a cero.")]
        [RegularExpression(@"^\d+(\.\d{1,2})?$", ErrorMessage = "El precio debe tener máximo 2 decimales.")]
        public decimal Precio { get; set; }

        [Required(ErrorMessage = "El stock es obligatorio.")]
        [Range(0, double.MaxValue, ErrorMessage = "El stock debe ser un número positivo.")]
        [RegularExpression(@"^\d+(\.\d{1,2})?$", ErrorMessage = "El stock debe tener máximo 2 decimales.")]
        public decimal Stock { get; set; }

        [Required(ErrorMessage = "El sku es obligatorio.")]
        [MaxLength(50, ErrorMessage = "El sku no puede superar los 20 caracteres.")]
        public string Sku { get; set; }
    }
}
