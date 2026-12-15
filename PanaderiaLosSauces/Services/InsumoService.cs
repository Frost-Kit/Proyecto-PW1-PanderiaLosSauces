using System.Globalization;
using Microsoft.AspNetCore.Mvc.Rendering;
using PanaderiaLosSauces.Models;
using PanaderiaLosSauces.Repositories.Interfaces;
using PanaderiaLosSauces.Services.Interfaces;
using PanaderiaLosSauces.ViewModels;

namespace PanaderiaLosSauces.Services;

public class InsumoService(IInsumoRepository insumoRepository, ICategoriaRepository categoriaRepository)
    : IInsumoService
{
    private static readonly TextInfo TextInfo = CultureInfo.InvariantCulture.TextInfo;

    public async Task<IEnumerable<InsumoViewModel>> ListarAsync(string? buscar)
    {
        var insumoFiltrados = await insumoRepository.ListarActivosAsync(buscar);
        
        return insumoFiltrados.Select(i => new InsumoViewModel
        {
            Id = i.Id,
            Nombre = i.Nombre,
            StockActual =  i.StockActual,
            UnidadMedida =  i.UnidadMedida,
            NombreCategoria =  i.Categoria.Nombre,
            Estado = i.Estado
        });
    }

    public async Task<InsumoViewModel> ObtenerFormularioAsync(int? id)
    {
        var vm = new InsumoViewModel { Estado = Estados.Activo };

        if (id is > 0)
        {
            var insumo = await insumoRepository.GetByIdAsync(id.Value);
            if (insumo is not null && insumo.Estado != Estados.Eliminado)
                vm = Mapear(insumo);
            else
                vm.Id = id.Value; // el controlador puede detectar que no existe mediante ObtenerAsync si se requiere
        }

        vm.Categorias = await ObtenerCategoriasAsync();
        return vm;
    }

    public async Task<OperacionViewModel> CrearAsync(InsumoViewModel vm)
    {
        if (!Estados.Editables.Contains(vm.Estado))
            return Fallo("Selecciona un estado válido.");

        if (!await CategoriaValidaAsync(vm.CategoriaId))
            return Fallo("Selecciona una categoría activa válida.");

        var insumo = new Insumo();
        Aplicar(insumo, vm);
        await insumoRepository.AddAsync(insumo);
        await insumoRepository.SaveChangesAsync();

        return Exito($"El insumo '{insumo.Nombre}' se registró correctamente.");
    }

    public async Task<OperacionViewModel> ActualizarAsync(InsumoViewModel vm)
    {
        if (!Estados.Editables.Contains(vm.Estado))
            return Fallo("Selecciona un estado válido.");

        var insumo = await insumoRepository.GetByIdAsync(vm.Id);
        if (insumo is null || insumo.Estado == Estados.Eliminado)
            return Fallo("El insumo ya no está disponible o fue eliminado.");

        if (!await CategoriaValidaAsync(vm.CategoriaId))
            return Fallo("Selecciona una categoría activa válida.");

        Aplicar(insumo, vm);
        await insumoRepository.SaveChangesAsync();

        return Exito($"Los datos del insumo '{insumo.Nombre}' se actualizaron correctamente.");
    }

    public async Task<OperacionViewModel> EliminarAsync(int id)
    {
        var insumo = id > 0 ? await insumoRepository.GetByIdAsync(id) : null;
        if (insumo is null || insumo.Estado == Estados.Eliminado)
            return Fallo("Este insumo ya no está disponible o fue eliminado anteriormente.");

        insumo.Estado = Estados.Eliminado;
        await insumoRepository.SaveChangesAsync();

        return Exito($"El insumo '{insumo.Nombre}' se eliminó correctamente.");
    }

    private async Task<bool> CategoriaValidaAsync(int id)
    {
        if (id <= 0) return false;
        var categoria = await categoriaRepository.GetByIdAsync(id);
        return categoria is not null && categoria.Estado == Estados.Activo;
    }

    private async Task<IEnumerable<SelectListItem>> ObtenerCategoriasAsync()
    {
        var categorias = await categoriaRepository.GetAllAsync();
        return categorias
            .Where(c => c.Estado == Estados.Activo)
            .OrderBy(c => c.Nombre)
            .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Nombre })
            .ToList();
    }

    private static InsumoViewModel Mapear(Insumo i) => new()
    {
        Id = i.Id, Nombre = i.Nombre, UnidadMedida = i.UnidadMedida,
        StockActual = i.StockActual, Estado = i.Estado, CategoriaId = i.CategoriaId,
        NombreCategoria = i.Categoria?.Nombre ?? string.Empty
    };

    private static void Aplicar(Insumo i, InsumoViewModel vm)
    {
        i.Nombre = TextInfo.ToTitleCase(vm.Nombre.Trim().ToLowerInvariant());
        i.UnidadMedida = vm.UnidadMedida.Trim();
        i.StockActual = vm.StockActual;
        i.Estado = vm.Estado;
        i.CategoriaId = vm.CategoriaId;
    }

    private static OperacionViewModel Exito(string m) => new() { Exito = true, Mensaje = m };
    private static OperacionViewModel Fallo(string m) => new() { Exito = false, Mensaje = m };
}
