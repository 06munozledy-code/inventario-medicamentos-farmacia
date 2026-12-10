namespace InventarioFarmacia.Application.Dtos.Lote
{
    public class LoteDto : DtoBase
    {
        public string NumeroLote { get; set; } = string.Empty;
        public DateTime FechaVencimiento { get; set; }
        public int Cantidad { get; set; }
        public int MedicamentoId { get; set; }
    }
}
