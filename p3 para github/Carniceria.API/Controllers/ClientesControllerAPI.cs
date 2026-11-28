using Carniceria.AccesoDatos;
using Carniceria.API.Datos;
using Carniceria.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Carniceria.API.Controllers
{
    [Route("api/clientes")]
    [ApiController]
    public class ClientesControllerAPI : ControllerBase
    {
        private readonly ClienteRepositorioEf _clienteRepo;

        //Constructor
        public ClientesControllerAPI(ClienteRepositorioEf clienteRepo)
        {
            _clienteRepo = clienteRepo;
        }

        [HttpGet]//1. Consulta todos los clientes
        public async Task<ActionResult<IEnumerable<Cliente>>> GetClientes()
        {
            var clientes = await _clienteRepo.ObtenerTodosAsync();
            return Ok(clientes);
        }

        [HttpGet("buscar/{identificacion}")]//2. Buscar por identificación - RUTA: GET api/Cliente/Buscar/Cédula
        public async Task<ActionResult<Cliente>> BuscarCliente(string identificacion)
        {
            var cliente = await _clienteRepo.ObtenerPorIdentificacionAsync(identificacion);
            if (cliente == null) return NotFound();
            return Ok(cliente);
        }

        [HttpGet("{id:guid}")]//3. Consultar por guid - RUTA: GET api/Clientes/identificador interno
        public async Task<ActionResult<Cliente>> GetClientePorId(Guid id)
        {
            var cliente = await _clienteRepo.ObtenerPorIdAsync(id);
            if (cliente == null) return NotFound();
            return Ok(cliente);
        }

        [HttpPost]//4. Registrar cliente nuevo
        public async Task<ActionResult<Cliente>> RegistrarCliente(Cliente clienteNuevo)
        {
            bool existe = await _clienteRepo.ExisteIdentificacionAsync(clienteNuevo.Identificacion);

            if (existe)
            {
                return BadRequest("Ya existe un cliente con esa identificación...");
            }

            if (clienteNuevo.Id == Guid.Empty)
            {
                clienteNuevo.Id = Guid.NewGuid();
            }

            await _clienteRepo.AgregarAsync(clienteNuevo);
            return CreatedAtAction(nameof(GetClientePorId), new {id = clienteNuevo.Id}, clienteNuevo);
        }

        [HttpPut("{id:guid}")]//5. Actualizar cliente
        public async Task<IActionResult> ActualizarCliente(Guid id, Cliente clienteActualizado)
        {
            if (id != clienteActualizado.Id)
            {
                return BadRequest("Los IDs no coinciden...");
            }

            bool existeOtro = await _clienteRepo.ExisteIdentificacionAsync(clienteActualizado.Identificacion, id);
            if (existeOtro)
            {
                return BadRequest("Ya existe otro cliente con esa identificación...");
            }

            var clienteExistente = await _clienteRepo.ExisteIdentificacionAsync(clienteActualizado.Identificacion, id);
            if (clienteExistente == null) return NotFound();

            await _clienteRepo.ActualizarAsync(clienteActualizado);
            return NoContent();
        }

        [HttpDelete("{id:guid}")] //6. Eliminar clientes
        public async Task<IActionResult> EliminarCliente(Guid id)
        {
            var cliente = await _clienteRepo.ObtenerPorIdAsync(id);
            if (cliente == null) return NotFound();

            //Validación facturas asociadas
            if(await _clienteRepo.TieneFacturasAsociadasAsync(id))
            {
                return BadRequest("No se puede eliminar el cliente porque tiene facturas asociadas");
            }
            await _clienteRepo.EliminarAsync(id);
            return NoContent();
        }
    }
}