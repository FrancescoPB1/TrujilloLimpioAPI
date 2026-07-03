namespace TrujilloLimpioAPI.Models
{
    using System.ComponentModel.DataAnnotations;

    public class HistorialEstado
    {
        [Key]
        public int HistorialId { get; set; }
        public string Observacion { get; set; } = string.Empty;
        public DateTime FechaCambio { get; set; } = DateTime.Now;
        public int ReporteId { get; set; }
        public Reporte Reporte { get; set; } = null!;
        public int EstadoId { get; set; }
        public EstadoReporte Estado { get; set; } = null!;
        public int CambiadoPorId { get; set; }
        public Usuario CambiadoPor { get; set; } = null!;
    }
}
