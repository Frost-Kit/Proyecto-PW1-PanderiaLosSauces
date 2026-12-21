namespace PanaderiaLosSauces.ViewModels;

public class ReporteVentaFilaDto
{
    public int Id { get; set; }
    public DateTime Fecha { get; set; }
    public string Cliente { get; set; } = string.Empty;
    public string Personal { get; set; } = string.Empty;
    public int CantidadProductos { get; set; }
    public string ResumenProductos { get; set; } = string.Empty;
    public decimal Total { get; set; }
}

public class ReporteCompraInsumoFilaDto
{
    public int CompraId { get; set; }
    public DateTime Fecha { get; set; }
    public string Proveedor { get; set; } = string.Empty;
    public string Personal { get; set; } = string.Empty;
    public string Insumo { get; set; } = string.Empty;
    public string UnidadMedida { get; set; } = string.Empty;
    public decimal Cantidad { get; set; }
    public decimal CostoUnitario { get; set; }
    public decimal Subtotal { get; set; }
}

public class PuntoGraficoDto
{
    public string Etiqueta { get; set; } = string.Empty;
    public decimal Valor { get; set; }
}

public class ComparativaFechaDto
{
    public string Fecha { get; set; } = string.Empty;
    public decimal Ventas { get; set; }
    public decimal Compras { get; set; }
}

public class DashboardResumenDto
{
    public decimal TotalVentas { get; set; }
    public int CantidadVentas { get; set; }
    public decimal TotalCompras { get; set; }
    public int CantidadCompras { get; set; }
    public decimal BalanceNeto { get; set; }
    public List<PuntoGraficoDto> VentasPorProducto { get; set; } = [];
    public List<PuntoGraficoDto> ComprasPorProveedor { get; set; } = [];
    public List<ComparativaFechaDto> ComparativaPorFecha { get; set; } = [];
}