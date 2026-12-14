using PanaderiaLosSauces.DTOs;
using PanaderiaLosSauces.Models;

namespace PanaderiaLosSauces.Repositories.Interfaces;

public interface ICategoriaRepository : IRepository<Categoria>
{
    Task<IEnumerable<CategoriaItemDto>> GetCategoriasActivasAsync(string? buscar);
}