using PanaderiaLosSauces.ViewModels;

namespace PanaderiaLosSauces.Services.Interfaces;

public interface IProductoService
{
    Task<IEnumerable<ProductoViewModel>> ListarAsync(string? buscar);
    Task<ProductoViewModel> ObtenerFormularioAsync(int? id);
    Task<OperacionViewModel> CrearAsync(ProductoViewModel viewModel);
    Task<OperacionViewModel> ActualizarAsync(ProductoViewModel viewModel);
    Task<OperacionViewModel> EliminarAsync(int id);
}
