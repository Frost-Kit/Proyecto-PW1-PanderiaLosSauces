using PanaderiaLosSauces.Models;

namespace PanaderiaLosSauces.Repositories.Interfaces;

public interface IPersona : IRepository<Persona>
{
    Task<Persona?> GetPorCiNitAsync(string ciNit);
    //Para que se busque por documento de identidad
    Task<IEnumerable<Persona>> BuscarPorNombreAsync(string termino);
}