using Hamlet_GarciaAP1_P1.DAL;
using Hamlet_GarciaAP1_P1.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Hamlet_GarciaAP1_P1.Services;

public class ViajesEspacialesServices
{

    private readonly IDbContextFactory<Contexto> _dbFactory;

    public async Task<List<ViajesEspaciales>> Listar(Expression<Func<ViajesEspaciales, bool>> criterio)
    {
        await using var contexto = await _dbFactory.CreateDbContextAsync();
        return await contexto.viajesEspaciales
            .Where(criterio)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<ViajesEspaciales?>Buscar(int Viajeid)
    {
       
    }

    public async Task Guardar(ViajesEspaciales viajesEspaciales)
    {
      
    }

    public async Task Eliminar(int id)
    {
       
    }
}

