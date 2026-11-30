# ADR-002: Extração de Assinaturas via Roslyn (AST) em vez de Resumo por LLM

- **Estado:** Aceite
- **Data:** 2026-11-30

## Contexto
Pedir a um modelo de 9B para resumir ficheiros de código consome segundos preciosos de inferência e introduz risco de alucinação nos nomes de métodos ou tipos.

## Decisão
Usar **Microsoft.CodeAnalysis.CSharp (Roslyn)** para percorrer a árvore sintática (AST) de ficheiros `.cs` e remover os nós de corpo (`BlockSyntax` / `ArrowExpressionClauseSyntax`), preservando assinaturas, modificadores de acesso e comentários XML. Para outras extensões, aplicar extração determinística por expressões regulares.

## Consequências
- **Positivas:** Custo zero de tokens, precisão sintática de 100% e execução em milissegundos.
- **Negativas:** Requer manutenção de regras de parsing se forem adicionadas novas linguagens além de C#.