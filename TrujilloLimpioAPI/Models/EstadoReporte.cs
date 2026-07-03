namespace TrujilloLimpioAPI.Models
{
    using System.ComponentModel.DataAnnotations;

    public class EstadoReporte
    {
        [Key]
        public int EstadoId { get; set; }
        public string Nombre { get; set; } = string.Empty;
    }
}
