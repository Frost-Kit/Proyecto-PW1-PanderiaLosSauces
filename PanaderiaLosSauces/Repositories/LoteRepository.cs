using PanaderiaLosSauces.Data;
using PanaderiaLosSauces.Models;
using PanaderiaLosSauces.Repositories.Interfaces;

namespace PanaderiaLosSauces.Repositories;

public class LoteRepository(PanaderiaLosSaucesDbContext context) 
    : Repository<Lote>(context), ILoteRepository
{
    
}
