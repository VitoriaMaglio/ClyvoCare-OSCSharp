using ClyvoCare.API.DTOs;
using ClyvoCare.API.Models;
using ClyvoCare.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClyvoCare.API.Controllers;

/// <summary>
/// Controller responsável pelo gerenciamento de Pets no sistema ClyvoCare.
/// Módulo desenvolvido pelo Integrante 1.
/// </summary>
[ApiController]
[Route("api/v1/pets")]
[Produces("application/json")]
[Tags("Pets")]
public class PetsController : ControllerBase
{
    private readonly IPetService _service;
    private readonly ILogger<PetsController> _logger;

    public PetsController(IPetService service, ILogger<PetsController> logger)
    {
        _service = service;
        _logger  = logger;
    }

    // ══════════════════════════════════════════════════════════════════════════
    //  GET — Listagens
    // ══════════════════════════════════════════════════════════════════════════

    /// <summary>Retorna todos os pets ativos cadastrados no sistema.</summary>
    /// <response code="200">Lista de pets retornada com sucesso.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<PetSummaryResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        _logger.LogInformation("GET /api/v1/pets — listando todos os pets.");
        var pets = await _service.GetAllAsync();
        return Ok(pets);
    }

    /// <summary>Retorna um pet específico pelo seu ID.</summary>
    /// <param name="id">ID único do pet.</param>
    /// <response code="200">Pet encontrado.</response>
    /// <response code="404">Pet não encontrado.</response>
    [HttpGet("{id:long}")]
    [ProducesResponseType(typeof(PetResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById([FromRoute] long id)
    {
        _logger.LogInformation("GET /api/v1/pets/{Id}", id);
        var pet = await _service.GetByIdAsync(id);

        if (pet is null)
            return NotFound(new { message = $"Pet com ID {id} não encontrado." });

        return Ok(pet);
    }

    /// <summary>Retorna pets filtrados por espécie (Dog, Cat, Bird, Rabbit, Other).</summary>
    /// <param name="species">Espécie do pet.</param>
    /// <response code="200">Lista filtrada por espécie.</response>
    /// <response code="400">Espécie inválida.</response>
    [HttpGet("species/{species}")]
    [ProducesResponseType(typeof(IEnumerable<PetSummaryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetBySpecies([FromRoute] string species)
    {
        if (!Enum.TryParse<Species>(species, ignoreCase: true, out var speciesEnum))
        {
            return BadRequest(new
            {
                message = "Espécie inválida.",
                validValues = Enum.GetNames<Species>()
            });
        }

        _logger.LogInformation("GET /api/v1/pets/species/{Species}", species);
        var pets = await _service.GetBySpeciesAsync(speciesEnum);
        return Ok(pets);
    }

    /// <summary>Retorna pets pelo nome do tutor (busca parcial, case-insensitive).</summary>
    /// <param name="ownerName">Nome ou parte do nome do tutor.</param>
    /// <response code="200">Lista de pets do tutor.</response>
    /// <response code="400">Nome do tutor não informado.</response>
    [HttpGet("owner/{ownerName}")]
    [ProducesResponseType(typeof(IEnumerable<PetSummaryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetByOwner([FromRoute] string ownerName)
    {
        if (string.IsNullOrWhiteSpace(ownerName))
            return BadRequest(new { message = "O nome do tutor é obrigatório." });

        _logger.LogInformation("GET /api/v1/pets/owner/{OwnerName}", ownerName);
        var pets = await _service.GetByOwnerNameAsync(ownerName);
        return Ok(pets);
    }

    /// <summary>
    /// Retorna pets filtrados pela fase de vida (Filhote, Adulto ou Idoso).
    /// A fase é calculada automaticamente com base na espécie e na idade.
    /// </summary>
    /// <param name="lifeStage">Fase de vida: filhote, adulto ou idoso.</param>
    /// <response code="200">Lista de pets na fase informada.</response>
    /// <response code="400">Fase de vida inválida.</response>
    [HttpGet("life-stage/{lifeStage}")]
    [ProducesResponseType(typeof(IEnumerable<PetSummaryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetByLifeStage([FromRoute] string lifeStage)
    {
        try
        {
            _logger.LogInformation("GET /api/v1/pets/life-stage/{LifeStage}", lifeStage);
            var pets = await _service.GetByLifeStageAsync(lifeStage);
            return Ok(pets);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // ══════════════════════════════════════════════════════════════════════════
    //  POST — Criação
    // ══════════════════════════════════════════════════════════════════════════

    /// <summary>Cadastra um novo pet no sistema ClyvoCare.</summary>
    /// <param name="request">Dados do pet a ser criado.</param>
    /// <response code="201">Pet criado com sucesso.</response>
    /// <response code="400">Dados inválidos ou regra de negócio violada.</response>
    [HttpPost]
    [ProducesResponseType(typeof(PetResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreatePetRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            _logger.LogInformation("POST /api/v1/pets — criando pet '{Name}'.", request.Name);
            var created = await _service.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // ══════════════════════════════════════════════════════════════════════════
    //  PUT — Atualização
    // ══════════════════════════════════════════════════════════════════════════

    /// <summary>Atualiza os dados de um pet existente.</summary>
    /// <param name="id">ID do pet a ser atualizado.</param>
    /// <param name="request">Novos dados do pet.</param>
    /// <response code="200">Pet atualizado com sucesso.</response>
    /// <response code="400">Dados inválidos.</response>
    /// <response code="404">Pet não encontrado.</response>
    [HttpPut("{id:long}")]
    [ProducesResponseType(typeof(PetResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update([FromRoute] long id, [FromBody] UpdatePetRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            _logger.LogInformation("PUT /api/v1/pets/{Id}", id);
            var updated = await _service.UpdateAsync(id, request);

            if (updated is null)
                return NotFound(new { message = $"Pet com ID {id} não encontrado." });

            return Ok(updated);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // ══════════════════════════════════════════════════════════════════════════
    //  DELETE — Remoção
    // ══════════════════════════════════════════════════════════════════════════

    /// <summary>Remove um pet do sistema pelo ID.</summary>
    /// <param name="id">ID do pet a ser removido.</param>
    /// <response code="204">Pet removido com sucesso.</response>
    /// <response code="404">Pet não encontrado.</response>
    [HttpDelete("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete([FromRoute] long id)
    {
        _logger.LogInformation("DELETE /api/v1/pets/{Id}", id);
        var deleted = await _service.DeleteAsync(id);

        if (!deleted)
            return NotFound(new { message = $"Pet com ID {id} não encontrado." });

        return NoContent();
    }
}
