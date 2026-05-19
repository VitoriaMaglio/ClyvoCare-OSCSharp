using System.Reflection;
using ClyvoCare.API.Data;
using ClyvoCare.API.Repositories;
using ClyvoCare.API.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// ══════════════════════════════════════════════════════════════════════════════
//  SERVIÇOS — Injeção de Dependência
// ══════════════════════════════════════════════════════════════════════════════

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Serializa enums como string no JSON (ex: "Dog" em vez de 1)
        options.JsonSerializerOptions.Converters.Add(
            new System.Text.Json.Serialization.JsonStringEnumConverter());
    });

// ── Oracle + EF Core ─────────────────────────────────────────────────────────
var connectionString = builder.Configuration.GetConnectionString("OracleConnection")
    ?? throw new InvalidOperationException("Connection string 'OracleConnection' not found.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseOracle(connectionString));

// ── Repositórios e Serviços (Pets) ───────────────────────────────────────────
builder.Services.AddScoped<IPetRepository, PetRepository>();
builder.Services.AddScoped<IPetService, PetService>();

// ── Swagger / OpenAPI ─────────────────────────────────────────────────────────
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title       = "ClyvoCare OS — API",
        Version     = "v1",
        Description = """
            **ClyvoCare OS** é um sistema inteligente para clínicas veterinárias.

            Gerencia pets, vacinas, consultas e tratamentos com lembretes inteligentes
            por fase de vida (filhote, adulto, idoso) e personalização por espécie.

            ---
            **Integrante 1** — Módulo PETS + Estrutura REST
            """,
        Contact = new OpenApiContact
        {
            Name  = "Time ClyvoCare",
            Email = "contato@clyvocare.com"
        }
    });

    // Incluir comentários XML na documentação do Swagger
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
        options.IncludeXmlComments(xmlPath);
});

// ── CORS (útil para frontend / dashboard) ────────────────────────────────────
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader());
});

// ══════════════════════════════════════════════════════════════════════════════
//  PIPELINE
// ══════════════════════════════════════════════════════════════════════════════

var app = builder.Build();

app.UseSwagger();

app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "ClyvoCare OS v1");
    options.RoutePrefix = string.Empty;
    options.DocumentTitle = "ClyvoCare OS — API Docs";
});

app.UseCors("AllowAll");
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
