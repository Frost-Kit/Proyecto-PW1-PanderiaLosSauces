using PanaderiaLosSauces.Models;

namespace PanaderiaLosSauces.Repositories.Interfaces;

public interface IPersonaRepository : IRepository<Persona>
{
    Task<IEnumerable<Persona>> GetTodasConCuentasAsync();
    Task<Persona?> GetPorDocumentoAsync(string documentoIdentidad);
    Task<IEnumerable<Persona>> BuscarPorNombreAsync(string termino);
}
