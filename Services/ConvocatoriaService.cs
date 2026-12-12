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

    public async Task<List<ConvocatoriaDTO>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var convocatorias = await _context.Convocatorias
                    .AsNoTracking()
                    .ToListAsync();

        return convocatorias
            .Select(c => new ConvocatoriaDTO{
                Id = c.Id,
                Anyo = c.Anyo,
                Nombre = c.Nombre ?? "Desconocida"
            })
            .ToList();
    }
}