namespace StoreApi.Contracts.Producto
{
    public class ProductoResponse
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public decimal Precio { get; set; }
        public decimal Stock { get; set; }
        public string Sku { get; set; }
    }
}
