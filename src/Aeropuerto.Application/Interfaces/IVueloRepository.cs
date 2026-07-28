using Aeropuerto.Domain;

namespace Aeropuerto.Application.Interfaces;


public interface IVueloRepository
{
    Task<Vuelo?> GetVueloAsync(int id);
    Task<List<Vuelo>> GetAllAsync();
    Task AddAsync (Vuelo vuelo);
    Task SaveChangesAsync();
}