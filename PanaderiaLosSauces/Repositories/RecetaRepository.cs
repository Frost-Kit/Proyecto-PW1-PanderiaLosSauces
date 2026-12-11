using PanaderiaLosSauces.Data;
using PanaderiaLosSauces.Models;
using PanaderiaLosSauces.Repositories.Interfaces;

namespace PanaderiaLosSauces.Repositories;

public class RecetaRepository(PanaderiaLosSaucesDbContext context)
    : Repository<Receta>(context), IRecetaRepository
{
    
}
