using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Carniceria.Models;

namespace Carniceria.AccesoDatos
{
    public class ClienteRepositorioEf
    {
        //Buscar por número de identificación
        public async Task<Cliente?> ObtenerPorIdentificacionAsync(string identificacion)
        {
            return await _context.Clientes.FirstOrDefaultAsync(C => C.Identificacion == identificacion);
        }
        //Verificar si ya existe un cliente con la identificación ingresada (post y put)
        public async Task<bool> ExisteIdentificacionAsync(string identificacion, Guid? ignorarId = null)
        {
            if (ignorarId.HasValue)
            {
                return await _context.Clientes.AnyAsync(c => c.Identificacion == identificacion && c.Id != ignorarId.Value);
            }
            return await _context.Clientes.AnyAsync(c => c.Identificacion == identificacion);
        }

        //Verificar si el cliente tiene facturas antes de eliminar
        public async Task<bool> TieneFacturasAsociadasAsync(Guid clienteId)
        {
            return await _context.Facturas.AnyAsync(f => f.ClienteId == clienteId);
        }
        //Referencia interna del DbContext
        private readonly CarniceriaDbContext _context;

        public ClienteRepositorioEf(CarniceriaDbContext context)
        {
            _context = context;
        }

        //Leer todos
        public async Task<List<Cliente>> ObtenerTodosAsync()
        {
            return await _context.Clientes.ToListAsync();
        }

        //Leer por ID
        public async Task<Cliente?> ObtenerPorIdAsync(Guid id)
        {
            return await _context.Clientes.FirstOrDefaultAsync(c => c.Id == id);
        }

        //Crear
        public async Task AgregarAsync(Cliente cliente)
        {
            await _context.Clientes.AddAsync(cliente);
            await _context.SaveChangesAsync();
        }

        //Actualizar
        public async Task ActualizarAsync(Cliente cliente)
        {
            _context.Clientes.Update(cliente);
            await _context.SaveChangesAsync();
        }

        //Eliminar
        public async Task EliminarAsync(Guid id)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            if(cliente != null)
            {
                _context.Clientes.Remove(cliente);
                await _context.SaveChangesAsync();
            } 
        }
    }
}