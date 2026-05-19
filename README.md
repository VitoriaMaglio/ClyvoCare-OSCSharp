# 🐾 ClyvoCare OS — API

> Sistema inteligente para clínicas veterinárias gerenciarem pets, vacinas, consultas, tratamentos, alertas e histórico clínico.

**Disciplina:** Advanced Business Development with .NET  
**Integrante 1:** Módulo PETS + Estrutura REST

---

## 📋 Sobre o Projeto

O **ClyvoCare OS** é uma plataforma completa para clínicas veterinárias que organiza:

- Cadastro e gestão de pets com perfil por espécie
- Fase de vida automática (Filhote / Adulto / Idoso) calculada por espécie
- Lembretes inteligentes baseados na fase de vida
- Histórico clínico completo (vacinas, consultas, tratamentos)
- Dashboard para clínicas com dados consolidados

## 🧱 Stack Tecnológica

| Tecnologia | Versão | Uso |
|---|---|---|
| ASP.NET Core | 8.0 | Framework Web API |
| Entity Framework Core | 8.0 | ORM |
| Oracle.EntityFrameworkCore | 8.21.121 | Driver Oracle |
| Swashbuckle (Swagger) | 6.5.0 | Documentação OpenAPI |
| .NET | 8.0 | Runtime |

---

## 🗂️ Estrutura do Projeto

```
ClyvoCare/
├── ClyvoCare.sln
└── ClyvoCare.API/
    ├── Controllers/
    │   └── PetsController.cs       # Rotas REST do módulo Pets
    ├── Models/
    │   └── Pet.cs                  # Entidade mapeada para Oracle
    ├── DTOs/
    │   └── PetDTOs.cs              # Request e Response DTOs
    ├── Data/
    │   └── AppDbContext.cs         # Contexto EF Core + Oracle
    ├── Services/
    │   ├── IPetService.cs
    │   └── PetService.cs           # Regras de negócio
    ├── Repositories/
    │   ├── IPetRepository.cs
    │   └── PetRepository.cs        # Acesso ao banco
    ├── Migrations/
    │   └── 20240101000000_InitialCreatePets.cs
    ├── Program.cs
    ├── appsettings.json
    └── ClyvoCare.API.csproj
```

---

## 🚀 Instalação e Execução

### Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8)
- Acesso ao Oracle Database (FIAP ou local)
- JetBrains Rider (ou Visual Studio 2022+)

### 1. Clonar o repositório

```bash
git clone https://github.com/seu-usuario/ClyvoCare.git
cd ClyvoCare
```

### 2. Configurar a connection string

Abra `ClyvoCare.API/appsettings.json` e edite:

```json
{
  "ConnectionStrings": {
    "OracleConnection": "User Id=SEU_USUARIO;Password=SUA_SENHA;Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=oracle.fiap.com.br)(PORT=1521))(CONNECT_DATA=(SERVICE_NAME=orcl)));"
  }
}
```

> ⚠️ Substitua `SEU_USUARIO` e `SUA_SENHA` pelas credenciais do Oracle fornecidas pela FIAP.

### 3. Restaurar pacotes

```bash
cd ClyvoCare.API
dotnet restore
```

### 4. Aplicar as migrations (criar tabelas no Oracle)

```bash
dotnet ef database update
```

> Se der erro, instale a ferramenta EF globalmente:
> ```bash
> dotnet tool install --global dotnet-ef
> ```

### 5. Rodar a API

```bash
dotnet run
```

A API estará disponível em:
- **HTTP:** `http://localhost:5000`
- **Swagger UI:** `http://localhost:5000` (raiz)

### Rodando pelo Rider

1. Abra `ClyvoCare.sln` no Rider
2. Selecione o projeto `ClyvoCare.API`
3. Clique em **Run** (▶️) ou `Shift+F10`
4. O Swagger abrirá automaticamente no browser

---

## 📡 Rotas da API — Módulo Pets

Base URL: `http://localhost:5000/api/v1`

### GET — Listagens

| Método | Rota | Descrição | Status |
|--------|------|-----------|--------|
| `GET` | `/pets` | Lista todos os pets ativos | 200 |
| `GET` | `/pets/{id}` | Busca pet por ID | 200 / 404 |
| `GET` | `/pets/species/{species}` | Filtra por espécie (Dog, Cat, Bird, Rabbit, Other) | 200 / 400 |
| `GET` | `/pets/owner/{ownerName}` | Busca por nome do tutor (parcial) | 200 / 400 |
| `GET` | `/pets/life-stage/{lifeStage}` | Filtra por fase de vida (filhote, adulto, idoso) | 200 / 400 |

