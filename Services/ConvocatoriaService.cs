using Blazor.Data;
using Blazor.Models;
using Blazor.Models.DTO;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Blazor.Services;

public class ConvocatoriaService
{
    private readonly ApplicationDbContext _context;

    public ConvocatoriaService(ApplicationDbContext applicationDbContext)
    {
        _context = applicationDbContext;
    }

    public async Task<List<ConvocatoriaDTO>> GetAllAsync(string filtroTexto, int skip, int take, CancellationToken cancellationToken = default)
    {
        var convocatorias = await _context.Convocatorias
                    .AsNoTracking()
                    .Where(c => string.IsNullOrEmpty(filtroTexto) || c.Nombre.Contains(filtroTexto) || c.Anyo.ToString().Contains(filtroTexto))
                    .Skip(skip)
                    .Take(take)
                    .ToListAsync();

        

        return convocatorias
            .Select(c => new ConvocatoriaDTO{
                Id = c.Id,
                Anyo = c.Anyo,
                Nombre = c.Nombre ?? "Desconocida"
            })
            .ToList();
    }

    public async Task<DatatablePaginatedDTO<ConvocatoriaDTO>> GetDataTableAsync(string filtroTexto, int skip, int take, CancellationToken cancellationToken = default)
    {

        var totalRecords = await _context.Convocatorias.CountAsync(cancellationToken);

        var datosFiltrados = await _context.Convocatorias
                    .AsNoTracking()
                    .Where(c => string.IsNullOrEmpty(filtroTexto) || c.Nombre.Contains(filtroTexto) || c.Anyo.ToString().Contains(filtroTexto))
                    .Skip(skip)
                    .Take(take)
                    .Select(c => new ConvocatoriaDTO
                    {
                        Id = c.Id,
                        Anyo = c.Anyo,
                        Nombre = c.Nombre ?? "Desconocida"
                    })
                    .ToListAsync();


        var convocatorias = new DatatablePaginatedDTO<ConvocatoriaDTO>
        {
            Skip = skip,
            Take = take,
            FiltroTexto = filtroTexto,
            RecordsTotal = totalRecords,
            RecordsFiltered = string.IsNullOrEmpty(filtroTexto) ? totalRecords : datosFiltrados.Count,
            Data = datosFiltrados
        };
        

        return convocatorias;
    }

    public async Task<bool> AddAsync(ConvocatoriaDTO convocatoriaDTO, CancellationToken cancellationToken = default)
    {
        var convocatoria = new Convocatoria
        {
            Anyo = convocatoriaDTO.Anyo,
            Nombre = convocatoriaDTO.Nombre
        };

        _context.Convocatorias.Add(convocatoria);
        var result = await _context.SaveChangesAsync(cancellationToken);

        return result > 0;
    }

    public async Task<bool> RemoveAsync(int id, CancellationToken cancellationToken = default)
    {
        // Se puede hacer de dos formas
        
        // Obtenemos el objeto y luego lo eliminamos 
        var convocatoria = await _context.FindAsync<Convocatoria>(id);
        if(convocatoria is null)
            return false;
        
        _context.Remove(convocatoria);
        var result = await _context.SaveChangesAsync(cancellationToken);

        return result > 0;
    }
}