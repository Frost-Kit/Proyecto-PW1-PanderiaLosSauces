using PanaderiaLosSauces.ViewModels;

namespace PanaderiaLosSauces.Services.Interfaces;

public interface IGestionCuentaService
{
    Task<IEnumerable<CuentaListadoViewModel>> ListarAsync();
    Task CargarListasAsync(CuentaViewModel model);
    Task<OperacionViewModel> CrearCuentaAsync(CuentaViewModel model);
    Task<OperacionViewModel> IniciarSesionAsync(LoginViewModel model);
}