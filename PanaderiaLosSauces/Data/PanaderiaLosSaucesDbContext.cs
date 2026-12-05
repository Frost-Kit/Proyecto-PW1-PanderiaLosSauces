using Microsoft.EntityFrameworkCore;

namespace PanaderiaLosSauces.Data;

public class PanaderiaLosSaucesDbContext(DbContextOptions<PanaderiaLosSaucesDbContext> options) : DbContext(options)
{
    /* Aqui van los DbSet s de nuestros Models
        Ejemplo: DbSet<Categoria> Categorias { get; set; }
    */ 
    
    /* Si necesitamos exactitud en lo que se guardara en la DB,
        sobreescribimos el metodo OnModelCreate(), ya veremos
    */
    
}