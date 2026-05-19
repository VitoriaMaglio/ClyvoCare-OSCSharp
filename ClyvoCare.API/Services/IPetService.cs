using ClyvoCare.API.DTOs;
using ClyvoCare.API.Models;

namespace ClyvoCare.API.Services;

/// <summary>
/// Contrato da camada de negócio para operações com pets.
/// </summary>
public interface IPetService
{
    Task<IEnumerable<PetSummaryResponse>> GetAllAsync();
    Task<PetResponse?> GetByIdAsync(long id);
    Task<IEnumerable<PetSummaryResponse>> GetBySpeciesAsync(Species species);
    Task<IEnumerable<PetSummaryResponse>> GetByOwnerNameAsync(string ownerName);
    Task<IEnumerable<PetSummaryResponse>> GetByLifeStageAsync(string lifeStage);
    Task<PetResponse> CreateAsync(CreatePetRequest request);
    Task<PetResponse?> UpdateAsync(long id, UpdatePetRequest request);
    Task<bool> DeleteAsync(long id);
}
