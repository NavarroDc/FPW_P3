using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using Carniceria.Models;
using Microsoft.EntityFrameworkCore;

namespace Carniceria.AccesoDatos
{
    public class FacturaRepositorioEf
    {
        private readonly CarniceriaDbContext _context;

        public FacturaRepositorioEf(CarniceriaDbContext context)
        {
            _context = context;
        }

        // 1. Obtener todas las facturas con sus detalles (sin rastreo)
        public async Task<List<Factura>> ObtenerTodasAsync()
        {
            return await _context.Facturas
                .AsNoTracking()
                .Include(f => f.Detalles)
                .ToListAsync();
        }

        // 2. Obtener factura por ID con sus detalles (sin rastreo)
        public async Task<Factura?> ObtenerPorIdAsync(Guid id)
        {
            return await _context.Facturas
                .AsNoTracking()
                .Include(f => f.Detalles)
                .FirstOrDefaultAsync(f => f.Id == id);
        }

        // 3. Buscar por número de factura o identificación del cliente
        public async Task<List<Factura>> BuscarAsync(string termino)
        {
            var terminoLimpio = termino.Trim().ToLower();

            return await _context.Facturas
                .AsNoTracking()
                .Include(f => f.Detalles)
                .Where(f => f.NumeroFactura.ToLower().Contains(terminoLimpio) ||
                            _context.Clientes.Any(c => c.Id == f.ClienteId && c.Identificacion.ToLower().Contains(terminoLimpio)))
                .ToListAsync();
        }

        // 4. Contar facturas registradas (para generación de consecutivos)
        public async Task<int> ContarFacturasAsync()
        {
            return await _context.Facturas.CountAsync();
        }

        // 5. Registrar nueva factura y actualizar inventario
        public async Task AgregarAsync(Factura factura)
        {
            if (factura.Id == Guid.Empty)
            {
                factura.Id = Guid.NewGuid();
            }

            if (factura.Detalles != null)
            {
                foreach (var detalle in factura.Detalles)
                {
                    if (detalle.IdentificadorDetalle == Guid.Empty)
                    {
                        detalle.IdentificadorDetalle = Guid.NewGuid();
                    }
                    

                    var producto = await _context.Productos.FindAsync(detalle.ProductoId);
                    if (producto != null)
                    {
                        producto.ExistenciaActual -= detalle.Cantidad;
                        _context.Productos.Update(producto);
                    }
                }
            }

            await _context.Facturas.AddAsync(factura);
            await _context.SaveChangesAsync();
        }

        // 6. Actualizar factura existente y recalcular existencias
        public async Task ActualizarAsync(Factura facturaActualizada)
        {
            var facturaOriginal = await _context.Facturas
                .Include(f => f.Detalles)
                .FirstOrDefaultAsync(f => f.Id == facturaActualizada.Id);

            if (facturaOriginal == null) return;

            // Manejo de inventario según cambio de estado
            if (facturaOriginal.EstadoId == 1 && facturaActualizada.EstadoId == 2)
            {
                foreach (var detalle in facturaActualizada.Detalles)
                {
                    var producto = await _context.Productos.FindAsync(detalle.ProductoId);
                    if (producto != null) producto.ExistenciaActual -= detalle.Cantidad;
                }
            }
            else if (facturaOriginal.EstadoId == 2 && facturaActualizada.EstadoId == 2)
            {
                foreach (var detOriginal in facturaOriginal.Detalles)
                {
                    var prod = await _context.Productos.FindAsync(detOriginal.ProductoId);
                    if (prod != null) prod.ExistenciaActual += detOriginal.Cantidad;
                }
                foreach (var detNuevo in facturaActualizada.Detalles)
                {
                    var prod = await _context.Productos.FindAsync(detNuevo.ProductoId);
                    if (prod != null) prod.ExistenciaActual -= detNuevo.Cantidad;
                }
            }
            else if (facturaOriginal.EstadoId == 2 && facturaActualizada.EstadoId == 3)
            {
                foreach (var detalle in facturaOriginal.Detalles)
                {
                    var producto = await _context.Productos.FindAsync(detalle.ProductoId);
                    if (producto != null) producto.ExistenciaActual += detalle.Cantidad;
                }
            }

            facturaOriginal.ClienteId = facturaActualizada.ClienteId;
            facturaOriginal.EmpleadoId = facturaActualizada.EmpleadoId;
            facturaOriginal.EstadoId = facturaActualizada.EstadoId;

            await _context.SaveChangesAsync();
        }

        // 7. Eliminar factura físicamente (Solo estado Pendiente)
        public async Task EliminarAsync(Guid id)
        {
            var factura = await _context.Facturas
                .Include(f => f.Detalles)
                .FirstOrDefaultAsync(f => f.Id == id);

            if (factura != null && factura.EstadoId == 1)
            {
                _context.Facturas.Remove(factura);
                await _context.SaveChangesAsync();
            }
        }

        // 8. Anular factura y reintegrar stock
        public async Task AnularAsync(Guid id)
        {
            var factura = await _context.Facturas
                .Include(f => f.Detalles)
                .FirstOrDefaultAsync(f => f.Id == id);

            if (factura == null || factura.EstadoId == 3) return;

            if (factura.EstadoId == 2)
            {
                foreach (var detalle in factura.Detalles)
                {
                    var producto = await _context.Productos.FindAsync(detalle.ProductoId);
                    if (producto != null) producto.ExistenciaActual += detalle.Cantidad;
                }
            }

            factura.EstadoId = 3;
            await _context.SaveChangesAsync();
        }
    }
}
