using PanaderiaLosSauces.Models;

namespace PanaderiaLosSauces.Repositories.Interfaces;

public interface ICuenta : IRepository<Cuenta>
{
    Task<Cuenta?> GetPorUsuarioAsync(string nombreUsuario);
    Task<Cuenta?> GetConPersonalYRolAsync(int id);
}