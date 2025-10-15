using InventoryApp.Data;
using InventoryApp.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryApp.Repositories
{
    public class ProductoRepository : IProductoRepository
    {
        private readonly ApplicationDbContext _context;
        public ProductoRepository(ApplicationDbContext context) => _context = context;

        public async Task<IEnumerable<Producto>> GetAllAsync() =>
            await _context.Productos.FromSqlRaw("EXEC sp_ObtenerProductos").ToListAsync();

        public async Task<Producto?> GetByIdAsync(int id) =>
            await _context.Productos.FindAsync(id);

        public async Task AddAsync(Producto p)
        {
            _context.Productos.Add(p);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Producto p)
        {
            _context.Productos.Update(p);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto != null)
            {
                _context.Productos.Remove(producto);
                await _context.SaveChangesAsync();
            }
        }
    }
}
