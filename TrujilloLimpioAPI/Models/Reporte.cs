namespace TrujilloLimpioAPI.Models
{
    using System.ComponentModel.DataAnnotations;

    public class Reporte
    {
        [Key]
        public int ReporteId { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public double Latitud { get; set; }
        public double Longitud { get; set; }
        public string FotoUrl { get; set; } = string.Empty;
        public DateTime FechaCreacion { get; set; } = DateTime.Now;
        public int CiudadanoId { get; set; }
        public Usuario Ciudadano { get; set; } = null!;
        public int TipoId { get; set; }
        public TipoIncidencia Tipo { get; set; } = null!;
        public int EstadoId { get; set; }
        public EstadoReporte Estado { get; set; } = null!;
        public int SectorId { get; set; }
        public Sector Sector { get; set; } = null!;
        public string? ObservacionAdmin { get; set; }
        public string Direccion { get; set; } = string.Empty;
        public string? FotoResolucionUrl { get; set; }
    }
}
