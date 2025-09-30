# MyVectorStore (MyVectorRecomendations)

API Web em ASP.NET Core (.NET 9) para cadastro de produtos e recomendações baseadas em embeddings. As representações vetoriais são geradas via Ollama (modelo mxbai-embed-large) e armazenadas no PostgreSQL com a extensão pgvector, permitindo buscas por similaridade (cosseno).

## Tecnologias principais

- .NET 9 / ASP.NET Core Web API
- Entity Framework Core + Npgsql
- pgvector (armazenamento vetorial no PostgreSQL)
- Semantic Kernel (conector Ollama) para geração de embeddings
- Ollama (modelo local de embeddings: mxbai-embed-large)

## Arquitetura (camadas)

- Controllers: endpoints HTTP (REST)
- Services: regras de negócio e orquestração (chamam repositórios e Ollama)
- Repositories: acesso a dados via EF Core
- Data: `AppDbContext` e mapeamentos (PostgreSQL + pgvector)
- Models: entidades (Product, Recomendation)
- ViewModels: contratos de entrada (CreateProductViewModel, QuestionViewModel)
- Extensions: registro de dependências (`AddApplicationServices`)

## O que são embeddings?

Embeddings são vetores de números reais que representam textos (ou outros dados) em um espaço contínuo. Textos semanticamente parecidos geram vetores próximos. Isso permite:

- Buscar similaridade semântica (ex.: recomendação, busca de contexto)
- Agrupar documentos por tema
- Ranquear resultados por proximidade (distância do cosseno, euclidiana, etc.)

Neste projeto:

- Usamos o modelo `mxbai-embed-large` via Ollama para gerar embeddings de 1024 dimensões.
- Salvamos em `recomendations.embedding` como `vector(1024)` no Postgres.
- Consultamos por similaridade com `CosineDistance` (pgvector).

## Endpoints

- GET `/` — health/ping (retorna "Hello World!")
- GET `/v1/products` — lista produtos
- POST `/v1/products` — cria produto
  - body: `{ "title": "...", "category": "...", "summary": "...", "description": "..." }`
- POST `/v1/recomendations/seed` — gera embeddings para todos os produtos existentes
- POST `/v1/recomendations/prompt` — recomenda por similaridade
  - body: `{ "prompt": "texto da consulta" }`

## Guia de startup (Linux)

### 1) Pré‑requisitos

- .NET SDK 9
- PostgreSQL 15+ com a extensão pgvector
- Ollama instalado e rodando com o modelo de embeddings

Instale o pgvector (exemplo Ubuntu/Debian; ajuste conforme sua distro/versão):

```bash
sudo apt-get update
# Exemplo para Postgres 15 (ajuste a versão):
sudo apt-get install -y postgresql postgresql-15-pgvector
```

No banco de dados, habilite a extensão pgvector:

```sql
CREATE EXTENSION IF NOT EXISTS vector;
```

Instale e prepare o Ollama e o modelo:

```bash
# Instale o ollama conforme https://ollama.com/download
# Inicie o serviço (ou rode em background)
ollama serve &

# Baixe o modelo de embeddings
ollama pull mxbai-embed-large
```

### 2) Configurar a conexão

Edite `appsettings.json` e ajuste `ConnectionStrings:DefaultConnection` conforme seu ambiente:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=pgvectorstore;Username=postgres;Password=admin"
  }
}
```

Por padrão, o Ollama é acessado em `http://localhost:11434` com o modelo `mxbai-embed-large` (definido em `Extensions/ServiceCollectionExtensions.cs`).

### 3) Criar as tabelas

Este projeto não inclui migrações EF por padrão. Você pode criar via EF Core Migrations ou com SQL simples:

```sql
-- Necessário em seu schema (ex.: public)
CREATE TABLE IF NOT EXISTS products (
  id           integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
  title        text    NOT NULL,
  category     text    NOT NULL,
  summary      text    NOT NULL,
  description  text    NOT NULL
);

CREATE TABLE IF NOT EXISTS recomendations (
  id        integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
  title     text    NOT NULL,
  category  text    NOT NULL,
  embedding vector(1024)
);
```

Caso prefira EF Migrations (opcional):

```bash
# Instale as ferramentas globalmente se necessário
# dotnet tool install --global dotnet-ef

# Gerar migração e atualizar o banco
# dotnet ef migrations add InitialCreate
# dotnet ef database update
```

### 4) Restaurar, compilar e executar

```bash
dotnet restore
dotnet build
dotnet run
```

A API subirá (por padrão) em `http://localhost:5000` e `https://localhost:7000` (ou conforme seu `launchSettings.json`).

### 5) Testar rapidamente

Criar um produto:

```bash
curl -X POST http://localhost:5000/v1/products \
  -H 'Content-Type: application/json' \
  -d '{
    "title":"Notebook X",
    "category":"Eletrônicos",
    "summary":"Notebook leve com 16GB RAM e SSD",
    "description":"Modelo com 16GB RAM, 512GB SSD, tela 14""
  }'
```

Gerar embeddings (seed) para os produtos existentes:

```bash
curl -X POST http://localhost:5000/v1/recomendations/seed
```

Consultar recomendações por prompt:

```bash
curl -X POST http://localhost:5000/v1/recomendations/prompt \
  -H 'Content-Type: application/json' \
  -d '{ "prompt": "laptop leve para trabalho" }'
```

Se estiver usando HTTPS:

```bash
curl -k -X POST https://localhost:7000/v1/recomendations/prompt \
  -H 'Content-Type: application/json' \
  -d '{ "prompt": "laptop leve para trabalho" }'
```

## Notas e troubleshooting

- Chave duplicada (23505): não defina `Id` manualmente ao criar `Product`. O banco gera via `GENERATED ALWAYS AS IDENTITY`.
- Erro de extensão: confirme `CREATE EXTENSION vector;` no seu banco.
- Detalhe de erro do Npgsql: adicione `Include Error Detail=true` na connection string para logs mais verbosos durante desenvolvimento.
- Ajustar modelo/endpoint do Ollama: edite `Extensions/ServiceCollectionExtensions.cs` (ou evolua para configurar via `appsettings.json`).

## Próximos passos (sugestões)

- Expor configuração do Ollama (URL/modelo) via `appsettings` e `IOptions`.
- Adicionar migrações EF e pipeline de CI para migração automática em dev.
- Validar payloads com FluentValidation e anotações de data annotations.
- Adicionar testes de unidade para Services e Repositories.