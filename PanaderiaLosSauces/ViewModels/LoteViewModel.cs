using System.ComponentModel.DataAnnotations;

namespace PanaderiaLosSauces.ViewModels;

public class LoteViewModel : IValidatableObject
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El código del lote es obligatorio.")]
    [StringLength(20, MinimumLength = 3, ErrorMessage = "El código debe tener entre 3 y 20 caracteres.")]
    [Display(Name = "Código del lote")]
    public string CodigoLote { get; set; } = string.Empty;

    [Required(ErrorMessage = "Selecciona el tipo de lote.")]
    [RegularExpression("^(Producto|Insumo)$", ErrorMessage = "Selecciona un tipo de lote válido.")]
    [Display(Name = "Tipo de lote")]
    public string TipoLote { get; set; } = string.Empty;

    [Required(ErrorMessage = "La fecha de producción es obligatoria.")]
    [Display(Name = "Fecha de producción")]
    public DateTime? FechaProduccion { get; set; }

    [Required(ErrorMessage = "La fecha de vencimiento es obligatoria.")]
    [Display(Name = "Fecha de vencimiento")]
    public DateTime? FechaVencimiento { get; set; }

    [Required(ErrorMessage = "La cantidad inicial es obligatoria.")]
    [Range(typeof(decimal), "0.01", "999999999.99", ParseLimitsInInvariantCulture = true, ErrorMessage = "La cantidad inicial debe ser mayor que 0.")]
    [Display(Name = "Cantidad inicial")]
    public decimal? CantidadInicial { get; set; }

    [Required(ErrorMessage = "La cantidad actual es obligatoria.")]
    [Range(typeof(decimal), "0", "999999999.99", ParseLimitsInInvariantCulture = true, ErrorMessage = "La cantidad actual no puede ser negativa.")]
    [Display(Name = "Cantidad actual")]
    public decimal? CantidadActual { get; set; }

    [Required(ErrorMessage = "El costo unitario es obligatorio.")]
    [Range(typeof(decimal), "0.01", "999999999.99", ParseLimitsInInvariantCulture = true, ErrorMessage = "El costo unitario debe ser mayor que 0.")]
    [Display(Name = "Costo unitario")]
    public decimal? CostoUnitario { get; set; }

    [Required(ErrorMessage = "El estado es obligatorio.")]
    [Range(1, 4, ErrorMessage = "Selecciona un estado válido.")]
    public byte Estado { get; set; } = 1;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (FechaProduccion is not null && FechaVencimiento is not null &&
            FechaVencimiento < FechaProduccion)
        {
            yield return new ValidationResult(
                "La fecha de vencimiento no puede ser anterior a la fecha de producción.",
                [nameof(FechaVencimiento)]);
        }

        if (CantidadActual is not null && CantidadInicial is not null &&
            CantidadActual > CantidadInicial)
        {
            yield return new ValidationResult(
                "La cantidad actual no puede superar la cantidad inicial.",
                [nameof(CantidadActual)]);
        }
    }
}
