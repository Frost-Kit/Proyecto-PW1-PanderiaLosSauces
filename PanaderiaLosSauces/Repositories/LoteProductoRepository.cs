using PanaderiaLosSauces.Data;
using PanaderiaLosSauces.Models;
using PanaderiaLosSauces.Repositories.Interfaces;

namespace PanaderiaLosSauces.Repositories;

public class LoteProductoRepository(PanaderiaLosSaucesDbContext context)
    : Repository<LoteProducto>(context), ILoteProductoRepository
{
    
}
