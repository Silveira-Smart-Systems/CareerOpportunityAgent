# Índice de continuidade das conversas COA

Estado: ativo
Rastreio: [#65](https://github.com/Silveira-Smart-Systems/CareerOpportunityAgent/issues/65)

Este índice é um mapa de handoff. As decisões, tarefas e entregas têm como fonte
canónica as issues, pull requests (PRs), ADRs e documentos versionados ligados abaixo.
Não é uma transcrição de conversas.

## Convenções

- IDs de sessão são sequenciais, monotónicos e nunca reutilizados: `coa-###`.
  Atribuir o próximo ID apenas quando uma sessão começa; não criar ficheiros vazios
  para fases futuras.
- Este índice principal tem o nome fixo `conversation-index.md` e não recebe numeração.
- Cada registo liga apenas evidência verificável; informação não confirmada é marcada
  `a verificar`.
- `ChatGPT URL: por adicionar` significa que não foi fornecido um URL de conversa.
- Atualizar este índice ao encerrar uma fase ou após cerca de 2--3 PRs. Uma fase pode
  ter várias conversas e uma sessão pode abranger mais de um PR.
- Não registar dados pessoais, credenciais, tokens, payloads, logs extensos ou conteúdo
  privado sensível.

## Último checkpoint e próxima sessão

Sessão em curso: [coa-005 — Product Owner Review & Authorization](sessions/coa-005-product-owner-review.md).
O checkpoint `coa-004` não possui ainda registo histórico versionado; a sua
reconstrução permanece **pendente de verificação**. A evidência canónica de P0
é [PR #95](https://github.com/Silveira-Smart-Systems/CareerOpportunityAgent/pull/95),
[PR #96](https://github.com/Silveira-Smart-Systems/CareerOpportunityAgent/pull/96) e
[PR #97](https://github.com/Silveira-Smart-Systems/CareerOpportunityAgent/pull/97).

Em 29 Nov 2026, `main` foi verificada no commit `9f6a231` e a
[CI run 45170358601](https://github.com/Silveira-Smart-Systems/CareerOpportunityAgent/actions/runs/45170358601)
foi bem-sucedida. P0-B está **aprovado**: o loopback SQL local está acessível e
os testes de integração SQL concluíram 41/41. P0-C está **parcialmente
observado** para #97 (Auth0 e fluxo Web → API → SQL autenticado, desktop,
not-found seguro e score/elegibilidade); seed sintético, mobile, isolamento de
dois owners e estados de erro/retry continuam pendentes. #97 continua Draft.
Jobicy continua desativado. A [issue #47](https://github.com/Silveira-Smart-Systems/CareerOpportunityAgent/issues/47)
está adiada do âmbito atual, não excluída permanentemente do roadmap User Zero.

## Registos

| ID | Intervalo conhecido | Estado | Referências canónicas |
| --- | --- | --- | --- |
| [coa-001](sessions/coa-001-foundation.md) | 19--21 Nov 2026 | histórico | [#45](https://github.com/Silveira-Smart-Systems/CareerOpportunityAgent/issues/45), [#46](https://github.com/Silveira-Smart-Systems/CareerOpportunityAgent/issues/46), [ADR-0013](../architecture/adr/0013-multi-source-opportunity-discovery.md) |
| [coa-002](sessions/coa-002-discovery-geography.md) | 21--22 Nov 2026 | checkpoint | [#62](https://github.com/Silveira-Smart-Systems/CareerOpportunityAgent/issues/62), [#63](https://github.com/Silveira-Smart-Systems/CareerOpportunityAgent/issues/63), [PR #64](https://github.com/Silveira-Smart-Systems/CareerOpportunityAgent/pull/64), [ADR-0014](../architecture/adr/0014-discovery-geographic-semantics.md) |
| [coa-003](sessions/coa-003-discovery-execution.md) | 22 Nov 2026-- | histórico; Phase 4C.2 aprovada apenas para design/documentação e issues, sem autorização de implementação | [#67](https://github.com/Silveira-Smart-Systems/CareerOpportunityAgent/issues/67), [#62](https://github.com/Silveira-Smart-Systems/CareerOpportunityAgent/issues/62), [ADR-0013](../architecture/adr/0013-multi-source-opportunity-discovery.md), [ADR-0014](../architecture/adr/0014-discovery-geographic-semantics.md) |
| coa-004 | 23 Nov 2026 | reconstrução pendente de verificação; não existe registo histórico versionado | [PR #91](https://github.com/Silveira-Smart-Systems/CareerOpportunityAgent/pull/91), [PR #95](https://github.com/Silveira-Smart-Systems/CareerOpportunityAgent/pull/95), [PR #96](https://github.com/Silveira-Smart-Systems/CareerOpportunityAgent/pull/96), [PR #97](https://github.com/Silveira-Smart-Systems/CareerOpportunityAgent/pull/97) |
| [coa-005](sessions/coa-005-product-owner-review.md) | 29 Nov 2026-- | em curso; P0-A/P0-B/P0-D aceites; P0-C parcialmente observado | [#90](https://github.com/Silveira-Smart-Systems/CareerOpportunityAgent/issues/90), [PR #97](https://github.com/Silveira-Smart-Systems/CareerOpportunityAgent/pull/97), [CI 45170358601](https://github.com/Silveira-Smart-Systems/CareerOpportunityAgent/actions/runs/45170358601) |

## Como retomar

1. Ler este índice e o último registo de sessão.
2. Abrir as issues, PRs e ADRs ligados antes de propor trabalho.
3. Confirmar a autorização da próxima fase na issue aplicável; não inferir autorização
   de um handoff.

## Handoff para nova conversa

Copiar para uma nova conversa: "Retomar por `docs/project/conversation-index.md`
e `docs/project/sessions/coa-005-product-owner-review.md`. P0-B está aprovado;
completar somente os cenários P0-C ainda pendentes mediante autorização, manter
PR #97 Draft e não alterar PR #76 até #98 ser merged. Consultar o estado atual no
GitHub antes de propor trabalho. Não assumir acesso ao histórico integral desta conversa."
