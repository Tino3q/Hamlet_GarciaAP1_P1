using Hamlet_GarciaAP1_P1.DAL;
using Hamlet_GarciaAP1_P1.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Hamlet_GarciaAP1_P1.Services;

public class EntradaHuacalesServices
{

    private readonly Contexto _contexto;

    public EntradaHuacalesServices(Contexto contexto)
    {
        _contexto= contexto;
    }

    

    public async Task Guardar(EntradasHuacales entradaHuacales)
    {
      
    }

    public async Task Eliminar(int id)
    {

       
    }
    public async Task<List<EntradasHuacales>> Listar(Expression<Func<EntradasHuacales, bool>> criterio)
    {
        return await _contexto.entradasHuacales
            .Where(criterio)
            .AsNoTracking()
            .ToListAsync();
    }

}

