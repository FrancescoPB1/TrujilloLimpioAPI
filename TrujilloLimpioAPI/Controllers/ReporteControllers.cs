namespace TrujilloLimpioAPI.Controllers
{
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;
    using System.Security.Claims;
    using TrujilloLimpioAPI.Data;
    using TrujilloLimpioAPI.DTOs;
    using TrujilloLimpioAPI.Models;

    [ApiController]
    [Route("api/reportes")]
    [Authorize]
    public class ReporteController : ControllerBase
    {
        private readonly AppDbContext _db;

        public ReporteController(AppDbContext db)
        {
            _db = db;
        }
        [HttpGet]
        public async Task<IActionResult> GetReportes()
        {
            var usuarioId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);

            // Seleccionamos directamente mapeando hacia el DTO. No hay .Include() ni bucles.
            var reportes = await _db.Reportes
                .Where(r => r.CiudadanoId == usuarioId)
                .Select(r => new ReporteResponseDTO
                {
                    ReporteId = r.ReporteId,
                    Descripcion = r.Descripcion,
                    Latitud = r.Latitud,
                    Longitud = r.Longitud,
                    FotoUrl = r.FotoUrl,
                    FechaCreacion = r.FechaCreacion,
                    CiudadanoId = r.CiudadanoId,
                    TipoId = r.TipoId,
                    EstadoId = r.EstadoId,
                    SectorId = r.SectorId,
                    ObservacionAdmin=r.ObservacionAdmin,
                    Direccion = r.Direccion,
                    FotoResolucionUrl = r.FotoResolucionUrl

                })
                .ToListAsync();

            return Ok(reportes);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetReporte(int id)
        {
            var reporte = await _db.Reportes
                .Where(r => r.ReporteId == id)
                .Select(r => new ReporteResponseDTO
                {
                    ReporteId = r.ReporteId,
                    Descripcion = r.Descripcion,
                    Latitud = r.Latitud,
                    Longitud = r.Longitud,
                    FotoUrl = r.FotoUrl,
                    FechaCreacion = r.FechaCreacion,
                    CiudadanoId = r.CiudadanoId,
                    TipoId = r.TipoId,
                    EstadoId = r.EstadoId,
                    SectorId = r.SectorId,
                    FotoResolucionUrl = r.FotoResolucionUrl
                })
                .FirstOrDefaultAsync();

            if (reporte == null) return NotFound();
            return Ok(reporte);
        }

        [HttpGet("todos")]
        public async Task<IActionResult> GetTodosLosReportes()
        {
            var reportes = await _db.Reportes
                .Select(r => new ReporteResponseDTO
                {
                    ReporteId = r.ReporteId,
                    Descripcion = r.Descripcion,
                    Latitud = r.Latitud,
                    Longitud = r.Longitud,
                    FotoUrl = r.FotoUrl,
                    FechaCreacion = r.FechaCreacion,
                    CiudadanoId = r.CiudadanoId,
                    TipoId = r.TipoId,
                    EstadoId = r.EstadoId,
                    SectorId = r.SectorId,
                    ObservacionAdmin = r.ObservacionAdmin,
                    NombreCiudadano = r.Ciudadano.Nombre,
                    // ¡ESTA ES LA LÍNEA QUE LE FALTABA AL ADMIN!
                    Direccion = r.Direccion,
                    FotoResolucionUrl = r.FotoResolucionUrl
                })
                .OrderByDescending(r => r.ReporteId)
                .ToListAsync();

            return Ok(reportes);
        }

        [HttpPost]
        public async Task<IActionResult> CrearReporte([FromBody] ReporteRequest request)
        {
            var ciudadanoId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var reporte = new Reporte
            {
                Descripcion = request.Descripcion,
                Latitud = request.Latitud,
                Longitud = request.Longitud,
                FotoUrl = request.FotoUrl,
                CiudadanoId = ciudadanoId,
                TipoId = request.TipoId,
                SectorId = request.SectorId,
                EstadoId = 1, // Pendiente por defecto
                Direccion = request.Direccion,
            };

            _db.Reportes.Add(reporte);
            await _db.SaveChangesAsync();

            
            var responseDto = new ReporteResponseDTO
            {
                ReporteId = reporte.ReporteId,
                Descripcion = reporte.Descripcion,
                Latitud = reporte.Latitud,
                Longitud = reporte.Longitud,
                FotoUrl = reporte.FotoUrl,
                FechaCreacion = reporte.FechaCreacion,
                CiudadanoId = reporte.CiudadanoId,
                TipoId = reporte.TipoId,
                EstadoId = reporte.EstadoId,
                SectorId = reporte.SectorId,
                Direccion = reporte.Direccion
            };

            return Ok(responseDto);
        }

        [HttpPut("{id}/estado")]
        public async Task<IActionResult> ActualizarEstado(int id, [FromBody] CambioEstadoRequest request)
        {
            var reporte = await _db.Reportes.FindAsync(id);
            if (reporte == null) return NotFound();

            var adminId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            reporte.EstadoId = request.EstadoId;

            var historial = new HistorialEstado
            {
                ReporteId = id,
                EstadoId = request.EstadoId,
                CambiadoPorId = adminId,
                Observacion = request.Observacion
            };

            _db.HistorialEstados.Add(historial);
            await _db.SaveChangesAsync();
            return Ok();
        }

        [HttpGet("{id}/historial")]
        public async Task<IActionResult> GetHistorial(int id)
        {
            var historial = await _db.HistorialEstados
                .Include(h => h.Estado)
                .Include(h => h.CambiadoPor)
                .Where(h => h.ReporteId == id)
                .OrderByDescending(h => h.FechaCambio)
                .ToListAsync();

            return Ok(historial);
        }

        [HttpPut("{id}/gestion")]
        public async Task<IActionResult> ActualizarGestion(int id, [FromBody] ActualizarGestionRequest request)
        {
            var reporte = await _db.Reportes.FindAsync(id);
            if (reporte == null) return NotFound("Reporte no encontrado");

            reporte.EstadoId = request.EstadoId;
            reporte.ObservacionAdmin = request.Observacion;

            // Si el administrador tomó una foto (envió texto Base64), lo guardamos
            if (!string.IsNullOrEmpty(request.FotoResolucion))
            {
                reporte.FotoResolucionUrl = request.FotoResolucion;
            }

            await _db.SaveChangesAsync();
            return Ok();
        }
    }
}
