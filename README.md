# Amostras API (LP2) — .NET 9 + EF Core + PostgreSQL

Projeto para a disciplina de LP2 (IFCE — Campus Aracati). Domínio inspirado no processo de coleta/organização/retirada de amostras.

## Requisitos (resumo)
- Web API com Controllers
- EF Core com migrations
- Banco PostgreSQL (local, sem Docker)
- Diagrama de classes no repositório (`docs/`)

## Pré-requisitos
- .NET 9 SDK
- PostgreSQL instalado e rodando (porta 5432)

## Configuração do banco
Crie o banco:
```sql
CREATE DATABASE amostrasdb;
```

Atualize a connection string em `src/API/appsettings.Development.json` (se necessário):
```json
"Host=localhost;Port=5432;Database=amostrasdb;Username=postgres;Password=postgres"
```

## Rodar o projeto
Entre na pasta do projeto:
```bash
cd src/API
```

Execute:
```bash
dotnet restore
dotnet run
```

Acesse o Swagger:
- http://localhost:5000/swagger
- https://localhost:5001/swagger

## Migrations (EF Core)
Instale o dotnet-ef (uma vez):
```bash
dotnet tool install --global dotnet-ef
```

Crie a migration inicial e aplique no banco:
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

## Observações
- O diagrama PlantUML está em `docs/diagrama_classes_amostras_v2.puml`.
- Para evitar ciclos de JSON, o projeto já usa `ReferenceHandler.IgnoreCycles`.

## Para rodar
- Comando: ASPNETCORE_ENVIRONMENT=Development ASPNETCORE_URLS=http://localhost:5000 dotnet run --project src/API
