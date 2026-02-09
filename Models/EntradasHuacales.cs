
using System.ComponentModel.DataAnnotations;
namespace Hamlet_GarciaAP1_P1.Models;

public class EntradasHuacales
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
    
}
