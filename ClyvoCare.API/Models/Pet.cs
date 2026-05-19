using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClyvoCare.API.Models;

/// <summary>
/// Entidade principal do sistema — representa um pet cadastrado na clínica.
/// </summary>
[Table("TB_CLYVO_PETS")]
public class Pet
{
    [Key]
    [Column("PET_ID")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("PET_NAME")]
    public string Name { get; set; } = string.Empty;

    [Required]
    [Column("PET_SPECIES")]
    public Species Species { get; set; }

    [MaxLength(80)]
    [Column("PET_BREED")]
    public string? Breed { get; set; }

    [Required]
    [Column("PET_BIRTH_DATE")]
    public DateTime BirthDate { get; set; }

    [Required]
    [MaxLength(10)]
    [Column("PET_GENDER")]
    public string Gender { get; set; } = string.Empty;

    [Column("PET_WEIGHT_KG")]
    public decimal? WeightKg { get; set; }

    [Required]
    [MaxLength(120)]
    [Column("OWNER_NAME")]
    public string OwnerName { get; set; } = string.Empty;

    [MaxLength(20)]
    [Column("OWNER_PHONE")]
    public string? OwnerPhone { get; set; }

    [MaxLength(150)]
    [Column("OWNER_EMAIL")]
    public string? OwnerEmail { get; set; }

    [MaxLength(200)]
    [Column("PET_NOTES")]
    public string? Notes { get; set; }

    [Column("PET_IS_ACTIVE")]
    public bool IsActive { get; set; } = true;

    [Column("PET_CREATED_AT")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Column("PET_UPDATED_AT")]
    public DateTime? UpdatedAt { get; set; }

    // ── Propriedade calculada (não mapeada no banco) ─────────────────────────
    [NotMapped]
    public string LifeStage => GetLifeStage();

    private string GetLifeStage()
    {
        var ageInMonths = (DateTime.UtcNow - BirthDate).Days / 30;

        return Species switch
        {
            Species.Dog => ageInMonths switch
            {
                < 12 => "Filhote",
                < 84 => "Adulto",
                _    => "Idoso"
            },
            Species.Cat => ageInMonths switch
            {
                < 12 => "Filhote",
                < 96 => "Adulto",
                _    => "Idoso"
            },
            _ => ageInMonths switch
            {
                < 12 => "Filhote",
                < 72 => "Adulto",
                _    => "Idoso"
            }
        };
    }
}

/// <summary>Espécies suportadas pelo sistema ClyvoCare.</summary>
public enum Species
{
    Dog    = 1,
    Cat    = 2,
    Bird   = 3,
    Rabbit = 4,
    Other  = 5
}
