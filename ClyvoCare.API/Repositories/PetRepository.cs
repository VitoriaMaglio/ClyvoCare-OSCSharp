using ClyvoCare.API.Data;
using ClyvoCare.API.Models;
using Microsoft.EntityFrameworkCore;

namespace ClyvoCare.API.Repositories;

/// <summary>
/// Implementação concreta do repositório de pets usando EF Core + Oracle.
/// </summary>
public class PetRepository : IPetRepository
{
    private readonly AppDbContext _context;

    public PetRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Pet>> GetAllAsync()
    {
        return await _context.Pets
            .Where(p => p.IsActive)
            .OrderBy(p => p.Name)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Pet?> GetByIdAsync(long id)
    {
        return await _context.Pets
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<IEnumerable<Pet>> GetBySpeciesAsync(Species species)
    {
        return await _context.Pets
            .Where(p => p.Species == species && p.IsActive)
            .OrderBy(p => p.Name)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<IEnumerable<Pet>> GetByOwnerNameAsync(string ownerName)
    {
        var normalized = ownerName.ToLower().Trim();

        return await _context.Pets
            .Where(p => p.OwnerName.ToLower().Contains(normalized) && p.IsActive)
            .OrderBy(p => p.Name)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<IEnumerable<Pet>> GetByLifeStageAsync(string lifeStage)
    {
        // Busca todos os ativos e filtra a fase de vida (propriedade calculada)
        var pets = await _context.Pets
            .Where(p => p.IsActive)
            .AsNoTracking()
            .ToListAsync();

        return pets.Where(p =>
            p.LifeStage.Equals(lifeStage, StringComparison.OrdinalIgnoreCase));
    }

    public async Task<Pet> CreateAsync(Pet pet)
    {
        pet.CreatedAt = DateTime.UtcNow;
        _context.Pets.Add(pet);
        await _context.SaveChangesAsync();
        return pet;
    }

    public async Task<Pet> UpdateAsync(Pet pet)
    {
        pet.UpdatedAt = DateTime.UtcNow;
        _context.Pets.Update(pet);
        await _context.SaveChangesAsync();
        return pet;
    }

    public async Task DeleteAsync(Pet pet)
    {
        _context.Pets.Remove(pet);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> ExistsAsync(long id)
    {
        return await _context.Pets.AnyAsync(p => p.Id == id);
    }
}
