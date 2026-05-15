using Lab_3_mobile.Models;

namespace Lab_3_mobile.Repositories;

public interface IAircraftRepository
{
    Task<List<Aircraft>> GetAllAsync();
    Task<Aircraft?> GetByIdAsync(int id);
    Task<bool> AddAsync(Aircraft aircraft);
    Task<bool> UpdateAsync(Aircraft aircraft);
    Task<bool> DeleteAsync(int id);
    Task<bool> ExistsRegistrationNumberAsync(string regNumber, int? excludeId = null);
}
