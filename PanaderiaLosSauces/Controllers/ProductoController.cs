using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using PanaderiaLosSauces.Models;
using PanaderiaLosSauces.Repositories.Interfaces;
using PanaderiaLosSauces.ViewModels;

namespace PanaderiaLosSauces.Controllers;

[Route("productos")]
public class ProductoController : Controller
{
    private static readonly TextInfo TextInfo = CultureInfo.InvariantCulture.TextInfo;

    private readonly IProductoRepository _productoRepository;
    private readonly ICategoriaRepository _categoriaRepository;
    private readonly ILogger<ProductoController> _logger;

    public ProductoController(
        IProductoRepository productoRepository,
        ICategoriaRepository categoriaRepository,
        ILogger<ProductoController> logger)
    {
        _productoRepository = productoRepository;
        _categoriaRepository = categoriaRepository;
        _logger = logger;
    }

    // ---------- Listado ----------

    [HttpGet("")]
    [HttpGet("index")]
    public async Task<IActionResult> Index(string? buscar)
    {
        IEnumerable<Producto> productos = [];

        try
        {
            productos = await _productoRepository.GetTodosConSuCategoriaAsync(buscar);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al listar productos (buscar: {Buscar})", buscar);

            TempData["MensajeError"] = ex.GetBaseException() is NpgsqlException or TimeoutException
                ? "El sistema no está disponible en este momento para mostrar los productos. Intenta nuevamente en unos minutos o avisa al encargado."
                : "No pudimos cargar la lista de productos en este momento. Intenta actualizar la página o vuelve a intentarlo más tarde.";
        }

        ViewData["CurrentFilter"] = buscar;
        return View(productos);
    }

    // ---------- Formulario (modal) ----------

    // GET productos/formulario        -> formulario vacío (crear)
    // GET productos/formulario?id=7   -> formulario con los datos del producto (editar)
    [HttpGet("formulario")]
    public async Task<IActionResult> Formulario(int? id)
    {
        try
        {
            var viewModel = new ProductoViewModel { Estado = Estados.Activo };

            if (id is not null)
            {
                var producto = await _productoRepository.GetByIdAsync(id.Value);

                if (producto is null || producto.Estado == Estados.Eliminado)
                    return NotFound();

                viewModel = new ProductoViewModel
                {
                    Id = producto.Id,
                    Nombre = producto.Nombre,
                    Descripcion = producto.Descripcion,
                    PrecioVenta = producto.PrecioVenta,
                    StockActual = producto.StockActual,
                    Estado = producto.Estado,
                    CategoriaId = producto.CategoriaId
                };
            }

            viewModel.Categorias = await ObtenerCategoriasSelectListAsync();
            return PartialView("_ProductoForm", viewModel);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al cargar el formulario de producto (id: {Id})", id);
            return StatusCode(StatusCodes.Status500InternalServerError);
        }
    }

    // ---------- Crear ----------

