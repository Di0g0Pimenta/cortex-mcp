# PRD 01 — CortexMCP: Motor de Eficiência de Tokens e Arquitetura para Modelos Locais (<= 9B)

## 1. Visão Geral e Problema
Modelos de linguagem locais compactos (até 9B parâmetros, como Qwen 2.5 Coder 7B, Gemma 2 9B ou Llama 3.1 8B) oferecem privacidade, latência baixa e custo zero, mas falham ao construir projetos completos sozinhos porque:
1. Perdem qualidade quando o contexto ultrapassa poucos milhares de tokens (*Lost in the Middle*).
2. Desperdiçam tokens a ler ficheiros inteiros e logs extensos.
3. Geram código desorganizado quando tentam implementar demasiadas funcionalidades de uma só vez.

O **CortexMCP** é um servidor local *open source* em **C# (.NET)** que implementa o **Model Context Protocol (MCP)**. Atua como um **copiloto determinístico de arquitetura e compressor de contexto**, permitindo que um programador construa projetos completos e bem estruturados usando **apenas um modelo local pequeno (<= 9B)** e gastando o mínimo absoluto de tokens.

## 2. Público-Alvo
* Programadores e estudantes que utilizam agentes de código (Freebuff, Cursor, VS Code, OpenCode) ligados exclusivamente a modelos locais (Ollama / LM Studio) em hardware doméstico.

## 3. Requisitos Funcionais (MVP)
* **RF01 — Indexação Determinística por Assinaturas (Zero Tokens):** Analisar o código-fonte do repositório via C# (sem chamar o LLM) para extrair apenas a estrutura pública (classes, interfaces, métodos, rotas e tabelas), reduzindo o consumo de tokens em >80%.
* **RF02 — Memória Técnica Atómica e Manual/Estruturada:** Guardar regras de arquitetura, stack tecnológica e decisões do projeto numa base de dados local sem gastar tokens de inferência em background.
* **RF03 — Orçamento Estrito de Tokens (*Token Budgeter*):** Contar e limitar rigorosamente o contexto devolvido ao agente (ex: teto máximo de 1.200 tokens por pedido), priorizando apenas os ficheiros diretamente ligados à tarefa atual.
* **RF04 — Planeador de Micro-Tarefas (*Skeleton-First Workflow*):** Expor ferramentas MCP que guiam o modelo pequeno a construir projetos por fases atómicas: (1) Arquitetura/Contratos -> (2) Implementação ficheiro a ficheiro -> (3) Validação.
* **RF05 — Compressor de Erros de Compilação/Testes:** Executar validação local e devolver ao modelo apenas a linha exata do erro e o contexto mínimo necessário para correção, evitando reenviar ficheiros inteiros.
* **RF06 — Sanitização de Segredos:** Impedir que chaves de API, palavras-passe ou strings de ligação sejam persistidas na memória ou expostas no contexto.
- **RF07 — Guardrail de Regressão e Deteção de Loops:** Executar a suíte de testes do projeto alvo via MCP, detetar quando o modelo local repete o mesmo erro de compilação/teste consecutivamente e bloquear o avanço até que todas as regressões estejam resolvidas.

## 4. Requisitos Não-Funcionais
* **RNF01 — Zero Desperdício de Inferência:** Nenhuma operação interna do CortexMCP deve fazer chamadas ocultas ao modelo de 9B; 100% da capacidade do modelo fica reservada para o programador.
* **RNF02 — Isolamento Total via Docker:** Todo o ambiente (.NET SDK + Base de Dados + Ollama) arranca com um único `docker compose up`, sem sujar o sistema operativo host.
* **RNF03 — Baixa Pegada de Memória:** O servidor C# deve consumir menos de 200 MB de RAM para maximizar a memória disponível para o modelo local.
* **RNF04 — Arquitetura Limpa e Testável:** Separação estrita entre Domínio, Aplicação, Infraestrutura e Servidor MCP, com testes unitários automatizados.

## 5. Fora do Escopo (Versão 1.0)
* Interface gráfica web complexa (toda a interação ocorre via ferramentas MCP no agente e endpoints REST/Swagger para inspeção).
* Treino ou *fine-tuning* de modelos neuronais.