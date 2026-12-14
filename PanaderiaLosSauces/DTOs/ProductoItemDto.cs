namespace PanaderiaLosSauces.DTOs;

public record ProductoItemDto(
    int? Id,
    string Nombre,
    string? Descripcion,
    decimal? PrecioVenta,
    int? StockActual,
    int Estado,
    int CategoriaId
);