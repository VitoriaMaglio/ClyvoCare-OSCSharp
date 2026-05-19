using ClyvoCare.API.Models;
using Microsoft.EntityFrameworkCore;

namespace ClyvoCare.API.Data;

/// <summary>
/// Contexto principal do banco de dados ClyvoCare.
/// Utiliza Oracle Database via EF Core.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // ── DbSets ───────────────────────────────────────────────────────────────
    public DbSet<Pet> Pets { get; set; } = null!;

    // Os demais DbSets (Appointments, Vaccines, Treatments) serão adicionados
    // pelos respectivos integrantes conforme a divisão do projeto.

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ── Configuração da entidade Pet ─────────────────────────────────────
        modelBuilder.Entity<Pet>(entity =>
        {
            entity.ToTable("TB_CLYVO_PETS");

            entity.HasKey(p => p.Id);

            entity.Property(p => p.Id)
                  .HasColumnName("PET_ID")
                  .ValueGeneratedOnAdd();

            entity.Property(p => p.Name)
                  .HasColumnName("PET_NAME")
                  .HasMaxLength(100)
                  .IsRequired();

            entity.Property(p => p.Species)
                  .HasColumnName("PET_SPECIES")
                  .HasConversion<int>()
                  .IsRequired();

            entity.Property(p => p.Breed)
                  .HasColumnName("PET_BREED")
                  .HasMaxLength(80);

            entity.Property(p => p.BirthDate)
                  .HasColumnName("PET_BIRTH_DATE")
                  .IsRequired();

            entity.Property(p => p.Gender)
                  .HasColumnName("PET_GENDER")
                  .HasMaxLength(10)
                  .IsRequired();

            entity.Property(p => p.WeightKg)
                  .HasColumnName("PET_WEIGHT_KG")
                  .HasColumnType("NUMBER(6,2)");

            entity.Property(p => p.OwnerName)
                  .HasColumnName("OWNER_NAME")
                  .HasMaxLength(120)
                  .IsRequired();

            entity.Property(p => p.OwnerPhone)
                  .HasColumnName("OWNER_PHONE")
                  .HasMaxLength(20);

            entity.Property(p => p.OwnerEmail)
                  .HasColumnName("OWNER_EMAIL")
                  .HasMaxLength(150);

            entity.Property(p => p.Notes)
                  .HasColumnName("PET_NOTES")
                  .HasMaxLength(200);

            entity.Property(p => p.IsActive)
                  .HasColumnName("PET_IS_ACTIVE")
                  .HasConversion<int>()   // Oracle não tem BOOLEAN nativo
                  .HasDefaultValue(true);

            entity.Property(p => p.CreatedAt)
                  .HasColumnName("PET_CREATED_AT")
                  .HasDefaultValueSql("SYSDATE");

            entity.Property(p => p.UpdatedAt)
                  .HasColumnName("PET_UPDATED_AT");

            // Índices para performance nas buscas
            entity.HasIndex(p => p.OwnerName).HasDatabaseName("IDX_PETS_OWNER_NAME");
            entity.HasIndex(p => p.Species).HasDatabaseName("IDX_PETS_SPECIES");
            entity.HasIndex(p => p.IsActive).HasDatabaseName("IDX_PETS_IS_ACTIVE");
        });
    }
}
