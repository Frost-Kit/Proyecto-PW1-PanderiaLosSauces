using System.Globalization;
using PanaderiaLosSauces.Models;
using PanaderiaLosSauces.Repositories.Interfaces;
using PanaderiaLosSauces.Services.Interfaces;
using PanaderiaLosSauces.ViewModels;

namespace PanaderiaLosSauces.Services;

public class CategoriaService(ICategoriaRepository repository) : ICategoriaService
{
    private static readonly TextInfo TextInfo = CultureInfo.InvariantCulture.TextInfo;

    public async Task<IEnumerable<CategoriaViewModel>> ListarAsync(string? buscar)
    {
        var categoriasFiltrados = await repository.ListarActivasAsync(buscar);
        
        return categoriasFiltrados.Select(Mapear);
    }

    public async Task<CategoriaViewModel?> ObtenerAsync(int id)
    {
        if (id <= 0) return null;

        var categoria = await repository.GetByIdAsync(id);
        if (categoria is null || categoria.Estado == Estados.Eliminado) return null;

        return Mapear(categoria);
    }

    public async Task<OperacionViewModel> CrearAsync(CategoriaViewModel viewModel)
    {
        if (!Estados.Editables.Contains(viewModel.Estado))
            return Fallo("Selecciona un estado válido.");

        var categoria = new Categoria();
        Aplicar(categoria, viewModel);

        await repository.AddAsync(categoria);
        await repository.SaveChangesAsync();

        return Exito($"La categoría '{categoria.Nombre}' se registró correctamente.");
    }

    public async Task<OperacionViewModel> ActualizarAsync(CategoriaViewModel viewModel)
    {
        if (!Estados.Editables.Contains(viewModel.Estado))
            return Fallo("Selecciona un estado válido.");

        var categoria = await repository.GetByIdAsync(viewModel.Id);
        if (categoria is null || categoria.Estado == Estados.Eliminado)
            return Fallo("La categoría ya no está disponible o fue eliminada.");

        Aplicar(categoria, viewModel);
        await repository.SaveChangesAsync();

        return Exito($"Los datos de la categoría '{categoria.Nombre}' se actualizaron correctamente.");
    }

    public async Task<OperacionViewModel> EliminarAsync(int id)
    {
        var categoria = id > 0 ? await repository.GetByIdAsync(id) : null;
        if (categoria is null || categoria.Estado == Estados.Eliminado)
            return Fallo("Esta categoría ya no está disponible o fue eliminada anteriormente.");

        categoria.Estado = Estados.Eliminado;
        await repository.SaveChangesAsync();

        return Exito($"La categoría '{categoria.Nombre}' se eliminó correctamente.");
    }

    private static CategoriaViewModel Mapear(Categoria c) => new()
    {
        Id = c.Id, Nombre = c.Nombre, Descripcion = c.Descripcion, Estado = c.Estado
    };

    private static void Aplicar(Categoria c, CategoriaViewModel vm)
    {
        c.Nombre = TextInfo.ToTitleCase(vm.Nombre.Trim().ToLowerInvariant());
        c.Descripcion = string.IsNullOrWhiteSpace(vm.Descripcion) ? null : vm.Descripcion.Trim();
        c.Estado = vm.Estado;
    }

    private static OperacionViewModel Exito(string mensaje) => new() { Exito = true, Mensaje = mensaje };
    private static OperacionViewModel Fallo(string mensaje) => new() { Exito = false, Mensaje = mensaje };
}
