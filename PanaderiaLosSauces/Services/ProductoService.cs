using System.Globalization;
using Microsoft.AspNetCore.Mvc.Rendering;
using PanaderiaLosSauces.Models;
using PanaderiaLosSauces.Repositories.Interfaces;
using PanaderiaLosSauces.Services.Interfaces;
using PanaderiaLosSauces.ViewModels;

namespace PanaderiaLosSauces.Services;

public class ProductoService(IProductoRepository productoRepository, ICategoriaRepository categoriaRepository)
    : IProductoService
{
    private static readonly TextInfo TextInfo = CultureInfo.InvariantCulture.TextInfo;

    public async Task<IEnumerable<ProductoViewModel>> ListarAsync(string? buscar)
    {
        var productos = await productoRepository.ListarActivosAsync(buscar);
        return [.. productos.Select(c => Mapear(c, 'L')) ];
    }

    public async Task<ProductoViewModel> ObtenerFormularioAsync(int? id)
    {
        var vm = new ProductoViewModel { Estado = Estados.Activo };

        if (id is > 0)
        {
            var producto = await productoRepository.GetByIdAsync(id.Value);
            if (producto is not null && producto.Estado != Estados.Eliminado)
                vm = Mapear(producto,'C');
            else
                vm.Id = id.Value;
        }

        vm.Categorias = await ObtenerCategoriasAsync();
        return vm;
    }

    public async Task<OperacionViewModel> CrearAsync(ProductoViewModel vm)
    {
        if (!Estados.Editables.Contains(vm.Estado))
            return Fallo("Selecciona un estado válido.");

        if (!await CategoriaValidaAsync(vm.CategoriaId))
            return Fallo("Selecciona una categoría activa válida.");

        if(vm.PrecioVenta < 0 && vm.PrecioVenta > int.MaxValue)
            return Fallo("Precio fuera de rango");

        var producto = new Producto();
        Aplicar(producto, vm);
        await productoRepository.AddAsync(producto);
        await productoRepository.SaveChangesAsync();

        return Exito($"El producto '{producto.Nombre}' se registró correctamente.");
    }

    public async Task<OperacionViewModel> ActualizarAsync(ProductoViewModel vm)
    {
        if (!Estados.Editables.Contains(vm.Estado))
            return Fallo("Selecciona un estado válido.");

        var producto = await productoRepository.GetByIdAsync(vm.Id);
        if (producto is null || producto.Estado == Estados.Eliminado)
            return Fallo("El producto ya no está disponible o fue eliminado.");

        if (!await CategoriaValidaAsync(vm.CategoriaId))
            return Fallo("Selecciona una categoría activa válida.");

        Aplicar(producto, vm);
        await productoRepository.SaveChangesAsync();

        return Exito($"Los datos del producto '{producto.Nombre}' se actualizaron correctamente.");
    }

    public async Task<OperacionViewModel> EliminarAsync(int id)
    {
        var producto = id > 0 ? await productoRepository.GetByIdAsync(id) : null;
        if (producto is null || producto.Estado == Estados.Eliminado)
            return Fallo("Este producto ya no está disponible o fue eliminado anteriormente.");

        producto.Estado = Estados.Eliminado;
        await productoRepository.SaveChangesAsync();

        return Exito($"El producto '{producto.Nombre}' se eliminó correctamente.");
    }

    private async Task<bool> CategoriaValidaAsync(int id)
    {
        if (id <= 0) return false;
        var categoria = await categoriaRepository.GetByIdAsync(id);
        return categoria is not null && categoria.Estado == Estados.Activo;
    }

    private async Task<IEnumerable<SelectListItem>> ObtenerCategoriasAsync()
    {
        var categorias = await categoriaRepository.GetAllAsync();
        return categorias.Where(c => c.Estado == Estados.Activo)
            .OrderBy(c => c.Nombre)
            .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Nombre })
            .ToList();
    }

    private static ProductoViewModel Mapear(Producto p, char paQue) => paQue switch
    {
        'L' => new ProductoViewModel
        {
            Id = p.Id, Nombre = p.Nombre, Descripcion = p.Descripcion,
            PrecioVenta = p.PrecioVenta, StockActual = p.StockActual,
            Estado = p.Estado, CategoriaId = 0,
            NombreCategoria = p.Categoria?.Nombre ?? string.Empty
        },
        'C' => new ProductoViewModel
        {
            Id = p.Id, Nombre = p.Nombre, Descripcion = p.Descripcion,
            PrecioVenta = p.PrecioVenta, StockActual = p.StockActual,
            Estado = p.Estado, CategoriaId = p.CategoriaId,
            NombreCategoria = p.Categoria?.Nombre ?? string.Empty
        },
        _ => new ProductoViewModel()
    };

    private static void Aplicar(Producto p, ProductoViewModel vm)
    {
        p.Nombre = TextInfo.ToTitleCase(vm.Nombre.Trim().ToLowerInvariant());
        p.Descripcion = string.IsNullOrWhiteSpace(vm.Descripcion) ? null : vm.Descripcion.Trim();
        p.PrecioVenta = vm.PrecioVenta;
        p.StockActual = vm.StockActual;
        p.Estado = vm.Estado;
        p.CategoriaId = vm.CategoriaId;
    }

    private static OperacionViewModel Exito(string m) => new() { Exito = true, Mensaje = m };
    private static OperacionViewModel Fallo(string m) => new() { Exito = false, Mensaje = m };
}
