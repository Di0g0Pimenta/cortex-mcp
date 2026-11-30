# AGENTS.md — Guia de Engenharia do CortexMCP

Projeto **open source** em **C# (.NET 10)** que implementa um servidor **Model Context Protocol (MCP)** para maximizar a eficiência de modelos locais pequenos (<= 9B) através de compressão determinística de contexto, memória técnica persistente e proteção contra regressões.

## Mapa de Documentação (Lê apenas o necessário para a tarefa atual)
- Requisitos do Produto: `docs/01-PRD.md`
- Arquitetura, Camadas, SQLite e Ferramentas MCP: `docs/02-ARCHITECTURE.md`
- Backlog Ordenado (Executa 1 tarefa por vez): `docs/03-BACKLOG.md`
- Decisões Técnicas: `docs/adr/ADR-001-sqlite-fts5-sobre-vector-db.md` e `docs/adr/ADR-002-extracao-deterministica-roslyn.md`

## Regras Obrigatórias de Arquitetura e Código
1. **Clean Architecture Estrita:** `Cortex.Domain` nunca pode ter dependências externas. `Cortex.Application` só referencia `Cortex.Domain`. Esta regra é validada automaticamente por testes de reflexão.
2. **Zero Chamadas Ocultas a LLMs:** Nunca adiciones clientes HTTP para chamar modelos de IA dentro do CortexMCP. Toda a análise de código e pesquisa é determinística em C#.
3. **Padrões C# Modernos:** Usa `Nullable` ativado, `file-scoped namespaces`, `records` para DTOs/Value Objects, construtores primários para Injeção de Dependências e `CancellationToken` em todos os métodos `async`.
4. **Execução Atómica e Testes Obrigatórios:** Implementa apenas a tarefa específica pedida de `docs/03-BACKLOG.md`. Nenhuma funcionalidade é considerada concluída sem testes unitários em `tests/Cortex.UnitTests/`.
5. **Proteção Contra Regressões e Loops:**
   - Executa sempre **toda a suíte** (`dotnet test`) e nunca apenas um teste isolado, para garantir que código antigo não partiu.
   - Se corrigires um bug, escreve primeiro um teste que reproduza a falha antes de alterar o código.
   - **Regra Anti-Loop:** Se uma alteração falhar o `dotnet build` ou `dotnet test` com o **mesmo erro 2 vezes seguidas**, **PARA imediatamente**, não repitas a mesma abordagem, relê os contratos em `docs/02-ARCHITECTURE.md` e explica ao utilizador o bloqueio antes de tentar uma solução diferente.