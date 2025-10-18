using GestionHuacales.Api9.DAL;
using GestionHuacales.Api9.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GestionHuacales.Api9.Services;

public class TipoServices
{
    public readonly IDbContextFactory<Contexto> DbFactory;

    public TipoServices(IDbContextFactory<Contexto> dbFactory)
    {
        DbFactory = dbFactory;
    }

   
    public async Task<List<TiposHuacalesDto>> Listar(Expression<Func<TiposHuacales, bool>> criterio)
    {
        await using var contexto = await DbFactory.CreateDbContextAsync();
        return await contexto.TipoHuacales
            .Where(criterio)
            .Select(t => new TiposHuacalesDto
            {
                TipoId = t.TipoId,
                Descripcion = t.Descripcion,
                Existencia = t.Existencia
            })
            .AsNoTracking()
            .ToListAsync();
    }

  
    public async Task<TiposHuacalesDto?> Buscar(int id)
    {
        await using var contexto = await DbFactory.CreateDbContextAsync();
        var tipo = await contexto.TipoHuacales
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.TipoId == id);

        if (tipo == null)
            return null;

        return new TiposHuacalesDto
        {
            TipoId = tipo.TipoId,
            Descripcion = tipo.Descripcion,
            Existencia = tipo.Existencia
        };
    }

   
    public async Task<bool> Insertar(TiposHuacales tipo)
    {
        await using var contexto = await DbFactory.CreateDbContextAsync();
        contexto.TipoHuacales.Add(tipo);
        return await contexto.SaveChangesAsync() > 0;
    }

  
    public async Task<bool> Modificar(TiposHuacales tipo)
    {
        await using var contexto = await DbFactory.CreateDbContextAsync();
        contexto.TipoHuacales.Update(tipo);
        return await contexto.SaveChangesAsync() > 0;
    }

    
    public async Task<bool> Eliminar(int id)
    {
        await using var contexto = await DbFactory.CreateDbContextAsync();
        var tipo = await contexto.TipoHuacales.FindAsync(id);

        if (tipo == null)
            return false;

        contexto.TipoHuacales.Remove(tipo);
        return await contexto.SaveChangesAsync() > 0;
    }

   
    public async Task<bool> Existe(int id)
    {
        await using var contexto = await DbFactory.CreateDbContextAsync();
        return await contexto.TipoHuacales.AnyAsync(t => t.TipoId == id);
    }

  
    public async Task<bool> Guardar(TiposHuacales tipo)
    {
        if (!await Existe(tipo.TipoId))
            return await Insertar(tipo);
        else
            return await Modificar(tipo);
    }

  
    public async Task<List<TiposHuacalesDto>> ListarTipos()
    {
        await using var contexto = await DbFactory.CreateDbContextAsync();
        return await contexto.TipoHuacales
            .AsNoTracking()
            .Select(t => new TiposHuacalesDto
            {
                TipoId = t.TipoId,
                Descripcion = t.Descripcion,
                Existencia = t.Existencia
            })
            .ToListAsync();
    }
}
