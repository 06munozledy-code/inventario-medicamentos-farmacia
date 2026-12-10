namespace InventarioFarmacia.Application.Dtos.Movimiento
{
    public class MovimientoDto : DtoBase
    {
        public string TipoMovimiento { get; set; } = string.Empty;
        public int Cantidad { get; set; }
        public DateTime Fecha { get; set; }
        public string? Observacion { get; set; }
        public int LoteId { get; set; }
    }
}