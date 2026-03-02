using Hamlet_GarciaAP1_P1.DAL;
using Hamlet_GarciaAP1_P1.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Hamlet_GarciaAP1_P1.Services;

public class EntradasHuacalesService(IDbContextFactory<Contexto> DbFactory)
{
    private async Task<bool> Existe(int entradaId)
    {
        await using var contexto = await DbFactory.CreateDbContextAsync();
        return await contexto.EntradasHuacales.AnyAsync(e => e.EntradaId == entradaId);
    }

    private async Task AfectarExistencia(Contexto contexto, EntradasHuacalesDetalle[] detalle, TipoOperacion tipoOperacion)
    {
        foreach (var item in detalle)
        {
            var tipo = await contexto.TiposHuacales.SingleAsync(t => t.TipoId == item.TipoId);
            if (tipoOperacion == TipoOperacion.Suma)
                tipo.Existencia += item.Cantidad;
            else
                tipo.Existencia -= item.Cantidad;
        }
    }

    private async Task<bool> Insertar(EntradasHuacales entrada)
    {
        await using var contexto = await DbFactory.CreateDbContextAsync();
        contexto.EntradasHuacales.Add(entrada);
        await AfectarExistencia(contexto, entrada.EntradasHuacalesDetalle.ToArray(), TipoOperacion.Suma);
        return await contexto.SaveChangesAsync() > 0;
    }

    private async Task<bool> Modificar(EntradasHuacales entrada)
    {
        await using var contexto = await DbFactory.CreateDbContextAsync();

        var entradaAnterior = await contexto.EntradasHuacales
            .Include(e => e.EntradasHuacalesDetalle)
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.EntradaId == entrada.EntradaId);

        if (entradaAnterior != null)
        {
            await AfectarExistencia(contexto, entradaAnterior.EntradasHuacalesDetalle.ToArray(), TipoOperacion.Resta);
        }

        await AfectarExistencia(contexto, entrada.EntradasHuacalesDetalle.ToArray(), TipoOperacion.Suma);

        contexto.Update(entrada);
        return await contexto.SaveChangesAsync() > 0;
    }

    public async Task<bool> Guardar(EntradasHuacales entrada)
    {
        if (!await Existe(entrada.EntradaId))
            return await Insertar(entrada);
        else
            return await Modificar(entrada);
    }

    public async Task<bool> Eliminar(int entradaId)
    {
        await using var contexto = await DbFactory.CreateDbContextAsync();
        var entrada = await contexto.EntradasHuacales
            .Include(e => e.EntradasHuacalesDetalle)
            .FirstOrDefaultAsync(e => e.EntradaId == entradaId);

        if (entrada == null) return false;

        await AfectarExistencia(contexto, entrada.EntradasHuacalesDetalle.ToArray(), TipoOperacion.Resta);

        contexto.EntradasHuacales.Remove(entrada);
        return await contexto.SaveChangesAsync() > 0;
    }

    public async Task<EntradasHuacales?> Buscar(int entradaId)
    {
        await using var contexto = await DbFactory.CreateDbContextAsync();
        return await contexto.EntradasHuacales
            .Include(e => e.EntradasHuacalesDetalle)
            .FirstOrDefaultAsync(e => e.EntradaId == entradaId);
    }

    public async Task<List<EntradasHuacales>> Listar(Expression<Func<EntradasHuacales, bool>> criterio)
    {
        await using var contexto = await DbFactory.CreateDbContextAsync();
        return await contexto.EntradasHuacales
            .Include(e => e.EntradasHuacalesDetalle)
            .Where(criterio)
            .AsNoTracking()
            .ToListAsync();
    }
}

public enum TipoOperacion { Suma = 1, Resta = 2 }