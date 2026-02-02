
using System.ComponentModel.DataAnnotations;
namespace Hamlet_GarciaAP1_P1.Models;

public class ViajesEspaciales
{
    [Key]
    [Required(ErrorMessage = "Este Campo Es Requerido")]
    public int ViajeId { get; set; }
    [Required(ErrorMessage = "Este Campo Es Requerido")] 
    public string Fecha {  get; set; }
    [Required(ErrorMessage = "Este Campo Es Requerido")]
    public string Descripcion { get; set; }

    [Required(ErrorMessage = "Este Campo Es Requerido")]
    public int Costo { get; set; }

    public int MyProperty { get; set; }
}
