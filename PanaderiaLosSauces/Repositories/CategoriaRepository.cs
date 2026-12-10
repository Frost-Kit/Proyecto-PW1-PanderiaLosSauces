using Microsoft.EntityFrameworkCore;
using PanaderiaLosSauces.Data;
using PanaderiaLosSauces.Repositories.Interfaces;
using PanaderiaLosSauces.Models;

namespace PanaderiaLosSauces.Repositories;

public class CategoriaRepository(PanaderiaLosSaucesDbContext context) 
    : Repository<Categoria>(context), ICategoriaRepository
{
    
}