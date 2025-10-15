using InventoryApp.Models;
using InventoryApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace InventoryApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductosController : ControllerBase
    {
        private readonly ProductoService _service;
        public ProductosController(ProductoService service) => _service = service;

        [HttpGet] public async Task<IActionResult> Get() => Ok(await _service.ObtenerProductosAsync());
        [HttpGet("{id}")] public async Task<IActionResult> GetById(int id) => Ok(await _service.ObtenerPorIdAsync(id));
        [HttpPost] public async Task<IActionResult> Post([FromBody] Producto p) { await _service.CrearAsync(p); return Ok(p); }
        [HttpPut("{id}")] public async Task<IActionResult> Put(int id, [FromBody] Producto p) { if (id != p.Id) return BadRequest(); await _service.ActualizarAsync(p); return NoContent(); }
        [HttpDelete("{id}")] public async Task<IActionResult> Delete(int id) { await _service.EliminarAsync(id); return NoContent(); }
    }
}
