using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace PanaderiaLosSauces.ViewModels;

public class VentaViewModel
{
    [Display(Name = "Cliente")]
    [Range(1, int.MaxValue)]
    public int ClienteId { get; set; }

    [Display(Name = "Personal")]
    [Range(1, int.MaxValue)]
    public int PersonalId { get; set; }

    [Range(1, 5)]
    public byte Estado { get; set; } = 1;

    public IEnumerable<SelectListItem> Clientes { get; set; }
        = new List<SelectListItem>();

    public IEnumerable<SelectListItem> Personales { get; set; }
        = new List<SelectListItem>();
}