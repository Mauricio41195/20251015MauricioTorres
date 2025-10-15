using InventoryApp.Models;
using InventoryApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace InventoryApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PedidosController : ControllerBase
    {
        private readonly PedidoService _service;
        public PedidosController(PedidoService service) => _service = service;

        [HttpGet] public async Task<IActionResult> Get() => Ok(await _service.ObtenerPedidosAsync());
        [HttpGet("{id}")] public async Task<IActionResult> GetById(int id) => Ok(await _service.ObtenerPorIdAsync(id));

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Pedido pedido)
        {
            await _service.RegistrarPedidoAsync(pedido);
            return Ok(pedido);
        }

        [HttpPut("{id}/estado")]
        public async Task<IActionResult> CambiarEstado(int id, [FromBody] string estado)
        {
            await _service.ActualizarEstadoPedidoAsync(id, estado);
            return NoContent();
        }
    }
}
