namespace TrujilloLimpioAPI.DTOs
{
    public class ReporteRequest
    {
        public string Descripcion { get; set; } = string.Empty;
        public double Latitud { get; set; }
        public double Longitud { get; set; }
        public string FotoUrl { get; set; } = string.Empty;
        public int TipoId { get; set; }
        public int SectorId { get; set; }
        public string Direccion { get; set; }
    }
}
