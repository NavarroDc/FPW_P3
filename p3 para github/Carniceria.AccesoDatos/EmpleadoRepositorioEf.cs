using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Carniceria.Models;
using System.Threading.Tasks;

namespace Carniceria.AccesoDatos
{
    public class EmpleadoRepositorioEf
    {
        private readonly CarniceriaDbContext _context;

        public EmpleadoRepositorioEf(CarniceriaDbContext context)
        {
            _context = context;
        }

        //Obtener todos los empleados
        public async Task<List<Empleado>> ObtenerTodosAsync()
        {
            return await _context.Empleados.AsNoTracking().ToListAsync();
            
        }

        //Obtener empleado por ID (actualizar y eliminar)
        public async Task<Empleado?> ObtenerPorIdAsync(Guid id)
        {
            return await _context.Empleados.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id);
        }

        //Buscar empleado por número de identificación
        public async Task<Empleado?> ObtenerPorIdentificacionAsync(string identificacion)
        {
            return await _context.Empleados.AsNoTracking().FirstOrDefaultAsync(e => e.Identificacion == identificacion);
        }

        //Verificar si la identificación ya existe (validaciones post y put)
        public async Task<bool> ExisteIdentificacionAsync(string identificacion, Guid? ignorarId = null)
        {
            if (ignorarId.HasValue)
            {
                return await _context.Empleados.AsNoTracking().AnyAsync(e => e.Identificacion == identificacion && e.Id != ignorarId.Value);
            }
            return await _context.Empleados.AsNoTracking().AnyAsync(e => e.Identificacion == identificacion);
        }

        //Verificar si hay facturas asociadas
        public async Task<bool> TieneFacturasAsociadasAsync(Guid empleadoId)
        {
            return await _context.Facturas.AsNoTracking().AnyAsync(f => f.EmpleadoId == empleadoId);
        }

        //Crear nuevo empleado
        public async Task AgregarAsync(Empleado empleado)
        {
            await _context.Empleados.AddAsync(empleado);
            await _context.SaveChangesAsync();
        }

        //Actualizar empleado 
        public async Task ActualizarAsync(Empleado empleado)
        {
            _context.Empleados.Update(empleado);
            await _context.SaveChangesAsync();
        }

        public async Task EliminarAsync(Guid id)
        {
            var empleado = await _context.Empleados.FindAsync(id);
            if(empleado != null)
            {
                _context.Empleados.Remove(empleado);
                await _context.SaveChangesAsync();
            }
        }
    }
}