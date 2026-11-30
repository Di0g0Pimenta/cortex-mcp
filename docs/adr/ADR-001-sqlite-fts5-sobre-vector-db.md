# ADR-001: Uso de SQLite + FTS5 + Dapper em vez de Base de Dados Vetorial

- **Estado:** Aceite
- **Data:** 2026-11-30

## Contexto
O projeto destina-se a correr localmente junto a modelos de 7B–9B parâmetros em máquinas com recursos limitados. Bases de dados vetoriais dedicadas exigem serviços externos pesados e um modelo adicional para gerar *embeddings* a cada pesquisa.

## Decisão
Utilizar **SQLite** em modo WAL com extensão **FTS5 (BM25)** e micro-ORM **Dapper**.

## Consequências
- **Positivas:** Zero processos extra em background, consumo de memória inferior a 50 MB, pesquisa lexical instantânea (< 5 ms) para termos técnicos exatos (nomes de classes, tabelas, endpoints) e aprendizagem direta de SQL puro.
- **Negativas:** Não faz pesquisa puramente semântica por sinónimos, mitigado pela categorização estruturada e tags técnicas nas regras.