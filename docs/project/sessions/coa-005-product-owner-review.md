# coa-005 — Product Owner Review & Authorization

Data de início: 29 Nov 2026  
Estado: em curso  
ChatGPT URL: por adicionar

## Decisões do Product Owner

- P0-A — auditoria do repositório: aprovada.
- P0-D — build e CI: aceite como concluído.
- P1-A — classificação do backlog: aceite; não autoriza encerramento de issues.
- Manter a arquitetura atual. Orleans e Magnetic Matching Engine permanecem adiados.
- A autorização histórica inicial não incluía alterações de código, commits ou PRs.
  Autorização posterior permitiu exclusivamente a atualização documental desta
  continuidade, no branch e PR #98 existentes; não autoriza alterações de código.
- Não há autorização para merge, deploy, ativação de provider, infraestrutura nova
  ou custos. PR #97 permanece Draft e PR #76 permanece aberto e inalterado até a
  substituição #98 ser aceite e merged.

## Marcos de entrega

1. MVP 0.1 — Functional Foundation.
2. MVP 0.2 — Real Opportunity Discovery.
3. MVP 0.3 — User Zero, incluindo discovery agendado e reporting.

A issue #47 está adiada do âmbito atual; não é uma exclusão permanente do roadmap
User Zero.

## Evidência verificada

- `main`: `9f6a2316746ac28aadb78834e0138c96d5b17b66`.
- Release build local: sucesso, 0 warnings e 0 errors.
- Testes locais: unit 205/205 e Web 1/1 aprovados.
- Testes de integração SQL locais: 41/41 aprovados após o listener loopback da
  instância aprovada ficar disponível.
- CI do `main`: [run 45170358601](https://github.com/Silveira-Smart-Systems/CareerOpportunityAgent/actions/runs/45170358601), concluída com sucesso para `repository-hygiene`, `dotnet` e `sql-integration`.
- PR #97 permanece Draft; não autoriza merge.

## Bloqueios

### P0-B — environment readiness: aprovado

A configuração necessária existe nos User Secrets locais, verificada apenas por
presença de chaves. Após o responsável pelo ambiente habilitar o listener TCP
loopback da instância aprovada, `127.0.0.1:1433` ficou acessível e os testes de
integração SQL locais concluíram 41/41. Não foram expostos credenciais, nem
alterados TLS, código ou infraestrutura pela equipa COA.

### P0-C — authenticated acceptance: parcialmente observado

Evidência autenticada real em #97 confirmou Auth0 e o fluxo Web → API → SQL com
um utilizador de desenvolvimento aprovado, em desktop 1440px: dashboard, Career
Profile, Job Search Profile, listagem e detalhe de oportunidade, score separado
de elegibilidade, estados de evidência matched/unknown e not-found seguro. A
oportunidade existente não sintética foi preservada.

Permanecem pendentes: seed sintético seguro e a respetiva proveniência/idempotência,
cenário de evidência missing, mobile 390px, loading/empty/transient failure/retry,
401/403 e isolamento entre dois owners. Não existe método cliente/UI suportado que
invoque o endpoint de seed sem copiar um bearer token; uma segunda conta de
desenvolvimento aprovada também não estava disponível. Não contornar autenticação
nem criar contas.

## Continuidade

O registo histórico de `coa-003` é histórico e não declara um checkpoint concluído
além da evidência versionada; a restrição Phase 4C.2 continua: apenas design,
documentação e issues, sem implementação autorizada. O registo histórico de
`coa-004` não está versionado. Não declarar esse checkpoint concluído até à sua
reconstrução ser verificada por evidência canónica. PR #76 é inseguro para merge na
forma atual e não deve ser rebaseado ou atualizado.

## Próximo passo

Manter #98 Draft para revisão final. Para completar P0-C, obter autorização para a
menor extensão segura que reutilize a sessão autenticada server-side ao invocar o
seed Development-only, e disponibilizar uma segunda conta de desenvolvimento
aprovada para isolamento de owner. Não introduzir mecanismos de token no browser,
alterações de infraestrutura ou dados não sintéticos.
