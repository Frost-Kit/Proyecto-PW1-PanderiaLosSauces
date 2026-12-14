namespace PanaderiaLosSauces.DTOs;

public record CategoriaItemDto(
    int? Id,
    string Nombre,
    string? Descripcion,
    int Estado
);