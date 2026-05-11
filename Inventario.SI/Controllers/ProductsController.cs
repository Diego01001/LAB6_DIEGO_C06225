using Inventario.BL;
using Inventario.MODEL;
using Microsoft.AspNetCore.Mvc;

namespace Inventario.SI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        // Clase de lógica de negocio usada para manejar los productos.
        private readonly GestorInventario _gestor;

        // ASP.NET Core inyecta GestorInventario automáticamente.
        public ProductsController(GestorInventario gestor)
        {
            _gestor = gestor;
        }

        // GET: api/products
        // Obtiene todos los productos registrados.
        [HttpGet]
        public ActionResult<IEnumerable<Producto>> GetProducts()
        {
            var productos = _gestor.ObtenerProductos();

            return Ok(productos);
        }

        // GET: api/products/5
        // Obtiene un producto específico por su id.
        [HttpGet("{id}")]
        public ActionResult<Producto> GetProductById(int id)
        {
            var producto = _gestor.ObtenerProductoPorId(id);

            if (producto == null)
            {
                return NotFound(new
                {
                    mensaje = "Producto no encontrado."
                });
            }

            return Ok(producto);
        }

        // GET: api/products/search?term=arroz
        // Busca productos por nombre o categoría.
        [HttpGet("search")]
        public ActionResult<IEnumerable<Producto>> SearchProducts([FromQuery] string term)
        {
            if (string.IsNullOrWhiteSpace(term))
            {
                return BadRequest(new
                {
                    mensaje = "Debe ingresar un término de búsqueda."
                });
            }

            var productos = _gestor.BuscarProductosPorNombre(term);

            return Ok(productos);
        }

        // POST: api/products
        // Crea un nuevo producto.
        [HttpPost]
        public ActionResult<Producto> CreateProduct([FromBody] Producto producto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _gestor.AgregarProducto(producto);

            return CreatedAtAction(
                nameof(GetProductById),
                new { id = producto.Id },
                producto
            );
        }

        // PUT: api/products/5
        // Actualiza un producto existente.
        [HttpPut("{id}")]
        public IActionResult UpdateProduct(int id, [FromBody] Producto producto)
        {
            if (id != producto.Id)
            {
                return BadRequest(new
                {
                    mensaje = "El id de la URL no coincide con el id del producto."
                });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var productoExistente = _gestor.ObtenerProductoPorId(id);

            if (productoExistente == null)
            {
                return NotFound(new
                {
                    mensaje = "Producto no encontrado."
                });
            }

            _gestor.ActualizarProducto(producto);

            return NoContent();
        }

        // DELETE: api/products/5
        // Elimina un producto por id.
        [HttpDelete("{id}")]
        public IActionResult DeleteProduct(int id)
        {
            var producto = _gestor.ObtenerProductoPorId(id);

            if (producto == null)
            {
                return NotFound(new
                {
                    mensaje = "Producto no encontrado."
                });
            }

            _gestor.EliminarProducto(id);

            return NoContent();
        }
    }
}