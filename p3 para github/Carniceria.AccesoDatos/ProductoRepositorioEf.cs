using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Carniceria.Models;
using System.Threading.Tasks;

namespace Carniceria.AccesoDatos
{
    public class ProductoRepositorioEf
    {
        private readonly CarniceriaDbContext _context;

        public ProductoRepositorioEf(CarniceriaDbContext context)
        {
            _context = context;
        }

        // 1. Obtener todos los productos 
        public async Task<List<Producto>> ObtenerTodosAsync()
        {
            return await _context.Productos
                .AsNoTracking()
                .ToListAsync();
        }

        // 2. Obtener producto por ID 
        public async Task<Producto?> ObtenerPorIdAsync(Guid id)
        {
            return await _context.Productos
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        // 3. Buscar producto por código o nombre 
        public async Task<Producto?> ObtenerPorCodigoONombreAsync(string busqueda)
        {
            var termino = busqueda.Trim().ToLower();

            return await _context.Productos
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Codigo.ToLower() == termino ||
                                          p.Nombre.ToLower().Contains(termino));
        }

        // 4. Validar si ya existe un producto con el mismo nombre
        public async Task<bool> ExisteNombreAsync(string nombre, Guid? ignorarId = null)
        {
            var nombreLimpio = nombre.Trim();
            if (ignorarId.HasValue)
            {
                return await _context.Productos
                    .AsNoTracking()
                    .AnyAsync(p => p.Nombre == nombreLimpio && p.Id != ignorarId.Value);
            }
            return await _context.Productos
                .AsNoTracking()
                .AnyAsync(p => p.Nombre == nombreLimpio);
        }

        // Validar si ya existe un producto con el mismo código
        public async Task<bool> ExisteCodigoAsync(string codigo, Guid? ignorarId = null)
        {
            var termino = codigo.Trim();
            if (ignorarId.HasValue)
            {
                return await _context.Productos
                    .AsNoTracking()
                    .AnyAsync(p => p.Codigo == termino && p.Id != ignorarId.Value);
            }
            return await _context.Productos
                .AsNoTracking()
                .AnyAsync(p => p.Codigo == termino);
        }

        // 5. Registrar nuevo producto 
        public async Task AgregarAsync(Producto producto)
        {
            await _context.Productos.AddAsync(producto);
            await _context.SaveChangesAsync();
        }

        // 6. Actualizar producto 
        public async Task ActualizarAsync(Producto producto)
        {
            _context.Productos.Update(producto);
            await _context.SaveChangesAsync();
        }

        // 7. Eliminar producto
        public async Task EliminarAsync(Guid id)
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