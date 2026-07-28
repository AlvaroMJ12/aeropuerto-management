using Microsoft.EntityFrameworkCore;
using Aeropuerto.Domain;
using Aeropuerto.Application.Interfaces;
using Aeropuerto.Infrastructure.Data;

namespace Aeropuerto.Infrastructure.Repositories;

public class VueloRepository : IVueloRepository
{
   private readonly AeropuertoDbContext _context;

   public VueloRepository(AeropuertoDbContext context)
   {
        _context = context;
   }

   public async Task<Vuelo?> GetVueloAsync(int id)
    {
        return await _context.Vuelos
            .Include(v => v.AeropuertoOrigen)
            .Include(v => v.AeropuertoDestino)
            .FirstOrDefaultAsync(v => v.Id == id);
    }

    public async Task<List<Vuelo>> GetAllAsync()
    {
        return await _context.Vuelos
            .Include(v => v.AeropuertoOrigen)
            .Include(v => v.AeropuertoDestino)
            .ToListAsync();
    }

    public async Task AddAsync(Vuelo vuelo)
    {
        await _context.Vuelos.AddAsync(vuelo);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}