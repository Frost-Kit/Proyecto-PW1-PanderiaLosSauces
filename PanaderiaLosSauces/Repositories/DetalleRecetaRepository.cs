using PanaderiaLosSauces.Data;
using PanaderiaLosSauces.Models;
using PanaderiaLosSauces.Repositories.Interfaces;

namespace PanaderiaLosSauces.Repositories;

public class DetalleRecetaRepository(PanaderiaLosSaucesDbContext context) 
    : Repository<DetalleReceta>(context), IDetalleRecetaRepository
{
    
}