### Mutações

| Método | Rota | Descrição | Status |
|--------|------|-----------|--------|
| `POST` | `/pets` | Cria novo pet | 201 / 400 |
| `PUT` | `/pets/{id}` | Atualiza dados do pet | 200 / 400 / 404 |
| `DELETE` | `/pets/{id}` | Remove pet | 204 / 404 |

---

### Exemplo — POST /api/v1/pets

**Request Body:**
```json
{
  "name": "Rex",
  "species": "Dog",
  "breed": "Labrador",
  "birthDate": "2022-03-15T00:00:00",
  "gender": "M",
  "weightKg": 28.5,
  "ownerName": "João Silva",
  "ownerPhone": "11999999999",
  "ownerEmail": "joao@email.com",
  "notes": "Alérgico a frango"
}
```

**Response 201:**
```json
{
  "id": 1,
  "name": "Rex",
  "species": "Dog",
  "breed": "Labrador",
  "birthDate": "2022-03-15T00:00:00",
  "ageInMonths": 26,
  "lifeStage": "Adulto",
  "gender": "M",
  "weightKg": 28.5,
  "ownerName": "João Silva",
  "ownerPhone": "11999999999",
  "ownerEmail": "joao@email.com",
  "notes": "Alérgico a frango",
  "isActive": true,
  "createdAt": "2024-05-01T10:00:00Z",
  "updatedAt": null
}
```

---

### Exemplo — GET /api/v1/pets/life-stage/filhote

**Response 200:**
```json
[
  {
    "id": 3,
    "name": "Mingau",
    "species": "Cat",
    "breed": "Siamês",
    "lifeStage": "Filhote",
    "ownerName": "Maria Souza",
    "isActive": true
  }
]
```

---

## 📊 Fases de Vida por Espécie

| Espécie | Filhote | Adulto | Idoso |
|---------|---------|--------|-------|
| Cachorro (Dog) | 0–12 meses | 12–84 meses | 84+ meses |
| Gato (Cat) | 0–12 meses | 12–96 meses | 96+ meses |
| Outros | 0–12 meses | 12–72 meses | 72+ meses |

---

## 🗃️ Banco de Dados

Tabela criada via Migration:

```sql
TB_CLYVO_PETS (
    PET_ID         NUMBER(19)      PRIMARY KEY,
    PET_NAME       NVARCHAR2(100)  NOT NULL,
    PET_SPECIES    NUMBER(10)      NOT NULL,
    PET_BREED      NVARCHAR2(80),
    PET_BIRTH_DATE TIMESTAMP(7)    NOT NULL,
    PET_GENDER     NVARCHAR2(10)   NOT NULL,
    PET_WEIGHT_KG  NUMBER(6,2),
    OWNER_NAME     NVARCHAR2(120)  NOT NULL,
    OWNER_PHONE    NVARCHAR2(20),
    OWNER_EMAIL    NVARCHAR2(150),
    PET_NOTES      NVARCHAR2(200),
    PET_IS_ACTIVE  NUMBER(10)      DEFAULT 1,
    PET_CREATED_AT TIMESTAMP(7)    DEFAULT SYSDATE,
    PET_UPDATED_AT TIMESTAMP(7)
)
```

---

## 📝 HTTP Status Codes utilizados

| Código | Significado | Quando ocorre |
|--------|-------------|---------------|
| `200 OK` | Sucesso | GET e PUT bem-sucedidos |
| `201 Created` | Criado | POST bem-sucedido |
| `204 No Content` | Sem conteúdo | DELETE bem-sucedido |
| `400 Bad Request` | Requisição inválida | Validação de dados falhou |
| `404 Not Found` | Não encontrado | Pet com o ID não existe |

---

## 🔧 Comandos EF Core úteis

```bash
# Criar nova migration
dotnet ef migrations add NomeDaMigration

# Aplicar migrations no banco
dotnet ef database update

# Reverter última migration
dotnet ef database update NomeMigrationAnterior

# Ver migrations aplicadas
dotnet ef migrations list
```

---

## 👥 Divisão do Grupo

| Integrante | Módulo |
|---|---|
| **Integrante 1** | Pets + Estrutura REST ✅ |
| Integrante 2 | Consultas (Appointments) |
| Integrante 3 | Vacinas + Tratamentos |
| Integrante 4 | Oracle + EF Core (DbContext, Migrations) |
| Integrante 5 | Swagger + README + GitHub |
