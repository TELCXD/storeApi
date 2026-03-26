namespace StoreApi.Contracts.RepPrdTopVenta
{
    public class PrdTopVentaResponse
    {
        public int Id { get; set; }
        public string Sku { get; set; }
        public string Nombre { get; set; }
        public decimal Cantidad { get; set; }
        public decimal Total { get; set; }
    }
}
