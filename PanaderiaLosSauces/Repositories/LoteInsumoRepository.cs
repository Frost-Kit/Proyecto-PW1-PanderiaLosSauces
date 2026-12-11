using PanaderiaLosSauces.Data;
using PanaderiaLosSauces.Models;
using PanaderiaLosSauces.Repositories.Interfaces;

namespace PanaderiaLosSauces.Repositories;

public class LoteInsumoRepository(PanaderiaLosSaucesDbContext context)
    : Repository<LoteInsumo>(context), ILoteInsumoRepository
{
    
}
