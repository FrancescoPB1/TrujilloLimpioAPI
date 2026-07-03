namespace TrujilloLimpioAPI.Models
{
    using System.ComponentModel.DataAnnotations;

    public class Rol
    {
        [Key]
        public int RolId { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
    }
}
