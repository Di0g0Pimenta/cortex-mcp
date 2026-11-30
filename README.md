# CortexMCP

**Motor determinístico de compressão de contexto e memória técnica para modelos de IA locais (<= 9B parâmetros).**

O **CortexMCP** é um servidor local *open source* escrito em **C# (.NET 10)** que implementa o **Model Context Protocol (MCP)**. Foi desenhado para permitir que programadores construam projetos completos e bem estruturados usando apenas modelos locais compactos (como `Qwen 2.5 Coder 7B`, `Gemma 2 9B` ou `Llama 3.1 8B`), reduzindo o consumo de tokens em mais de 80% sem gastar inferência em background.

## Principais Funcionalidades
- **Extração de Assinaturas via Roslyn AST (0 Tokens):** Remove corpos de métodos e envia apenas contratos, classes e assinaturas públicas ao agente.
- **Memória Técnica Persistente (SQLite + FTS5):** Guarda regras de arquitetura e convenções do repositório com pesquisa lexical ultrarrápida (BM25).
- **Orçamento Estrito de Tokens (`TokenBudget`):** Garante que o contexto injetado nunca degrada a janela de atenção do modelo local.
- **Compressor de Erros de Compilação:** Filtra logs extensos do `dotnet build` / `dotnet test`, devolvendo apenas a linha exata da falha.
- **Sanitização Automática de Segredos:** Impede que chaves de API ou strings de ligação sejam gravadas na memória.

## Arranque Rápido (Isolado com Docker)

```bash
# 1. Subir o ambiente .NET 10 e o Ollama
docker compose up -d --build

# 2. Compilar e correr os testes unitários dentro do container
docker compose exec cortex-dev dotnet test

# 3. (Opcional) Descarregar um modelo local de 7B/9B no container Ollama
docker compose exec ollama ollama pull qwen2.5-coder:7b
```

## Arquitetura
Toda a documentação de engenharia encontra-se na pasta [`docs/`](docs/):
- [PRD — Requisitos do Produto](docs/01-PRD.md)
- [Arquitetura e Modelo de Dados](docs/02-ARCHITECTURE.md)
- [Backlog de Desenvolvimento](docs/03-BACKLOG.md)
- [Decisões Arquiteturais (ADRs)](docs/adr/)

## Licença
MIT