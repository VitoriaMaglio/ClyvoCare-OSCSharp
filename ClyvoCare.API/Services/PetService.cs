using ClyvoCare.API.DTOs;
using ClyvoCare.API.Models;
using ClyvoCare.API.Repositories;

namespace ClyvoCare.API.Services;

/// <summary>
/// Camada de serviço para o módulo de Pets.
/// Contém as regras de negócio e faz a conversão entre entidades e DTOs.
/// </summary>
public class PetService : IPetService
{
    private readonly IPetRepository _repository;

    public PetService(IPetRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<PetSummaryResponse>> GetAllAsync()
    {
        var pets = await _repository.GetAllAsync();
        return pets.Select(MapToSummary);
    }

    public async Task<PetResponse?> GetByIdAsync(long id)
    {
        var pet = await _repository.GetByIdAsync(id);
        return pet is null ? null : MapToResponse(pet);
    }

    public async Task<IEnumerable<PetSummaryResponse>> GetBySpeciesAsync(Species species)
    {
        var pets = await _repository.GetBySpeciesAsync(species);
        return pets.Select(MapToSummary);
    }

    public async Task<IEnumerable<PetSummaryResponse>> GetByOwnerNameAsync(string ownerName)
    {
        var pets = await _repository.GetByOwnerNameAsync(ownerName);
        return pets.Select(MapToSummary);
    }

    public async Task<IEnumerable<PetSummaryResponse>> GetByLifeStageAsync(string lifeStage)
    {
        var validStages = new[] { "filhote", "adulto", "idoso" };

        if (!validStages.Contains(lifeStage.ToLower()))
            throw new ArgumentException($"Fase de vida inválida. Use: {string.Join(", ", validStages)}");

        var pets = await _repository.GetByLifeStageAsync(lifeStage);
        return pets.Select(MapToSummary);
    }

    public async Task<PetResponse> CreateAsync(CreatePetRequest request)
    {
        if (request.BirthDate > DateTime.UtcNow)
            throw new ArgumentException("A data de nascimento não pode ser no futuro.");

        var pet = new Pet
        {
            Name      = request.Name.Trim(),
            Species   = request.Species,
            Breed     = request.Breed?.Trim(),
            BirthDate = request.BirthDate,
            Gender    = request.Gender.ToUpper(),
            WeightKg  = request.WeightKg,
            OwnerName = request.OwnerName.Trim(),
            OwnerPhone = request.OwnerPhone?.Trim(),
            OwnerEmail = request.OwnerEmail?.Trim().ToLower(),
            Notes      = request.Notes?.Trim(),
            IsActive   = true
        };

        var created = await _repository.CreateAsync(pet);
        return MapToResponse(created);
    }

    public async Task<PetResponse?> UpdateAsync(long id, UpdatePetRequest request)
    {
        var pet = await _repository.GetByIdAsync(id);
        if (pet is null) return null;

        if (request.BirthDate > DateTime.UtcNow)
            throw new ArgumentException("A data de nascimento não pode ser no futuro.");

        pet.Name       = request.Name.Trim();
        pet.Species    = request.Species;
        pet.Breed      = request.Breed?.Trim();
        pet.BirthDate  = request.BirthDate;
        pet.Gender     = request.Gender.ToUpper();
        pet.WeightKg   = request.WeightKg;
        pet.OwnerName  = request.OwnerName.Trim();
        pet.OwnerPhone = request.OwnerPhone?.Trim();
        pet.OwnerEmail = request.OwnerEmail?.Trim().ToLower();
        pet.Notes      = request.Notes?.Trim();
        pet.IsActive   = request.IsActive;

        var updated = await _repository.UpdateAsync(pet);
        return MapToResponse(updated);
    }

    public async Task<bool> DeleteAsync(long id)
    {
        var pet = await _repository.GetByIdAsync(id);
        if (pet is null) return false;

        await _repository.DeleteAsync(pet);
        return true;
    }

    // ── Mapeamentos privados ─────────────────────────────────────────────────

    private static PetResponse MapToResponse(Pet p) => new()
    {
        Id           = p.Id,
        Name         = p.Name,
        Species      = p.Species.ToString(),
        Breed        = p.Breed,
        BirthDate    = p.BirthDate,
        AgeInMonths  = (int)((DateTime.UtcNow - p.BirthDate).Days / 30),
        LifeStage    = p.LifeStage,
        Gender       = p.Gender,
        WeightKg     = p.WeightKg,
        OwnerName    = p.OwnerName,
        OwnerPhone   = p.OwnerPhone,
        OwnerEmail   = p.OwnerEmail,
        Notes        = p.Notes,
        IsActive     = p.IsActive,
        CreatedAt    = p.CreatedAt,
        UpdatedAt    = p.UpdatedAt
    };

    private static PetSummaryResponse MapToSummary(Pet p) => new()
    {
        Id        = p.Id,
        Name      = p.Name,
        Species   = p.Species.ToString(),
        Breed     = p.Breed,
        LifeStage = p.LifeStage,
        OwnerName = p.OwnerName,
        IsActive  = p.IsActive
    };
}
