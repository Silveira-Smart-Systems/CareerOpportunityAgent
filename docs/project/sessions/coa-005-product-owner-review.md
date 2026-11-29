# coa-005 — Product Owner Review & Authorization

Data de início: 29 Nov 2026  
Estado: em curso  
ChatGPT URL: por adicionar

## Decisões do Product Owner

- P0-A — auditoria do repositório: aprovada.
- P0-D — build e CI: aceite como concluído.
- P1-A — classificação do backlog: aceite; não autoriza encerramento de issues.
- Manter a arquitetura atual. Orleans e Magnetic Matching Engine permanecem adiados.
- Não há autorização para merge, deploy, ativação de provider, infraestrutura nova,
  custos, alterações de código, commits ou PRs.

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
- CI do `main`: [run 45170358601](https://github.com/Silveira-Smart-Systems/CareerOpportunityAgent/actions/runs/45170358601), concluída com sucesso para `repository-hygiene`, `dotnet` e `sql-integration`.
- PR #97 permanece Draft; não autoriza merge.

## Bloqueios

### P0-B — environment readiness

A configuração necessária existe nos User Secrets locais, verificada apenas por
presença de chaves. A instância SQL Server `MSSQLSERVER` está em execução, mas o
TCP está desativado para todas as interfaces, incluindo loopback. Por isso,
`localhost:1433` recusa ligações e os testes de integração locais não conseguem
concluir o handshake. Não foram alterados serviços, TLS, credenciais ou código.

### P0-C — authenticated acceptance

Bloqueado por P0-B. Após disponibilidade do ambiente não produtivo aprovado,
executar a matriz autenticada Web → API → SQL de #97 com dados sintéticos, nas
larguras 1440px e 390px, preservando #97 como Draft.

## Continuidade

O registo histórico de `coa-004` não está versionado. Não declarar esse checkpoint
concluído até à sua reconstrução ser verificada por evidência canónica. PR #76 é
inseguro para merge na forma atual e não deve ser rebaseado ou atualizado.

## Próximo passo

O responsável pelo ambiente deve habilitar o listener TCP da instância SQL Server
aprovada e reiniciar apenas essa instância segundo o procedimento operacional
aprovado. Depois, repetir P0-B e, se bem-sucedido, P0-C.
