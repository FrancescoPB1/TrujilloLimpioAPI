namespace TrujilloLimpioAPI.Controllers
{
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;
    using TrujilloLimpioAPI.Data;
    using TrujilloLimpioAPI.DTOs;
    using TrujilloLimpioAPI.Helpers;
    using TrujilloLimpioAPI.Models;

    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly JwtHelper _jwt;

        public AuthController(AppDbContext db, JwtHelper jwt)
        {
            _db = db;
            _jwt = jwt;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            // 1. Buscamos al usuario SOLO por su correo (sin filtrar si está activo aún)
            var usuario = await _db.Usuarios
                .Include(u => u.Rol)
                .FirstOrDefaultAsync(u => u.Correo == request.Correo);

            // 2. Si el correo no existe o la contraseña está mal, damos el error genérico por seguridad
            if (usuario == null || !BCrypt.Net.BCrypt.Verify(request.Contrasena, usuario.ContrasenaHash))
                return Unauthorized(new { mensaje = "Credenciales incorrectas" });

            // 3. Si el usuario existe y su contraseña es correcta, pero está inactivo:
            if (!usuario.Activo)
                return Unauthorized(new { mensaje = "Tu cuenta ha sido desactivada. Contacta al administrador." });

            // 4. Si pasa todos los filtros, generamos su pase de entrada (Token)
            var token = _jwt.GenerarToken(usuario);

            return Ok(new LoginResponse
            {
                Token = token,
                Rol = usuario.Rol.Nombre,
                Nombre = usuario.Nombre,
                Telefono = usuario.Telefono,
                UsuarioId = usuario.UsuarioId
            });
        }

        [HttpPost("registro")]
        public async Task<IActionResult> Registro([FromBody] RegistroRequest request)
        {
            var existe = await _db.Usuarios.AnyAsync(u => u.Correo == request.Correo);
            if (existe) return BadRequest(new { mensaje = "El correo ya está registrado" });

            var usuario = new Usuario
            {
                Nombre = request.Nombre,
                Correo = request.Correo,
                ContrasenaHash = BCrypt.Net.BCrypt.HashPassword(request.Contrasena),
                Telefono = request.Telefono,
                RolId = 1 // Ciudadano por defecto
            };

            _db.Usuarios.Add(usuario);
            await _db.SaveChangesAsync();

            return Ok(new { mensaje = "Usuario registrado correctamente" });
        }

        [HttpPost("registro-admin")]
        [Authorize(Roles = "Administrador")] // ¡Protección extrema! Solo admins pueden entrar aquí
        public async Task<IActionResult> RegistroAdmin([FromBody] RegistroRequest request)
        {
            // 1. Verificamos que el correo no exista
            var existe = await _db.Usuarios.AnyAsync(u => u.Correo == request.Correo);
            if (existe) return BadRequest(new { mensaje = "El correo ya está registrado" });

            // 2. Creamos el usuario pero con Rol 2 (Administrador)
            var usuario = new Usuario
            {
                Nombre = request.Nombre,
                Correo = request.Correo,
                ContrasenaHash = BCrypt.Net.BCrypt.HashPassword(request.Contrasena),
                Telefono = request.Telefono,
                RolId = 2, // ¡AQUÍ ESTÁ LA CLAVE! Rol Administrador
                Activo = true
            };

            _db.Usuarios.Add(usuario);
            await _db.SaveChangesAsync();

            return Ok(new { mensaje = "Administrador registrado correctamente" });
        }

        [HttpPut("perfil")]
        [Authorize] // Muy importante: protege la ruta
        public async Task<IActionResult> ActualizarPerfil([FromBody] ActualizarPerfilRequest request)
        {
            // 1. Extraemos el ID del ciudadano directamente de su Token de sesión
            var usuarioId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);

            // 2. Buscamos al usuario en la base de datos
            var usuario = await _db.Usuarios.FindAsync(usuarioId);
            if (usuario == null) return NotFound(new { mensaje = "Usuario no encontrado" });

            // 3. Actualizamos los datos personales
            usuario.Nombre = request.Nombre;
            usuario.Telefono = request.Telefono;

            // 4. Lógica de la contraseña: Solo la cambiamos si el ciudadano escribió una nueva
            if (!string.IsNullOrEmpty(request.Contrasena))
            {
                // REGLA: Que no sea igual a la actual
                bool esIgual = BCrypt.Net.BCrypt.Verify(request.Contrasena, usuario.ContrasenaHash);
                if (esIgual)
                {
                    return BadRequest(new { mensaje = "La nueva contraseña no puede ser igual a la actual" });
                }

                usuario.ContrasenaHash = BCrypt.Net.BCrypt.HashPassword(request.Contrasena);
            }

            // 5. Guardamos en SQL Server
            await _db.SaveChangesAsync();

            return Ok(new { mensaje = "Perfil actualizado correctamente" });
        }

        [HttpGet("usuarios")]
        [Authorize(Roles = "Administrador")] // Solo el admin puede ver la lista completa
        public async Task<IActionResult> GetUsuarios()
        {
            var usuarios = await _db.Usuarios
                .Include(u => u.Rol)
                .Select(u => new UsuarioResponseDTO
                {
                    UsuarioId = u.UsuarioId,
                    Nombre = u.Nombre,
                    Correo = u.Correo,
                    Telefono = u.Telefono,
                    Rol = u.Rol.Nombre,
                    Activo = u.Activo
                })
                .ToListAsync();

            return Ok(usuarios);
        }

        [HttpPut("usuarios/{id}/estado")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> CambiarEstadoUsuario(int id, [FromBody] CambiarEstadoUsuarioRequest request)
        {
            var usuario = await _db.Usuarios.FindAsync(id);
            if (usuario == null) return NotFound(new { mensaje = "Usuario no encontrado" });

            // Medida de seguridad: Evitar que el admin se desactive a sí mismo
            var currentUserId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
            if (id == currentUserId) return BadRequest(new { mensaje = "No puedes desactivar tu propia cuenta" });

            usuario.Activo = request.Activo;
            await _db.SaveChangesAsync();

            return Ok(new { mensaje = "Estado de usuario actualizado" });
        }
    }

}
