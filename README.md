# Projeto LP2 - Coleta de Amostras (Simplificado)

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
- http://localhost:5000/swagger
---


## Visão geral
API REST em **ASP.NET Core** + **Entity Framework Core** + **PostgreSQL** para controlar:
- **Funcionários**
- **Amostras** (Suco e Extração)
- **Pedidos** (solicitações ligadas por *lote* e *origem*)

Padrão de camadas (alto nível):
**Controller → DTO → Entity → DbContext → PostgreSQL**

---

## ✅ Como rodar (passo a passo)
### Pré-requisitos
- .NET SDK compatível com o projeto
- PostgreSQL local (porta 5432) com usuário e banco configurados
- (Opcional) `dotnet-ef` para migrations

### Rodar a API
Na raiz do repositório:
```bash
dotnet restore
dotnet run --project src/API
```

Swagger:
- http://localhost:5000/swagger

---

## 🌐 Endpoints (lista completa)

> **Base URL (local):** `http://localhost:5000`  
> **Obs.:** não há autenticação nesta versão.

## 👤 Funcionários (`/api/Funcionarios`)
- `GET    /api/Funcionarios` → lista
- `GET    /api/Funcionarios/{id}` → detalhe
- `POST   /api/Funcionarios` → cria
- `PUT    /api/Funcionarios/{id}` → atualiza
- `DELETE /api/Funcionarios/{id}` → remove

### POST (exemplo)
```json
{
  "nome": "Maria Silva",
  "matricula": "MAT-001",
  "email": "maria@ifce.edu.br",
  "cargo": 2
}
```
**Códigos comuns:** `201`, `400`, `409` (matrícula duplicada)

---

## 🧪 Amostras de Suco (`/api/AmostrasSuco`)
- `GET    /api/AmostrasSuco`
- `GET    /api/AmostrasSuco/{id}`
- `POST   /api/AmostrasSuco`
- `PUT    /api/AmostrasSuco/{id}`
- `DELETE /api/AmostrasSuco/{id}`

### POST (exemplo)
```json
{
  "nome": "Amostra Suco de Caju",
  "lote": "L-2025-001",
  "validade": "2026-01-15",
  "tamanhoEmMl": 250,
  "funcionarioQueGuardouId": 1,
  "prateleiraContraProvaNumero": 12
}
```
**Códigos comuns:** `201`, `400` (validação), `404` (funcionário inexistente)

---

## 🧊 Amostras de Extração (`/api/AmostrasExtracao`)
- `GET    /api/AmostrasExtracao`
- `GET    /api/AmostrasExtracao/{id}`
- `POST   /api/AmostrasExtracao`
- `PUT    /api/AmostrasExtracao/{id}`
- `DELETE /api/AmostrasExtracao/{id}`

### POST (exemplo)
```json
{
  "nome": "Amostra Extração",
  "lote": "L-2025-002",
  "validade": "2026-02-10",
  "tamanhoEmMl": 100,
  "funcionarioQueGuardouId": 1,
  "caixaCamaraFriaNumero": 7
}
```
**Códigos comuns:** `201`, `400`, `404`

---

## 📦 Pedidos (`/api/Pedidos`)
- `GET    /api/Pedidos`
- `GET    /api/Pedidos/{id}`
- `POST   /api/Pedidos`
- `PUT    /api/Pedidos/{id}`
- `DELETE /api/Pedidos/{id}`

### POST (exemplo)
```json
{
  "solicitanteId": 1,
  "funcionarioQueVaiRetirarId": 2,
  "loteAmostra": "L-2025-001",
  "origem": 0,
  "localNumero": 12,
  "quantidade": 2
}
```

**Interpretação rápida:**
- `origem`: `0 = Suco`, `1 = Extracao`
- `localNumero`: prateleira (suco) ou caixa/câmara fria (extração)
- `loteAmostra`: **string** (nesta versão, não há FK direta para Amostras)

**Códigos comuns:** `201`, `400`, `404`

---

## 🧩 Enums (valores possíveis)
### CargoFuncionario (`Models/Enums/CargoFuncionario.cs`)
- `0` Operador
- `1` Qualidade
- `2` Supervisor
- `3` Gerente

### OrigemPedido (`Models/Enums/OrigemPedido.cs`)
- `0` Suco
- `1` Extracao

---

## 🧠 Modelo de relacionamentos (cardinalidades)
- **Funcionario (0..*) → Amostra (1)**  
  Um funcionário pode guardar várias amostras; cada amostra tem 1 funcionário que guardou.
- **Funcionario (0..*) → Pedido (1)** (Solicitante)  
  Um funcionário pode solicitar vários pedidos; cada pedido tem 1 solicitante.
- **Funcionario (0..*) → Pedido (1)** (Quem vai retirar)  
  Um funcionário pode retirar vários pedidos; cada pedido tem 1 retirante.

> Observação: `Pedido` não referencia `Amostra` por FK; ele guarda apenas o `loteAmostra` como texto.

---

## 🛠️ Testes rápidos (curl)
### Criar funcionário
```bash
curl -X POST http://localhost:5000/api/Funcionarios \
  -H "Content-Type: application/json" \
  -d '{"nome":"Maria","matricula":"MAT-001","email":"maria@ifce.edu.br","cargo":2}'
```

### Listar funcionários
```bash
curl http://localhost:5000/api/Funcionarios
```

---

## ⚠️ Limitações conhecidas (para apresentação)
- Sem autenticação/autorização (sem JWT/roles).
- Pedido usa `loteAmostra` como string (sem FK para Amostras).
- Remoções podem ser bloqueadas por `DeleteBehavior.Restrict` (integridade/histórico).
