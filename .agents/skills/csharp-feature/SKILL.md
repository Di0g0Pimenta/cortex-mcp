---
name: csharp-feature
description: Fluxo padrão TDD (Red-Green-Refactor) para implementar tarefas do CortexMCP em C# (.NET 10) com proteção contra regressões e loops.
---

# Implementação de Tarefa C# com Proteção de Testes (CortexMCP)

1. Consulta a tarefa específica em `docs/03-BACKLOG.md` e confirma os contratos em `docs/02-ARCHITECTURE.md`.
2. **Passo 1 (Testes Primeiro):** Cria ou atualiza os testes unitários em `tests/Cortex.UnitTests/` definindo o comportamento esperado (sucesso, limites de tokens, entradas inválidas e casos de regressão).
3. **Passo 2 (Implementação):** Implementa o código mínimo limpo seguindo a ordem `Domain` -> `Application` -> `Infrastructure` -> `McpServer`.
4. **Passo 3 (Validação Total):** Corre toda a suíte com `dotnet test` (ou `docker compose exec cortex-dev dotnet test`). Se um teste antigo falhar, corrige a regressão antes de avançar.
5. **Regra Anti-Loop:** Nunca apliques a mesma correção duas vezes se o erro de compilação/teste for idêntico. Muda de estratégia ou pede esclarecimento.
6. Marca a tarefa como concluída `[x]` em `docs/03-BACKLOG.md` e explica brevemente ao utilizador os testes criados e os conceitos de C# aplicados.