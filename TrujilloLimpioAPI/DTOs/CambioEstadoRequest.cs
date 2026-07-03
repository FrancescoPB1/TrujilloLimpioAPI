namespace TrujilloLimpioAPI.DTOs
{
    public class CambioEstadoRequest
    {
        public int EstadoId { get; set; }
        public string Observacion { get; set; } = string.Empty;
    }
}
