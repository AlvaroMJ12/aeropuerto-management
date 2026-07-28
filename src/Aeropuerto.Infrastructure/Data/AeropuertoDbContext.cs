using Microsoft.EntityFrameworkCore;
using Aeropuerto.Domain;

namespace Aeropuero.Infraestructure.Data;

public class AeropuertoDbContext : DbContext
{
    public AeropuertoDbContext(DbContextOptions<AeropuertoDbContext> options)
        : base(options)
    {
    }
    
    public DbSet<Vuelo> Vuelos { get; set; }
    public DbSet<Aerodromo> Aeropuertos { get; set; }
}
