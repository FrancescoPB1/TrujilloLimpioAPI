namespace TrujilloLimpioAPI.Controllers
{
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;
    using TrujilloLimpioAPI.Data;

    [ApiController]
    [Route("api")]
    [Authorize]
    public class CatalogoController : ControllerBase
    {
        private readonly AppDbContext _db;

        public CatalogoController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet("tipos-incidencia")]
        public async Task<IActionResult> GetTipos()
            => Ok(await _db.TiposIncidencia.ToListAsync());

        [HttpGet("sectores")]
        public async Task<IActionResult> GetSectores()
            => Ok(await _db.Sectores.ToListAsync());

        [HttpGet("estados")]
        public async Task<IActionResult> GetEstados()
            => Ok(await _db.EstadosReporte.ToListAsync());
    }
}
