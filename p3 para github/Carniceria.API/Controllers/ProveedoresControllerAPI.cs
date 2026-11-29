using Microsoft.AspNetCore.Mvc;
using Carniceria.Models;
using Carniceria.API.Datos;
using Carniceria.AccesoDatos;

namespace Carniceria.API.Controllers
{
    [Route("api/proveedores")]
    [ApiController]
    public class ProveedoresControllerAPI : ControllerBase
    {
        private readonly ProveedorRepositorioEf _repositorio;

        public ProveedoresControllerAPI(ProveedorRepositorioEf repositorio)
        {
            _repositorio = repositorio;
        }

        [HttpGet]//1. Consultar proveedores
        public async Task<ActionResult>GetProveedores()
        {
            var proveedores = await _repositorio.ObtenerTodosAsync();
            return Ok(proveedores);
        }

        [HttpGet("{id:guid}")]//2. Buscar proveedores por ID
        public async Task<IActionResult> GetProveedorPorId(Guid id)
        {
            var proveedor = await _repositorio.ObtenerPorIdAsync(id);
            if(proveedor == null)
            {
                return NotFound("Proveedor no encontrado...");
            }
            return Ok(proveedor);
        }

        //Buscar proveedor por identificación
        [HttpGet("buscar/{identificacion}")]
        public async Task<IActionResult> BuscarProveedor(string identificacion)
        {
            var termino = identificacion.Trim();
            var proveedor = await _repositorio.ObtenerPorIdentificacionAsync(termino);
            if(proveedor == null)
            {
                return NotFound("No existe un proveedor con esa identificación...");
            }
            return Ok(proveedor);
        }

        [HttpPost]//3. Registrar proveedores
        public async Task<ActionResult> RegistrarProveedor([FromBody] Proveedor proveedorNuevo)
        {
            if(await _repositorio.ExisteIdentificacionAsync(proveedorNuevo.Identificacion))
            {
                return BadRequest("Ya existe un proveedor con esa identificación...");
            }
            if(proveedorNuevo.Id == Guid.Empty)
            {
                proveedorNuevo.Id = Guid.NewGuid();
            }
            await _repositorio.AgregarAsync(proveedorNuevo);
            return CreatedAtAction(nameof(GetProveedorPorId), new { id = proveedorNuevo.Id }, proveedorNuevo);
        }

        [HttpPut("{id:guid}")]//4. Actualizar proveedores
        public async Task<ActionResult> ActualizarProveedor(Guid id, [FromBody] Proveedor proveedorActualizado)
        {
            if(id != proveedorActualizado.Id)
            {
                return BadRequest("Los IDs no coinciden...");
            }
            if(await _repositorio.ExisteIdentificacionAsync(proveedorActualizado.Identificacion, id))
            {
                return BadRequest("Ya existe otro proveedor con esa identificación...");
            }
            var existe = await _repositorio.ObtenerPorIdAsync(id);
            if(existe == null)
            {
                return NotFound("El proveedor a actualizar no existe...");
            }

            await _repositorio.ActualizarAsync(proveedorActualizado);
            return NoContent();

        }

        [HttpDelete("{id:guid}")]//5. Eliminar proveedores
        public async Task<IActionResult> EliminarProveedor(Guid id)
        {
            var proveedor = await _repositorio.ObtenerPorIdAsync(id);
            if(proveedor == null)
            {
                return NotFound("El proveedor a eliminar no existe...");
            }
            await _repositorio.EliminarAsync(id);
            return NoContent();
        }
    }
}