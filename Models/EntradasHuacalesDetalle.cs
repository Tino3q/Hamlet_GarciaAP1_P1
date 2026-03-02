using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hamlet_GarciaAP1_P1.Models;

public partial class EntradasHuacalesDetalle
{
    [Key]
    public int DetalleId { get; set; }

    public int EntradaId { get; set; }

    public int TipoId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor a 0")]
    public int Cantidad { get; set; }

    [Range(1, double.MaxValue, ErrorMessage = "El precio debe ser mayor a 0")]
    public double Precio { get; set; }

    [ForeignKey("EntradaId")]
    [InverseProperty("EntradasHuacalesDetalle")]
    public virtual EntradasHuacales Entrada { get; set; } = null!;

    [ForeignKey("TipoId")]
    public virtual TiposHuacales TipoHuacal { get; set; } = null!;
}