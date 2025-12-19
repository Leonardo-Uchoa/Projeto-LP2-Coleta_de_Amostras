# Projeto LP2 - Coleta de Amostras

Recursos (CRUD):
- Funcionários: `/api/Funcionarios`
- Amostras de Suco: `/api/AmostrasSuco`
- Amostras de Extração: `/api/AmostrasExtracao`
- Pedidos: `/api/Pedidos`

## Rodar (PostgreSQL local)
1. Criar usuário/banco (Linux):
```bash
sudo -u postgres psql -c "CREATE USER lp2 WITH PASSWORD 'lp2';" 2>/dev/null || true
sudo -u postgres psql -c "DROP DATABASE IF EXISTS amostrasdb_lp2;"
sudo -u postgres psql -c "CREATE DATABASE amostrasdb_lp2 OWNER lp2;"
```

2. Rodar migrations e API:
```bash
cd src/API
dotnet restore
dotnet tool update --global dotnet-ef --version 9.0.10 || true
rm -rf Migrations
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run --launch-profile API
```

Swagger:
- https://localhost:5001/swagger
