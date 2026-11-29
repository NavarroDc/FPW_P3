using Carniceria.API.Datos;
using Microsoft.AspNetCore.Mvc;
using Carniceria.Models;
using Carniceria.AccesoDatos;

namespace Carniceria.API.Controllers
{
    [Route("api/empleados")]
    [ApiController]
    public class EmpleadosControllerAPI : ControllerBase
    {
        private readonly EmpleadoRepositorioEf _repositorio;

        public EmpleadosControllerAPI(EmpleadoRepositorioEf repositorio)
        {
            _repositorio = repositorio;
        }

        [HttpGet]//1. Consultar empleados (lista completa)
        public async Task<IActionResult> GetEmpleados()
        {
            var empleados = await _repositorio.ObtenerTodosAsync();
            return Ok(empleados);
        }

        [HttpGet("buscar/{identificacion}")]//2. Buscar empleado por identificación
        public async Task<ActionResult>BuscarEmpleadoString(string identificacion)
        {
            var empleado = await _repositorio.ObtenerPorIdentificacionAsync(identificacion);
            if (empleado == null) return NotFound();
            return Ok(empleado);
        }

        //2. Método para buscar empleado por Guid
        [HttpGet("{id:guid}")]
        public async Task<ActionResult> GetEmpleadoPorId(Guid id)
        {
            var empleado = await _repositorio.ObtenerPorIdAsync(id);
            if (empleado == null) return NotFound();
            return Ok(empleado);
        }

        [HttpPost]//3. Registrar empleado
        public async Task<IActionResult> RegistrarEmpleado([FromBody]Empleado empleadoNuevo)
        {
           bool existe = await _repositorio.ExisteIdentificacionAsync(empleadoNuevo.Identificacion);
            if (existe)
            {
                return BadRequest("Ya existe un empleado con esa identificación...");
            } 
            if(empleadoNuevo.Id == Guid.Empty)
            {
                empleadoNuevo.Id = Guid.NewGuid();
            }

            await _repositorio.AgregarAsync(empleadoNuevo);
            return CreatedAtAction(nameof(GetEmpleadoPorId), new { id = empleadoNuevo.Id }, empleadoNuevo);
        }

        [HttpPut("{id:guid}")]//4. Actualizar empleado
        public async Task<IActionResult> ActualizarEmpleado(Guid id, [FromBody]Empleado empleadoActualizado)
        {
           if (id != empleadoActualizado.Id)
            {
                return BadRequest("Los IDs no coinciden...");
            }

            bool existeOtro = await _repositorio.ExisteIdentificacionAsync(empleadoActualizado.Identificacion, id);
            if (existeOtro)
            {
                return BadRequest("Ya existe otro empleado con la identificación ingresada...");
            }

            var empleadoExistente = await _repositorio.ObtenerPorIdAsync(id);
            if(empleadoExistente == null)
            {
                return NotFound();
            }

            await _repositorio.ActualizarAsync(empleadoActualizado);
            return NoContent();
        }

        [HttpDelete("{id:guid}")]//5.Eliminar empleado
        public async Task<IActionResult> EliminarEmpleado (Guid id)
        {
            var empleado = await _repositorio.ObtenerPorIdAsync (id);
            if(empleado == null)
            {
                return NotFound();
            }

            bool tieneFacturas = await _repositorio.TieneFacturasAsociadasAsync(id);
            if (tieneFacturas)
            {
                return BadRequest("No se puede eliminar a la persona empleada porque tiene facturas asociadas...");
            }

            await _repositorio.EliminarAsync(id);
            return NoContent();
        }
    }
}