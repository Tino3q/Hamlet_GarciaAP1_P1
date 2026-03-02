using Hamlet_GarciaAP1_P1.Models;
using Microsoft.EntityFrameworkCore;

namespace Hamlet_GarciaAP1_P1.DAL;

public class Contexto : DbContext
{
    public Contexto(DbContextOptions<Contexto> options) : base(options) { }

    public virtual DbSet<TiposHuacales> TiposHuacales { get; set; }
    public virtual DbSet<EntradasHuacales> EntradasHuacales { get; set; }
    public virtual DbSet<EntradasHuacalesDetalle> EntradasHuacalesDetalle { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TiposHuacales>().HasData(
            new List<TiposHuacales>()
            {
                new() { TipoId = 1, Descripcion = "Rojos", Existencia = 0 },
                new() { TipoId = 2, Descripcion = "Verdes", Existencia = 0 }
            }
        );
        base.OnModelCreating(modelBuilder);
    }
}