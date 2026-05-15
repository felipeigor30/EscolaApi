# EscolaApi

API REST em C#/.NET com SQLite para cadastro de escola, alunos, provas, notas e presenças.

## Arquitetura

```text
CONTROLLER
  -> recebe HTTP e chama Application Service

APPLICATION SERVICE
  -> concentra regras de uso da aplicação

UOW - Unit of Work
  -> controla os repositories e o Commit/SaveChanges

REPOSITORY
  -> encapsula acesso aos dados via EF Core

COMMON
  -> DTOs e respostas compartilhadas

DOMAIN
  -> entidades do domínio
```

## Projetos

```text
EscolaApi/
├── src/
│   ├── Escola.Api              # Controllers, Program.cs, Swagger
│   ├── Escola.Application      # Services e interfaces
│   ├── Escola.Infrastructure   # EF Core, SQLite, Repository, UoW
│   ├── Escola.Domain           # Entidades
│   └── Escola.Common           # DTOs e ApiResponse
```

## Como rodar

> O projeto está com `TargetFramework` em `net10.0`. Se você usa .NET 8, altere todos os `.csproj` para `net8.0` e ajuste as versões dos pacotes EF Core para uma versão 8.x compatível.

```bash
cd EscolaApi

dotnet restore

dotnet run --project src/Escola.Api/Escola.Api.csproj
```

A API cria automaticamente o arquivo SQLite `escola.db` usando `EnsureCreated()`.

Acesse o Swagger em:

```text
https://localhost:<porta>/swagger
```

ou

```text
http://localhost:<porta>/swagger
```

## Fluxo básico de teste

### 1. Criar escola

`POST /api/escolas`

```json
{
  "nome": "Escola Técnica São Simão",
  "cnpj": "00.000.000/0001-00",
  "cidade": "São Simão"
}
```

### 2. Criar aluno

`POST /api/alunos`

```json
{
  "escolaId": 1,
  "nome": "João Silva",
  "email": "joao@email.com",
  "dataNascimento": "2008-05-10"
}
```

### 3. Criar prova

`POST /api/provas`

```json
{
  "escolaId": 1,
  "titulo": "Prova Bimestral",
  "disciplina": "Front-end",
  "dataProva": "2026-05-20",
  "valorTotal": 10
}
```

### 4. Lançar nota

`POST /api/notas`

```json
{
  "alunoId": 1,
  "provaId": 1,
  "valorObtido": 8.5,
  "observacao": "Bom desempenho"
}
```

### 5. Registrar presença

`POST /api/presencas`

```json
{
  "alunoId": 1,
  "dataAula": "2026-05-13",
  "presente": true,
  "observacao": "Participou da aula"
}
```

## Endpoints principais

```text
POST   /api/escolas
GET    /api/escolas

POST   /api/alunos
GET    /api/alunos
GET    /api/alunos?escolaId=1
PUT    /api/alunos/{id}
DELETE /api/alunos/{id}

POST   /api/provas
GET    /api/provas
GET    /api/provas?escolaId=1

POST   /api/notas
GET    /api/notas/aluno/{alunoId}

POST   /api/presencas
GET    /api/presencas/aluno/{alunoId}
```

## Observações didáticas

- `Controller` não acessa banco diretamente.
- `Application Service` não conhece EF Core diretamente; ele conversa com `IUnitOfWork`.
- `Repository` encapsula `DbSet<T>`.
- `UnitOfWork` centraliza `CommitAsync()`.
- `Common` contém DTOs e `ApiResponse<T>` para padronizar retornos.
- `Domain` contém entidades puras do negócio.
