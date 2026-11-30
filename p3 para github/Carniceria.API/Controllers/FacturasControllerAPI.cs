using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Carniceria.Models;
using Carniceria.AccesoDatos;

namespace Carniceria.API.Controllers
{
    [Route("api/facturas")]
    [ApiController]
    public class FacturasControllerAPI : ControllerBase
    {
        private readonly CarniceriaDbContext _context;

        public FacturasControllerAPI(CarniceriaDbContext context)
        {
            _context = context;
        }

        // 1. Consultar todas las facturas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Factura>>> GetFacturas()
        {
            var facturas = await _context.Facturas
                .AsNoTracking()
                .Include(f => f.Detalles)
                .ToListAsync();

            return Ok(facturas);
        }

        // Buscar factura mediante ID interno
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<Factura>> GetFacturaPorId(Guid id)
        {
            var factura = await _context.Facturas
                .AsNoTracking()
                .Include(f => f.Detalles)
                .FirstOrDefaultAsync(f => f.Id == id);

            if (factura == null) return NotFound();
            return Ok(factura);
        }

        // 2. Buscar factura por Número de Factura o Identificación del Cliente
        [HttpGet("buscar/{termino}")]
        public async Task<ActionResult<IEnumerable<Factura>>> BuscarFactura(string termino)
        {
            if (string.IsNullOrWhiteSpace(termino))
            {
                return BadRequest("Debe ingresar un término de búsqueda.");
            }

            var terminoLimpio = termino.Trim().ToLower();

            var facturasEncontradas = await _context.Facturas
                .AsNoTracking()
                .Include(f => f.Detalles)
                .Where(f => f.NumeroFactura.ToLower().Contains(terminoLimpio) ||
                            _context.Clientes.Any(c => c.Id == f.ClienteId && c.Identificacion.ToLower().Contains(terminoLimpio)))
                .ToListAsync();

            if (!facturasEncontradas.Any()) return NotFound();
            return Ok(facturasEncontradas);
        }

