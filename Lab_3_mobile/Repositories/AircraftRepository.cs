using Lab_3_mobile.Data;
using Lab_3_mobile.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab_3_mobile.Repositories;

public class AircraftRepository : IAircraftRepository
{
    private readonly AirlineDbContext _context;

    public AircraftRepository(AirlineDbContext context)
    {
        _context = context;
    }

    public async Task<List<Aircraft>> GetAllAsync()
    {
        return await _context.Aircrafts
            .OrderBy(a => a.Model)
            .ToListAsync();
    }

    public async Task<Aircraft?> GetByIdAsync(int id)
    {
        return await _context.Aircrafts
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<bool> AddAsync(Aircraft aircraft)
    {
        try
        {
            await _context.Aircrafts.AddAsync(aircraft);
            await _context.SaveChangesAsync();
            return true;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> UpdateAsync(Aircraft aircraft)
    {
        try
        {
            var tracked = _context.ChangeTracker
                .Entries<Aircraft>()
                .FirstOrDefault(e => e.Entity.Id == aircraft.Id);

            if (tracked != null)
                tracked.State = EntityState.Detached;

            _context.Aircrafts.Update(aircraft);
            await _context.SaveChangesAsync();
            return true;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        try
        {
            var aircraft = await _context.Aircrafts
                .FirstOrDefaultAsync(a => a.Id == id);

            if (aircraft is null) return false;

            _context.Aircrafts.Remove(aircraft);
            await _context.SaveChangesAsync();
            return true;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> ExistsRegistrationNumberAsync(string regNumber, int? excludeId = null)
    {
        return await _context.Aircrafts.AnyAsync(a =>
            a.RegistrationNumber == regNumber &&
            (excludeId == null || a.Id != excludeId));
    }
}
