using InventoryApp.Models;
using InventoryApp.Repositories;

namespace InventoryApp.Services
{
    public class PedidoService
    {
        private readonly IPedidoRepository _pedidoRepo;
        private readonly IProductoRepository _productoRepo;

        public PedidoService(IPedidoRepository pedidoRepo, IProductoRepository productoRepo)
        {
            _pedidoRepo = pedidoRepo;
            _productoRepo = productoRepo;
        }

        public async Task RegistrarPedidoAsync(Pedido pedido)
        {
            foreach (var det in pedido.Detalles)
            {
                var producto = await _productoRepo.GetByIdAsync(det.ProductoId)
                    ?? throw new Exception("Producto no encontrado");

                if (producto.Cantidad < det.Cantidad)
                    throw new Exception($"No hay stock suficiente de {producto.Nombre}");

                producto.Cantidad -= det.Cantidad;
                await _productoRepo.UpdateAsync(producto);
            }
            await _pedidoRepo.AddAsync(pedido);
        }

        public async Task ActualizarEstadoPedidoAsync(int pedidoId, string nuevoEstado)
        {
            var pedido = await _pedidoRepo.GetByIdAsync(pedidoId)
                ?? throw new Exception("Pedido no encontrado");

            if ((nuevoEstado == "Cancelado" || nuevoEstado == "Rechazado") &&
                (pedido.Estado != "Cancelado" && pedido.Estado != "Rechazado"))
            {
                foreach (var det in pedido.Detalles)
                {
                    var producto = det.Producto;
                    producto.Cantidad += det.Cantidad;
                    await _productoRepo.UpdateAsync(producto);
                }
            }

            pedido.Estado = nuevoEstado;
            await _pedidoRepo.UpdateAsync(pedido);
        }

        public Task<IEnumerable<Pedido>> ObtenerPedidosAsync() => _pedidoRepo.GetAllAsync();
        public Task<Pedido?> ObtenerPorIdAsync(int id) => _pedidoRepo.GetByIdAsync(id);
    }
}
