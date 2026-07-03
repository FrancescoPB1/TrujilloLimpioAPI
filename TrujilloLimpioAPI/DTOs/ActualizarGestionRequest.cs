namespace TrujilloLimpioAPI.DTOs
{
    public class ActualizarGestionRequest
    {
        public int EstadoId { get; set; }
        public string Observacion { get; set; }
        public string? FotoResolucion { get; set; } 
    }
}
