using Carniceria.AccesoDatos;
using Carniceria.API.Datos;
using Carniceria.Models;
using Microsoft.AspNetCore.Mvc;


namespace Carniceria.API.Controllers
{
    [Route("api/productos")]
    [ApiController]
    public class ProductosControllerAPI : ControllerBase
    {
        private readonly ProductoRepositorioEf _productoRepositorio;
        private readonly ProveedorRepositorioEf _proveedorRepositorio;

        public ProductosControllerAPI(
            ProductoRepositorioEf productoRepositorio,
            ProveedorRepositorioEf proveedorRepositorio)
        {
            _productoRepositorio = productoRepositorio;
            _proveedorRepositorio = proveedorRepositorio;
        }

        [HttpGet]//1. Consultar productos
        public async Task<IActionResult>GetProductos()
        {
            var productos = await _productoRepositorio.ObtenerTodosAsync();
            return Ok(productos);
        }

        [HttpGet("{id:guid}", Name = "GetProductoPorId")]//2. Buscar producto por guid
        public async Task<IActionResult>BuscarProducto(string termino)
        {
            if(string.IsNullOrWhiteSpace(termino))
    {
                return BadRequest("Debe ingresar un término de búsqueda...");
            }

            var producto = await _productoRepositorio.ObtenerPorCodigoONombreAsync(termino);

            if (producto == null)
            {
                return NotFound("No se encontraron productos con los datos ingresados...");
            }

            return Ok(producto);
        }

        [HttpGet("buscar/{codigo}")]//2. Buscar producto por código
        public async Task<IActionResult>GetProductoPorId(string codigo)
        {
            var termino = codigo.Trim();
            var producto = await _productoRepositorio.ObtenerPorCodigoONombreAsync(termino);
            if(producto == null)
            {
                return NotFound("No existe un producto registrado con ese código...");
            }
            return Ok(producto);
        }

        [HttpPost]//3. Registrar producto
        public async Task<IActionResult>RegistrarProducto([FromBody] Producto productoNuevo)
        {
           var proveedorExiste = await _proveedorRepositorio.ObtenerPorIdAsync(productoNuevo.ProveedorPrincipalId);
            if (proveedorExiste == null)
            {
                return BadRequest("El proveedor seleccionado no existe...");
            }

            // Validar que no se repita el código del producto
            if (await _productoRepositorio.ExisteCodigoAsync(productoNuevo.Codigo))
            {
                return BadRequest("Ya existe un producto registrado con ese código...");
            }

            if (productoNuevo.Id == Guid.Empty)
            {
                productoNuevo.Id = Guid.NewGuid();
            }

            await _productoRepositorio.AgregarAsync(productoNuevo);
            return CreatedAtRoute("GetProductoPorId", new { id = productoNuevo.Id }, productoNuevo); 
        }

        [HttpPut("{id:guid}")]//4. Actualizar producto
        public async Task<IActionResult> ActualizarProducto(Guid id, [FromBody]Producto productoActualizado)
        {
            if (id != productoActualizado.Id)
            {
                return BadRequest("Los IDs no coinciden.");
            }

            // Validar que el proveedor exista
            var proveedorExiste = await _proveedorRepositorio.ObtenerPorIdAsync(productoActualizado.ProveedorPrincipalId);
            if (proveedorExiste == null)
            {
                return BadRequest("El proveedor seleccionado no existe...");
            }

            // Validar que el código no pertenezca a otro producto
            if (await _productoRepositorio.ExisteCodigoAsync(productoActualizado.Codigo, id))
            {
                return BadRequest("Ya existe otro producto con el código ingresado.");
            }

            // Actualizar en la base de datos
            await _productoRepositorio.ActualizarAsync(productoActualizado);
            return NoContent();
        }

        [HttpDelete("{id:guid}")]//5. Eliminar producto
        public async Task<IActionResult> EliminarProducto(Guid id)
        {
            var producto = await _productoRepositorio.ObtenerPorIdAsync(id);
            if (producto == null)
            {
                return NotFound("El producto a eliminar no existe.");
            }

            await _productoRepositorio.EliminarAsync(id);
            return NoContent();
        }
    }
}