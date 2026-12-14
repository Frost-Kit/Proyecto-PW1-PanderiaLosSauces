using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using PanaderiaLosSauces.Models;
using PanaderiaLosSauces.Repositories.Interfaces;
using PanaderiaLosSauces.ViewModels;

namespace PanaderiaLosSauces.Controllers;

[Route("insumos")]
public class InsumoController : Controller
{
    private static readonly TextInfo TextInfo = CultureInfo.InvariantCulture.TextInfo;

    private readonly IInsumoRepository _insumoRepository;
    private readonly ICategoriaRepository _categoriaRepository;
    private readonly ILogger<InsumoController> _logger;

    public InsumoController(
        IInsumoRepository insumoRepository,
        ICategoriaRepository categoriaRepository,
        ILogger<InsumoController> logger)
    {
        _insumoRepository = insumoRepository;
        _categoriaRepository = categoriaRepository;
        _logger = logger;
    }

    // ---------- Listado ----------

    [HttpGet("")]
    [HttpGet("index")]
    public async Task<IActionResult> Index()
    {
        IEnumerable<Insumo> insumos = [];

        try
        {
            insumos = await _insumoRepository.GetTodosConCategoriasAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al listar los insumos");

            TempData["MensajeError"] = ex.GetBaseException() is NpgsqlException or TimeoutException
                ? "El sistema no está disponible en este momento para mostrar los insumos. Intenta nuevamente en unos minutos o avisa al encargado."
                : "No pudimos cargar la lista de insumos en este momento. Intenta actualizar la página o vuelve a intentarlo más tarde.";
        }

        return View(insumos);
    }

    // ---------- Formulario (modal) ----------

    // GET insumos/formulario        -> formulario vacío (crear)
    // GET insumos/formulario?id=7   -> formulario con los datos del insumo (editar)
    [HttpGet("formulario")]
    public async Task<IActionResult> Formulario(int? id)
    {
        try
        {
            var viewModel = new InsumoViewModel { Estado = Estados.Activo };

            if (id is not null)
            {
                var insumo = await _insumoRepository.GetByIdAsync(id.Value);

                if (insumo is null || insumo.Estado == Estados.Eliminado)
                    return NotFound();

                viewModel = new InsumoViewModel
                {
                    Id = insumo.Id,
                    Nombre = insumo.Nombre,
                    UnidadMedida = insumo.UnidadMedida,
                    StockActual = insumo.StockActual,
                    Estado = insumo.Estado,
                    CategoriaId = insumo.CategoriaId
                };
            }

            viewModel.Categorias = await ObtenerCategoriasSelectListAsync();
            return PartialView("_InsumoForm", viewModel);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al cargar el formulario de insumo (id: {Id})", id);
            return StatusCode(StatusCodes.Status500InternalServerError);
        }
    }

    // ---------- Crear ----------

    [HttpPost("crear")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(InsumoViewModel viewModel)
    {
        try
        {
            if (!await ValidarAsync(viewModel))
                return FormularioInvalido(viewModel);

            var insumo = new Insumo();
            Aplicar(insumo, viewModel);

            await _insumoRepository.AddAsync(insumo);
            await _insumoRepository.SaveChangesAsync();

            TempData["MensajeExito"] = $"El insumo '{insumo.Nombre}' se registró correctamente.";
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
    public async Task<IActionResult> Actualizar(InsumoViewModel viewModel)
    {
        try
        {
            if (!await ValidarAsync(viewModel))
                return FormularioInvalido(viewModel);

            var insumo = await _insumoRepository.GetByIdAsync(viewModel.Id);

            // Un insumo eliminado no se edita (evita "resucitarlo" por accidente).
            if (insumo is null || insumo.Estado == Estados.Eliminado)
                return NotFound();

            Aplicar(insumo, viewModel);
            await _insumoRepository.SaveChangesAsync();

            TempData["MensajeExito"] = $"Los datos del insumo '{insumo.Nombre}' se actualizaron correctamente.";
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
    public async Task<IActionResult> Eliminar(int id)
    {
        try
        {
            var insumo = id > 0 ? await _insumoRepository.GetByIdAsync(id) : null;

            if (insumo is null || insumo.Estado == Estados.Eliminado)
            {
                TempData["MensajeError"] = "Este insumo ya no está disponible o fue eliminado anteriormente.";
            }
            else
            {
                insumo.Estado = Estados.Eliminado;
                await _insumoRepository.SaveChangesAsync();

                TempData["MensajeExito"] = $"El insumo '{insumo.Nombre}' se eliminó correctamente.";
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar el insumo {Id}", id);
            TempData["MensajeError"] = "No se pudo eliminar el insumo en este momento. Inténtalo nuevamente más tarde.";
        }

        return RedirectToAction(nameof(Index));
    }

    // ---------- Helpers ----------

    // Copia los datos del formulario a la entidad (se usa en crear y actualizar).
    private static void Aplicar(Insumo insumo, InsumoViewModel viewModel)
    {
        insumo.Nombre = TextInfo.ToTitleCase(viewModel.Nombre.Trim().ToLowerInvariant());
        insumo.UnidadMedida = viewModel.UnidadMedida.Trim(); // sin cambiar mayúsculas: "L" (litro) y "l" no son lo mismo para todos
        insumo.StockActual = viewModel.StockActual;
        insumo.Estado = viewModel.Estado;
        insumo.CategoriaId = viewModel.CategoriaId;
    }

    // Además de las anotaciones del ViewModel, valida lo que un POST manipulado podría saltarse:
    // Deja la lista de categorías cargada en el ViewModel.
    private async Task<bool> ValidarAsync(InsumoViewModel viewModel)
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
    private IActionResult FormularioInvalido(InsumoViewModel viewModel)
    {
        viewModel.Categorias ??= [];
        Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
        return PartialView("_InsumoForm", viewModel);
    }

    private IActionResult FalloAlGuardar(Exception ex, InsumoViewModel viewModel)
    {
        _logger.LogError(ex, "Error al guardar el insumo {Id}", viewModel.Id);

        ModelState.AddModelError(string.Empty, ex switch
        {
            DbUpdateConcurrencyException => "Otra persona modificó este insumo mientras lo editabas. Cierra el formulario y vuelve a abrirlo.",
            DbUpdateException => "No se pudieron guardar los cambios del insumo. Revisa la información e inténtalo nuevamente.",
            _ => "No pudimos guardar los datos en este momento. Vuelve a intentarlo en unos minutos."
        });

        return FormularioInvalido(viewModel);
    }
}
