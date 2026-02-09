using System.ComponentModel.DataAnnotations;
namespace Hamlet_GarciaAP1_P1.Models;

public class EntradasHuacales
{
    [Key]
    [Required(ErrorMessage = "Este Campo Es Requerido")]
    public int IdEntrada { get; set; }
    [Required(ErrorMessage = "Este Campo Es Requerido")] 
    public string Fecha {  get; set; }
    [Required(ErrorMessage = "Este Campo Es Requerido")]
    public string NombreCliente { get; set; }

    [Required(ErrorMessage = "Este Campo Es Requerido")]
    public int Cantidad { get; set; }

    [Required(ErrorMessage = "Este Campo Es Requerido")]
    public int precio { get; set; }

    


}
