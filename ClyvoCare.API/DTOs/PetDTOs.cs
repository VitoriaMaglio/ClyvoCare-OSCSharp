using System.ComponentModel.DataAnnotations;
using ClyvoCare.API.Models;

namespace ClyvoCare.API.DTOs;

// ═══════════════════════════════════════════════════════════════════════════════
//  REQUEST DTOs
// ═══════════════════════════════════════════════════════════════════════════════

/// <summary>Payload para criação de um novo pet.</summary>
public class CreatePetRequest
{
    [Required(ErrorMessage = "O nome do pet é obrigatório.")]
    [MaxLength(100, ErrorMessage = "Nome deve ter no máximo 100 caracteres.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "A espécie é obrigatória.")]
    public Species Species { get; set; }

    [MaxLength(80)]
    public string? Breed { get; set; }

    [Required(ErrorMessage = "A data de nascimento é obrigatória.")]
    public DateTime BirthDate { get; set; }

    [Required(ErrorMessage = "O gênero é obrigatório.")]
    [RegularExpression("^(M|F)$", ErrorMessage = "Gênero deve ser 'M' ou 'F'.")]
    public string Gender { get; set; } = string.Empty;

    [Range(0.1, 200, ErrorMessage = "Peso deve estar entre 0,1 kg e 200 kg.")]
    public decimal? WeightKg { get; set; }

    [Required(ErrorMessage = "O nome do tutor é obrigatório.")]
    [MaxLength(120)]
    public string OwnerName { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? OwnerPhone { get; set; }

    [MaxLength(150)]
    [EmailAddress(ErrorMessage = "Email inválido.")]
    public string? OwnerEmail { get; set; }

    [MaxLength(200)]
    public string? Notes { get; set; }
}

/// <summary>Payload para atualização de um pet existente.</summary>
public class UpdatePetRequest
{
    [Required(ErrorMessage = "O nome do pet é obrigatório.")]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "A espécie é obrigatória.")]
    public Species Species { get; set; }

    [MaxLength(80)]
    public string? Breed { get; set; }

    [Required(ErrorMessage = "A data de nascimento é obrigatória.")]
    public DateTime BirthDate { get; set; }

    [Required(ErrorMessage = "O gênero é obrigatório.")]
    [RegularExpression("^(M|F)$", ErrorMessage = "Gênero deve ser 'M' ou 'F'.")]
    public string Gender { get; set; } = string.Empty;

    [Range(0.1, 200)]
    public decimal? WeightKg { get; set; }

    [Required]
    [MaxLength(120)]
    public string OwnerName { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? OwnerPhone { get; set; }

    [MaxLength(150)]
    [EmailAddress]
    public string? OwnerEmail { get; set; }

    [MaxLength(200)]
    public string? Notes { get; set; }

    public bool IsActive { get; set; } = true;
}

// ═══════════════════════════════════════════════════════════════════════════════
//  RESPONSE DTOs
// ═══════════════════════════════════════════════════════════════════════════════

/// <summary>Resposta completa de um pet.</summary>
public class PetResponse
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Species { get; set; } = string.Empty;
    public string? Breed { get; set; }
    public DateTime BirthDate { get; set; }
    public int AgeInMonths { get; set; }
    public string LifeStage { get; set; } = string.Empty;
    public string Gender { get; set; } = string.Empty;
    public decimal? WeightKg { get; set; }
    public string OwnerName { get; set; } = string.Empty;
    public string? OwnerPhone { get; set; }
    public string? OwnerEmail { get; set; }
    public string? Notes { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

/// <summary>Versão resumida para listagens.</summary>
public class PetSummaryResponse
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Species { get; set; } = string.Empty;
    public string? Breed { get; set; }
    public string LifeStage { get; set; } = string.Empty;
    public string OwnerName { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}
