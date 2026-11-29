using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Carniceria.Models;
using System.Threading.Tasks;


namespace Carniceria.AccesoDatos
{
    public class ProveedorRepositorioEf
    {
        private readonly CarniceriaDbContext _context;

        public ProveedorRepositorioEf(CarniceriaDbContext context)
        {
            _context = context;
        }

        //Obtener todos los proveedores
        public async Task<List<Proveedor>> ObtenerTodosAsync()
        {
            return await _context.Proveedores.AsNoTracking().ToListAsync();
        }

        //Obtener proveedor por ID
        public async Task<Proveedor?> ObtenerPorIdAsync(Guid id)
        {
            return await _context.Proveedores.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
        }

        //Buscar proveedor por número de identificación
        public async Task<Proveedor?> ObtenerPorIdentificacionAsync(string identificacion)
        {
            return await _context.Proveedores.AsNoTracking().FirstOrDefaultAsync(p => p.Identificacion == identificacion);
        }

        //Validar si la identificación ya existe
        public async Task<bool> ExisteIdentificacionAsync(string identificacion, Guid? ignorarId = null)
        {
            if (ignorarId.HasValue)
            {
                return await _context.Proveedores.AsNoTracking().AnyAsync(p => p.Identificacion == identificacion && p.Id != ignorarId.Value);
            }
            return await _context.Proveedores.AsNoTracking().AnyAsync(p => p.Identificacion == identificacion);
        }

        //Registrar proveedor
        public async Task AgregarAsync(Proveedor proveedor)
        {
            await _context.Proveedores.AddAsync(proveedor);
            await _context.SaveChangesAsync();
        }

        //Actualizar proveedor
        public async Task ActualizarAsync(Proveedor proveedor)
        {
            _context.Proveedores.Update(proveedor);
            await _context.SaveChangesAsync();
        }

        //Eliminar proveedor
        public async Task EliminarAsync(Guid id)
        {
            var proveedor = await _context.Proveedores.FindAsync(id);
            if(proveedor != null)
            {
                _context.Proveedores.Remove(proveedor);
                await _context.SaveChangesAsync();
            }
        }
    }
}