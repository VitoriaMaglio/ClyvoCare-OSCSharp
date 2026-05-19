using ClyvoCare.API.Models;

namespace ClyvoCare.API.Repositories;

/// <summary>
/// Contrato de acesso a dados para a entidade Pet.
/// Abstrai as operações de banco para facilitar testes e manutenção.
/// </summary>
public interface IPetRepository
{
    Task<IEnumerable<Pet>> GetAllAsync();
    Task<Pet?> GetByIdAsync(long id);
    Task<IEnumerable<Pet>> GetBySpeciesAsync(Species species);
    Task<IEnumerable<Pet>> GetByOwnerNameAsync(string ownerName);
    Task<IEnumerable<Pet>> GetByLifeStageAsync(string lifeStage);
    Task<Pet> CreateAsync(Pet pet);
    Task<Pet> UpdateAsync(Pet pet);
    Task DeleteAsync(Pet pet);
    Task<bool> ExistsAsync(long id);
}
