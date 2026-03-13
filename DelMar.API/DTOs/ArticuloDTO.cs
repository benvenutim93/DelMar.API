namespace DelMar.API.DTOs
{
    public class ArticuloDTO
    {
        public int IdCategoria { get; set; }
        public int IdProveedor { get; set; }
        public string Nombre { get; set; } = null!;
        public string NombreLista { get; set; } = null!;
        public int Contenido { get; set; }
        public string Unidad { get; set; } = null!;
        public decimal PrecioCosto { get; set; }
        public decimal Porcentaje { get; set; }
        public decimal? PrecioVenta { get; set; }
        public int? CodigoExterno { get; set; }
    }
}
