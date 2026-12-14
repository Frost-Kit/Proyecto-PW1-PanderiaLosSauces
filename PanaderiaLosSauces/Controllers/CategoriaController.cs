using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using PanaderiaLosSauces.DTOs;
using PanaderiaLosSauces.Models;
using PanaderiaLosSauces.Repositories.Interfaces;
using PanaderiaLosSauces.ViewModels;

namespace PanaderiaLosSauces.Controllers;

[Route("categorias")]
public class CategoriaController : Controller
{
    private static readonly TextInfo TextInfo = CultureInfo.InvariantCulture.TextInfo;

    private readonly ICategoriaRepository _categoriaRepository;
    private readonly ILogger<CategoriaController> _logger;

    public CategoriaController(ICategoriaRepository categoriaRepository, ILogger<CategoriaController> logger)
    {
        _categoriaRepository = categoriaRepository;
        _logger = logger;
    }

    // ---------- Listado ----------

    [HttpGet("")]
    [HttpGet("index")]
    public async Task<IActionResult> Index(string? buscar)
    {
        IEnumerable<CategoriaItemDto> categorias = [];

        try
        {
            categorias = await _categoriaRepository.GetCategoriasActivasAsync(buscar);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al listar las categorías (buscar: {Buscar})", buscar);

            TempData["MensajeError"] = ex.GetBaseException() is NpgsqlException or TimeoutException
                ? "El sistema no está disponible en este momento para mostrar las categorías. Intenta nuevamente en unos minutos o avisa al encargado."
                : "No pudimos cargar la lista de categorías en este momento. Intenta actualizar la página o vuelve a intentarlo más tarde.";
        }

        ViewData["CurrentFilter"] = buscar;
        return View(categorias);
    }

    // ---------- Formulario (modal) ----------

    // GET categorias/formulario        -> formulario vacío (crear)
    // GET categorias/formulario?id=7   -> formulario con los datos de la categoría (editar)
    [HttpGet("formulario")]
    public async Task<IActionResult> Formulario(int? id)
    {
        try
        {
            if (id is null)
                return PartialView("_CategoriaForm", new CategoriaViewModel { Estado = Estados.Activo });

            var categoria = await _categoriaRepository.GetByIdAsync(id.Value);

            if (categoria is null || categoria.Estado == Estados.Eliminado)
                return NotFound();

            return PartialView("_CategoriaForm", new CategoriaViewModel
            {
                Id = categoria.Id,
                Nombre = categoria.Nombre,
                Descripcion = categoria.Descripcion,
                Estado = categoria.Estado
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al cargar el formulario de categoría (id: {Id})", id);
            return StatusCode(StatusCodes.Status500InternalServerError);
        }
    }

    // ---------- Crear ----------

    [HttpPost("crear")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(CategoriaViewModel viewModel)
    {
        try
        {
            if (!Validar(viewModel))
                return FormularioInvalido(viewModel);

            var categoria = new Categoria();
            Aplicar(categoria, viewModel);

            await _categoriaRepository.AddAsync(categoria);
            await _categoriaRepository.SaveChangesAsync();

            TempData["MensajeExito"] = $"La categoría '{categoria.Nombre}' se registró correctamente.";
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
    public async Task<IActionResult> Actualizar(CategoriaViewModel viewModel)
    {
        try
        {
            if (!Validar(viewModel))
                return FormularioInvalido(viewModel);

            var categoria = await _categoriaRepository.GetByIdAsync(viewModel.Id);

            // Una categoría eliminada no se edita (evita "resucitarla" por accidente).
            if (categoria is null || categoria.Estado == Estados.Eliminado)
                return NotFound();

            Aplicar(categoria, viewModel);
            await _categoriaRepository.SaveChangesAsync();

            TempData["MensajeExito"] = $"Los datos de la categoría '{categoria.Nombre}' se actualizaron correctamente.";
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
            var categoria = id > 0 ? await _categoriaRepository.GetByIdAsync(id) : null;

            if (categoria is null || categoria.Estado == Estados.Eliminado)
            {
                TempData["MensajeError"] = "Esta categoría ya no está disponible o fue eliminada anteriormente.";
            }
            else
            {
                categoria.Estado = Estados.Eliminado;
                await _categoriaRepository.SaveChangesAsync();

                TempData["MensajeExito"] = $"La categoría '{categoria.Nombre}' se eliminó correctamente.";
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar la categoría {Id}", id);
            TempData["MensajeError"] = "No se pudo eliminar la categoría en este momento. Inténtalo nuevamente más tarde.";
        }

        return RedirectToAction(nameof(Index), new { buscar });
    }

    // ---------- Helpers ----------

    // Copia los datos del formulario a la entidad (se usa en crear y actualizar).
    private static void Aplicar(Categoria categoria, CategoriaViewModel viewModel)
    {
        categoria.Nombre = TextInfo.ToTitleCase(viewModel.Nombre.Trim().ToLowerInvariant());
        categoria.Descripcion = string.IsNullOrWhiteSpace(viewModel.Descripcion) ? null : viewModel.Descripcion.Trim();
        categoria.Estado = viewModel.Estado;
    }

    // Además de las anotaciones del ViewModel, valida lo que un POST manipulado podría saltarse.
    private bool Validar(CategoriaViewModel viewModel)
    {
        if (!Estados.Editables.Contains(viewModel.Estado))
            ModelState.AddModelError(nameof(viewModel.Estado), "Selecciona un estado válido.");

        return ModelState.IsValid;
    }

    // Devuelve el formulario con los errores (HTTP 422) para que el JS lo vuelva a pintar en el modal.
    private IActionResult FormularioInvalido(CategoriaViewModel viewModel)
    {
        Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
        return PartialView("_CategoriaForm", viewModel);
    }

    private IActionResult FalloAlGuardar(Exception ex, CategoriaViewModel viewModel)
    {
        _logger.LogError(ex, "Error al guardar la categoría {Id}", viewModel.Id);

        ModelState.AddModelError(string.Empty, ex switch
        {
            DbUpdateConcurrencyException => "Otra persona modificó esta categoría mientras la editabas. Cierra el formulario y vuelve a abrirlo.",
            DbUpdateException => "No se pudieron guardar los cambios de la categoría. Revisa la información e inténtalo nuevamente.",
            _ => "No pudimos guardar los datos en este momento. Vuelve a intentarlo en unos minutos."
        });

        return FormularioInvalido(viewModel);
    }
}
