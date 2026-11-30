# 02 — Arquitetura do Sistema (CortexMCP)

## 1. Princípio Arquitetural: Zero Tokens Internos
O **CortexMCP** não chama modelos de linguagem internamente. Todo o processamento pesado (análise sintática, indexação, pesquisa lexical, contagem de tokens e filtragem de erros de compilação) é executado de forma **determinística em C# (.NET 10)**, reservando 100% da janela de contexto e VRAM do modelo local (<= 9B) para o agente de código.

```mermaid
flowchart LR
    Agent["Agente de Código<br/>(Freebuff / Modelo <= 9B)"] <-->|Protocolo MCP stdio| Server["Cortex.McpServer<br/>(6 Ferramentas MCP)"]
    Server --> App["Cortex.Application<br/>(Casos de Uso & Token Budgeter)"]
    App --> Domain["Cortex.Domain<br/>(Entidades & Contratos)"]
    Infra["Cortex.Infrastructure"] --> Domain
    App --> Infra
    Infra --> SQLite[("SQLite + FTS5<br/>(Regras & Assinaturas)")]
    Infra --> Roslyn["Roslyn AST / Parsers<br/>(Extração de Esqueletos)"]
    Infra --> DotnetCLI["dotnet build / test<br/>(Compressor de Erros)"]
```

## 2. Camadas (Clean Architecture)
1. **`Cortex.Domain` (Núcleo Puro — 0 pacotes externos):**
   - **Entidades:** `ArchitectureRule`, `CodeSkeleton`, `MicroTask`, `WorkspaceState`.
   - **Value Objects:** `TokenBudget` (garante limite rígido de tokens), `SanitizedContent`, `CompressedDiagnostic`, `ErrorFingerprint` (calcula o SHA256 da mensagem de erro normalizada para detetar loops).
   - **Interfaces:** `IRuleRepository`, `ISkeletonRepository`, `ISignatureExtractor`, `ISecretSanitizer`, `ITokenCounter`, `IBuildValidator`.
2. **`Cortex.Application` (Orquestração):**
   - `IndexWorkspaceUseCase`: Lê ficheiros do projeto, extrai apenas assinaturas públicas e atualiza o SQLite.
   - `GetCompressedContextUseCase`: Junta as regras críticas + assinaturas dos ficheiros relevantes respeitando o teto máximo de tokens (padrão: `1200 tokens`).
   - `SaveRuleUseCase`: Valida segredos antes de gravar uma decisão técnica.
   - `SearchRulesUseCase`: Pesquisa regras via BM25 (FTS5) e devolve apenas o Top-K dentro do orçamento.
   - `PlanMicroTasksUseCase`: Gera um plano de implementação faseado (*Contratos -> Implementação unitária -> Testes*).
   - `VerifyBuildUseCase`: Executa `dotnet build` e `dotnet test` completo, extrai apenas a linha exata de cada falha, compara o `ErrorFingerprint` com as tentativas anteriores e emite um alerta `LOOP_DETECTED` caso o modelo <= 9B cometa o mesmo erro 2 vezes seguidas.
3. **`Cortex.Infrastructure` (Implementações Reais):**
   - **Persistência:** `Microsoft.Data.Sqlite` + `Dapper` com tabelas virtuais **FTS5** para pesquisa textual instantânea e baixo consumo de RAM (< 60 MB).
   - **Extração de Assinaturas:** `Microsoft.CodeAnalysis.CSharp` (Roslyn) para ficheiros `.cs` (remove o corpo dos métodos `{ ... }` mantendo namespaces, classes, interfaces, propriedades e assinaturas) + extrator leve baseado em Regex para outras linguagens (`.py`, `.ts`, `.js`, `.go`, `.sql`).
   - **Segurança:** `RegexSecretSanitizer` bloqueia chaves AWS, tokens Bearer/JWT, strings de ligação e palavras-passe antes da escrita.
4. **`Cortex.McpServer` (Entrada):**
   - Servidor **Model Context Protocol (MCP)** via transporte `stdio` usando o SDK oficial `ModelContextProtocol`.
   
## 3. Modelo de Dados (SQLite + FTS5)

```sql
CREATE TABLE IF NOT EXISTS architecture_rules (
    id TEXT PRIMARY KEY,
    category TEXT NOT NULL,          -- ex: "Arquitetura", "Seguranca", "BaseDeDados", "Convencao"
    title TEXT NOT NULL,
    content TEXT NOT NULL,
    priority INTEGER NOT NULL,       -- 1 (Crítica/Sempre injetar) a 3 (Sob demanda)
    estimated_tokens INTEGER NOT NULL,
    created_at TEXT NOT NULL,
    is_active INTEGER NOT NULL DEFAULT 1
);

CREATE VIRTUAL TABLE IF NOT EXISTS rules_fts USING fts5(
    rule_id UNINDEXED,
    title,
    content,
    category
);

CREATE TABLE IF NOT EXISTS code_skeletons (
    file_path TEXT PRIMARY KEY,
    language TEXT NOT NULL,
    skeleton_content TEXT NOT NULL,  -- Apenas assinaturas públicas (sem corpos de métodos)
    content_hash TEXT NOT NULL,      -- SHA256 para reindexar apenas ficheiros alterados
    estimated_tokens INTEGER NOT NULL,
    updated_at TEXT NOT NULL
);
```

## 4. Ferramentas Expostas via MCP
| Ferramenta MCP | Objetivo | Poupança de Tokens |
| :--- | :--- | :--- |
| `cortex_index_workspace` | Indexa o repositório extraindo apenas assinaturas de classes/funções. | ~85% menos tokens vs ler ficheiros inteiros. |
| `cortex_get_context` | Devolve regras prioritárias + esqueletos dos ficheiros pedidos dentro de um limite de tokens. | Impede estouro da janela do modelo <= 9B. |
| `cortex_save_rule` | Guarda uma decisão arquitetural após validar que não contém segredos. | Evita repetir explicações em todas as sessões. |
| `cortex_search_rules` | Pesquisa regras técnicas por palavras-chave (BM25). | Injeta apenas 2–3 regras relevantes. |
| `cortex_plan_steps` | Estrutura uma funcionalidade em micro-tarefas atómicas (1 ficheiro por passo). | Evita que modelos pequenos se percam em tarefas grandes. |
| `cortex_verify_build` | Corre `dotnet build` ou `dotnet test` e filtra o log para mostrar só a linha do erro. | Corta ~90% dos tokens de logs de erro. |