        // 3. Registrar nueva factura
        [HttpPost]
        public async Task<ActionResult<Factura>> RegistrarFactura([FromBody] Factura nuevaFactura)
        {
            if (nuevaFactura.Detalles == null || !nuevaFactura.Detalles.Any())
            {
                return BadRequest("La factura debe contener como mínimo una línea de detalle");
            }

            int nroLinea = 1;
            foreach (var detalle in nuevaFactura.Detalles)
            {
                var productoDb = await _context.Productos.FindAsync(detalle.ProductoId);
                if (productoDb == null)
                {
                    return BadRequest("Uno de los productos seleccionados no existe en el inventario");
                }

                if (detalle.Cantidad > productoDb.ExistenciaActual)
                {
                    return BadRequest($"La cantidad solicitada para '{productoDb.Nombre}' supera la existencia actual ({productoDb.ExistenciaActual} disponibles).");
                }

                if (detalle.IdentificadorDetalle == Guid.Empty)
                {
                    detalle.IdentificadorDetalle = Guid.NewGuid();
                }

               
                detalle.OrdenLinea = nroLinea++;

                detalle.PrecioUnitario = productoDb.PrecioPorUnidadMedida;
                detalle.UnidadMedidaId = productoDb.UnidadMedidaId;

                // Calcular subtotal de la línea
                detalle.SubtotalLinea = detalle.Cantidad * detalle.PrecioUnitario;
            }

            // Datos automáticos 
            nuevaFactura.Id = Guid.NewGuid();
            var totalFacturas = await _context.Facturas.CountAsync();
            nuevaFactura.NumeroFactura = $"FAC-{(totalFacturas + 1).ToString("D4")}";
            nuevaFactura.FechaHoraEmision = DateTime.Now;
            nuevaFactura.EstadoId = 1; // 1 = Pendiente

            // 2. Calcular totales de la factura
            nuevaFactura.Subtotal = nuevaFactura.Detalles.Sum(d => d.SubtotalLinea);
            nuevaFactura.MontoDescuento = (nuevaFactura.Subtotal * nuevaFactura.PorcentajeDescuento) / 100m;
            nuevaFactura.BaseGravable = nuevaFactura.Subtotal - nuevaFactura.MontoDescuento;
            nuevaFactura.Iva = nuevaFactura.BaseGravable * 0.13m;
            nuevaFactura.Total = nuevaFactura.BaseGravable + nuevaFactura.Iva;

            await _context.Facturas.AddAsync(nuevaFactura);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetFacturaPorId), new { id = nuevaFactura.Id }, nuevaFactura);
        }

        // 4. Actualizar factura 
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> ActualizarFactura(Guid id, [FromBody] Factura facturaActualizada)
        {
            if (id != facturaActualizada.Id) return BadRequest("Los IDs de la factura no coinciden");

            var facturaOriginal = await _context.Facturas
                .Include(f => f.Detalles)
                .FirstOrDefaultAsync(f => f.Id == id);

            if (facturaOriginal == null) return NotFound();

            if (facturaOriginal.EstadoId == 3) // 3 = Anulada
            {
                return BadRequest("Una factura en estado Anulada no puede ser modificada");
            }

            // Inventario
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
            facturaOriginal.MetodoPagoId = facturaActualizada.MetodoPagoId;
            facturaOriginal.PorcentajeDescuento = facturaActualizada.PorcentajeDescuento;
            facturaOriginal.EstadoId = facturaActualizada.EstadoId;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // 5. Eliminar factura físicamente
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> EliminarFactura(Guid id)
        {
            var factura = await _context.Facturas
                .Include(f => f.Detalles)
                .FirstOrDefaultAsync(f => f.Id == id);

            if (factura == null) return NotFound();

            if (factura.EstadoId != 1) // 1 = Pendiente
            {
                return BadRequest("Únicamente las facturas en estado Pendiente pueden ser eliminadas físicamente. Las demás deben ser Anuladas");
            }

            _context.Facturas.Remove(factura);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // 6. Anular factura
        [HttpPut("anular/{id:guid}")]
        public async Task<IActionResult> AnularFactura(Guid id)
        {
            var factura = await _context.Facturas
                .Include(f => f.Detalles)
                .FirstOrDefaultAsync(f => f.Id == id);

            if (factura == null) return NotFound();

            if (factura.EstadoId == 3) // 3 = Anulada
            {
                return BadRequest("La factura ya se encuentra anulada.");
            }

            if (factura.EstadoId == 2) // 2 = Pagada
            {
                foreach (var detalle in factura.Detalles)
                {
                    var producto = await _context.Productos.FindAsync(detalle.ProductoId);
                    if (producto != null) producto.ExistenciaActual += detalle.Cantidad;
                }
            }

            factura.EstadoId = 3; // 3 = Anulada
            await _context.SaveChangesAsync();
            return NoContent();
        }

        //Reporte de ventas semanales
        [HttpGet("reporte-semanal")]
        public async Task<ActionResult<IEnumerable<Factura>>> GetReporteSemanal()
        {
            var hoy = DateTime.Today;

            // Calcula los días desde el lunes de la semana actual
            int diasDesdeLunes = ((int)hoy.DayOfWeek - (int)DayOfWeek.Monday + 7) % 7;
            var inicioSemana = hoy.AddDays(-diasDesdeLunes); // Lunes 00:00:00
            var finSemana = inicioSemana.AddDays(7).AddTicks(-1); // Domingo 23:59:59

            var reporte = await _context.Facturas
                .AsNoTracking()
                .Where(f => f.EstadoId == 2 && f.FechaHoraEmision >= inicioSemana && f.FechaHoraEmision <= finSemana)
                .OrderByDescending(f => f.Total)
                .ToListAsync();

            return Ok(reporte);
        }
    }
}