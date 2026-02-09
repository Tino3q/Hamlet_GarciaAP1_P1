using Hamlet_GarciaAP1_P1.DAL;
using Hamlet_GarciaAP1_P1.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Hamlet_GarciaAP1_P1.Services;

public class ViajesEspacialesServices
{

    private readonly Contexto _contexto;

    public ViajesEspacialesServices(Contexto contexto)
    {
        _contexto= contexto;
    }

    public async Task<EntradasHuacales?>Buscar(int id)
    {
    }

    public async Task Guardar(EntradasHuacales viajesEspaciales)
    {
      
    }

    public async Task Eliminar(int id)
    {

       
    }
    public async Task<List<EntradasHuacales>> Listar(Expression<Func<EntradasHuacales, bool>> criterio)
    {
        return await _contexto.viajesEspaciales
            .Where(criterio)
            .AsNoTracking()
            .ToListAsync();
    }

}

