using Hamlet_GarciaAP1_P1.Models;
using Microsoft.EntityFrameworkCore;
namespace Hamlet_GarciaAP1_P1.DAL;


public class Contexto : DbContext
{
  public Contexto(DbContextOptions<Contexto> options) : base(options) { }

    public DbSet <ViajesEspaciales> viajesEspaciales { get; set; }
}
