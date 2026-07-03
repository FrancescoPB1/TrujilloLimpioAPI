namespace TrujilloLimpioAPI.DTOs
{
    public class ReporteResponseDTO
    {
        public int ReporteId { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public double Latitud { get; set; }
        public double Longitud { get; set; }
        public string FotoUrl { get; set; } = string.Empty;
        public DateTime FechaCreacion { get; set; }
        public int CiudadanoId { get; set; }
        public int TipoId { get; set; }
        public int EstadoId { get; set; }
        public int SectorId { get; set; }

        public string NombreCiudadano { get; set; } 
        public string ObservacionAdmin { get; set; }
        public string Direccion { get; set; } = string.Empty;
        public string? FotoResolucionUrl { get; set; }
    }
}
