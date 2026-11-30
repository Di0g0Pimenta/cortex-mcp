# 03 — Backlog de Implementação (Sprints)

> **Regra para o Agente:** Implementa apenas UMA tarefa por pedido. Escreve sempre testes unitários correspondentes e valida com `dotnet test`.

## Sprint 1: Estrutura da Solução e Domínio
- [x] **T1.1 — Scaffolding .NET 10 e Testes de Arquitetura:** Criar a solução `CortexMcp.sln`, os 5 projetos (`Cortex.Domain`, `Cortex.Application`, `Cortex.Infrastructure`, `Cortex.McpServer`, `Cortex.UnitTests`) com as referências entre camadas e um teste inicial (`CleanArchitectureTests.cs`) usando Reflection para garantir que `Cortex.Domain` e `Cortex.Application` nunca violam as regras de dependência.
- [ ] **T1.2 — Entidades e Value Objects do Domínio:** Implementar `ArchitectureRule`, `CodeSkeleton`, `MicroTask`, `TokenBudget` (com validação de limite > 0 e truncagem segura), `CompressedDiagnostic` e `ErrorFingerprint` em `Cortex.Domain`.
- [ ] **T1.3 — Contratos (Interfaces) do Domínio:** Definir `IRuleRepository`, `ISkeletonRepository`, `ISignatureExtractor`, `ISecretSanitizer`, `ITokenCounter` e `IBuildValidator` em `Cortex.Domain`.

## Sprint 2: Infraestrutura Core (Zero Tokens)
- [ ] **T2.1 — Sanitizador de Segredos e Contador de Tokens:** Implementar `RegexSecretSanitizer` (bloqueia API keys, JWTs, passwords, connection strings) e `HeuristicTokenCounter` em `Cortex.Infrastructure`, com testes unitários rigorosos.
- [ ] **T2.2 — Extrator de Assinaturas Roslyn (C#) e Genérico:** Implementar `RoslynCSharpSignatureExtractor` (remove corpos de métodos mantendo assinaturas) e `GenericSignatureExtractor` (para `.py`, `.ts`, `.js`, `.sql`), com testes comprovando redução >70% de tamanho.
- [ ] **T2.3 — Persistência SQLite + FTS5:** Implementar `SqliteDatabaseInitializer`, `SqliteRuleRepository` (com pesquisa BM25 via FTS5) e `SqliteSkeletonRepository` usando `Microsoft.Data.Sqlite` e `Dapper`.

## Sprint 3: Casos de Uso (`Cortex.Application`)
- [ ] **T3.1 — Gestão de Regras (`SaveRuleUseCase` e `SearchRulesUseCase`):** Orquestrar sanitização, cálculo de tokens, gravação e pesquisa limitada por orçamento de tokens.
- [ ] **T3.2 — Indexação e Contexto Comprimido (`IndexWorkspaceUseCase` e `GetCompressedContextUseCase`):** Indexar diretório ignorando pastas de build (`bin`, `obj`, `.git`, `node_modules`) e montar pacote de contexto respeitando `TokenBudget`.
- [ ] **T3.3 — Planeador de Micro-Tarefas, Compressor de Erros e Anti-Loop (`PlanMicroTasksUseCase` e `VerifyBuildUseCase`):** Implementar `DotnetCliBuildValidator` para correr `dotnet build` + `dotnet test`, filtrar apenas linhas de erro e detetar loops (mesmo `ErrorFingerprint` consecutivo) para impedir modelos pequenos de repetir erros.

## Sprint 4: Servidor MCP e Docker
- [ ] **T4.1 — Servidor MCP (`Cortex.McpServer`):** Configurar o host .NET com injeção de dependências e expor as 6 ferramentas MCP (`cortex_index_workspace`, `cortex_get_context`, `cortex_save_rule`, `cortex_search_rules`, `cortex_plan_steps`, `cortex_verify_build`).
- [ ] **T4.2 — Testes de Integração End-to-End:** Criar testes que indexam um mini-projeto C#, guardam regras, simulam um erro de compilação e validam o JSON devolvido pelas ferramentas MCP.