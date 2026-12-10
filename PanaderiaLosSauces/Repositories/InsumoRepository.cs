using Microsoft.EntityFrameworkCore;
using PanaderiaLosSauces.Data;
using PanaderiaLosSauces.Repositories.Interfaces;
using PanaderiaLosSauces.Models;

namespace PanaderiaLosSauces.Repositories;

public class InsumoRepository(PanaderiaLosSaucesDbContext context) 
    : Repository<Insumo>(context), IInsumoRepository
{
    
}