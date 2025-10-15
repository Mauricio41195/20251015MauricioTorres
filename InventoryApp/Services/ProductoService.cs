using InventoryApp.Models;
using InventoryApp.Repositories;

namespace InventoryApp.Services
{
    public class ProductoService
    {
        private readonly IProductoRepository _repo;

        public ProductoService(IProductoRepository repo) => _repo = repo;

        public Task<IEnumerable<Producto>> ObtenerProductosAsync() => _repo.GetAllAsync();
        public Task<Producto?> ObtenerPorIdAsync(int id) => _repo.GetByIdAsync(id);
        public Task CrearAsync(Producto p) => _repo.AddAsync(p);
        public Task ActualizarAsync(Producto p) => _repo.UpdateAsync(p);
        public Task EliminarAsync(int id) => _repo.DeleteAsync(id);
    }
}
