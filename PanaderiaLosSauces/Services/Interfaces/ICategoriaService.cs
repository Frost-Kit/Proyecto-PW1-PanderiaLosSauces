using PanaderiaLosSauces.ViewModels;

namespace PanaderiaLosSauces.Services.Interfaces;

public interface ICategoriaService
{
    Task<IEnumerable<CategoriaViewModel>> ListarAsync(string? buscar);
    Task<CategoriaViewModel?> ObtenerAsync(int id);
    Task<OperacionViewModel> CrearAsync(CategoriaViewModel viewModel);
    Task<OperacionViewModel> ActualizarAsync(CategoriaViewModel viewModel);
    Task<OperacionViewModel> EliminarAsync(int id);
}