    [HttpPost("crear")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(ProductoViewModel viewModel)
    {
        try
        {
            if (!await ValidarAsync(viewModel))
                return FormularioInvalido(viewModel);

            var producto = new Producto();
            Aplicar(producto, viewModel);

            await _productoRepository.AddAsync(producto);
            await _productoRepository.SaveChangesAsync();

            TempData["MensajeExito"] = $"El producto '{producto.Nombre}' se registró correctamente.";
            return Ok();
        }
        catch (Exception ex)
        {
            return FalloAlGuardar(ex, viewModel);
        }
    }

    // ---------- Actualizar ----------

    [HttpPost("actualizar")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Actualizar(ProductoViewModel viewModel)
    {
        try
        {
            if (!await ValidarAsync(viewModel))
                return FormularioInvalido(viewModel);

            var producto = await _productoRepository.GetByIdAsync(viewModel.Id);

            // Un producto eliminado no se edita (evita "resucitarlo" por accidente).
            if (producto is null || producto.Estado == Estados.Eliminado)
                return NotFound();

            Aplicar(producto, viewModel);
            await _productoRepository.SaveChangesAsync();

            TempData["MensajeExito"] = $"Los datos del producto '{producto.Nombre}' se actualizaron correctamente.";
            return Ok();
        }
        catch (Exception ex)
        {
            return FalloAlGuardar(ex, viewModel);
        }
    }

    // ---------- Eliminar (borrado lógico) ----------

    [HttpPost("eliminar")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Eliminar(int id, string? buscar)
    {
        try
        {
            var producto = id > 0 ? await _productoRepository.GetByIdAsync(id) : null;

            if (producto is null || producto.Estado == Estados.Eliminado)
            {
                TempData["MensajeError"] = "Este producto ya no está disponible o fue eliminado anteriormente.";
            }
            else
            {
                producto.Estado = Estados.Eliminado;
                await _productoRepository.SaveChangesAsync();

                TempData["MensajeExito"] = $"El producto '{producto.Nombre}' se eliminó correctamente.";
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar el producto {Id}", id);
            TempData["MensajeError"] = "No se pudo eliminar el producto en este momento. Inténtalo nuevamente más tarde.";
        }

        return RedirectToAction(nameof(Index), new { buscar });
    }

    // ---------- Helpers ----------

    // Copia los datos del formulario a la entidad (se usa en crear y actualizar).
    private static void Aplicar(Producto producto, ProductoViewModel viewModel)
    {
        producto.Nombre = TextInfo.ToTitleCase(viewModel.Nombre.Trim().ToLowerInvariant());
        producto.Descripcion = string.IsNullOrWhiteSpace(viewModel.Descripcion) ? null : viewModel.Descripcion.Trim();
        producto.PrecioVenta = viewModel.PrecioVenta;
        producto.StockActual = viewModel.StockActual;
        producto.Estado = viewModel.Estado;
        producto.CategoriaId = viewModel.CategoriaId;
    }

    // Además de las anotaciones del ViewModel, valida lo que un POST manipulado podría saltarse:
    // Deja la lista de categorías cargada en el ViewModel.
    private async Task<bool> ValidarAsync(ProductoViewModel viewModel)
    {
        viewModel.Categorias = await ObtenerCategoriasSelectListAsync();

        if (!Estados.Editables.Contains(viewModel.Estado))
            ModelState.AddModelError(nameof(viewModel.Estado), "Selecciona un estado válido.");

        if (viewModel.Categorias.All(c => c.Value != viewModel.CategoriaId.ToString()))
            ModelState.AddModelError(nameof(viewModel.CategoriaId), "Selecciona una categoría válida.");

        return ModelState.IsValid;
    }

    private async Task<IEnumerable<SelectListItem>> ObtenerCategoriasSelectListAsync()
    {
        var categorias = await _categoriaRepository.GetAllAsync();

        return
        [
            .. categorias
                .Where(c => c.Estado == Estados.Activo)
                .OrderBy(c => c.Nombre)
                .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Nombre })
        ];
    }

    // Devuelve el formulario con los errores (HTTP 422) para que el JS lo vuelva a pintar en el modal.
    private IActionResult FormularioInvalido(ProductoViewModel viewModel)
    {
        viewModel.Categorias ??= [];
        Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
        return PartialView("_ProductoForm", viewModel);
    }

    private IActionResult FalloAlGuardar(Exception ex, ProductoViewModel viewModel)
    {
        _logger.LogError(ex, "Error al guardar el producto {Id}", viewModel.Id);

        ModelState.AddModelError(string.Empty, ex switch
        {
            DbUpdateConcurrencyException => "Otra persona modificó este producto mientras lo editabas. Cierra el formulario y vuelve a abrirlo.",
            DbUpdateException => "No se pudieron guardar los cambios del producto. Revisa la información e inténtalo nuevamente.",
            _ => "No pudimos guardar los datos en este momento. Vuelve a intentarlo en unos minutos."
        });

        return FormularioInvalido(viewModel);
    }
}
