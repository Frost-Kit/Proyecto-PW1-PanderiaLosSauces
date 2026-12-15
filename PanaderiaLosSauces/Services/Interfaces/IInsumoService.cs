using PanaderiaLosSauces.ViewModels;

namespace PanaderiaLosSauces.Services.Interfaces;

public interface IInsumoService
{
    Task<IEnumerable<InsumoViewModel>> ListarAsync(string? buscar);
    Task<InsumoViewModel> ObtenerFormularioAsync(int? id);
    Task<OperacionViewModel> CrearAsync(InsumoViewModel viewModel);
    Task<OperacionViewModel> ActualizarAsync(InsumoViewModel viewModel);
    Task<OperacionViewModel> EliminarAsync(int id);
}
