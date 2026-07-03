namespace TrujilloLimpioAPI.DTOs
{
    public class ActualizarPerfilRequest
    {
        public string Nombre { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string? Contrasena { get; set; }
    }
}
