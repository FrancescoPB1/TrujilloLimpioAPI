namespace TrujilloLimpioAPI.Models
{
    using System.ComponentModel.DataAnnotations;

    public class Sector
    {
        [Key]
        public int SectorId { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
    }
}
