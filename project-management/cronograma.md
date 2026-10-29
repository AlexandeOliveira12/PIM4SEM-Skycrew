# Cronograma - SkyCrew PIM IV

> Espelho do database "Cronograma das Sprints" no Notion. Os itens de produto
> ficam em `backlog.md` (no Notion, database "Product Backlog").
>
> Desde 12/10/2026, no Notion, cada célula desta tabela é uma linha (tarefa)
> com o seu responsável, o seu status e o campo "Sub-sprint" para agrupar
> (visão "Por sub-sprint"). Algumas células viraram 2 tarefas, para dar para
> marcar cada parte como Done (ex: 2.2 da Laura = concluir a Etapa 3 +
> documentar a Etapa 6). Tarefas feitas por mais de uma pessoa (contrato de
> API, testes ponta a ponta, buffers) têm todos os responsáveis nelas.

- **Início:** 19/09/2026
- **Meta interna do grupo:** 01/11/2026 - código + relatório completos
- **Prazo oficial de entrega (UNIP):** 14/11/2026

## Sub-sprints

| Sub-sprint | Período | Laura (1ª pessoa, Negócio/PM) | Alexandre (2ª pessoa, Web) | Vinícius (3ª pessoa, Mobile/DevOps) | Isaak (4ª pessoa, Arquitetura/BD) |
|---|---|---|---|---|---|
| 1.1 | 19/09–25/09 | Segmento, serviços, estrutura organizacional e processos da SkyCrew | Rascunho de telas/funcionalidades do Web | Rascunho de telas/funcionalidades do Mobile | Rascunho de entidades do banco (aeronaves, voos, rotas, passageiros, funcionários) |
| 1.2 | 26/09–02/10 | Problema, objetivos, público-alvo, proposta de valor, diferenciais | ⚠ Reunião conjunta com Vinícius (3ª pessoa): fechar `docs/api-contract.md` | ⚠ mesma reunião - marco crítico | ADR-0001 (organização em camadas) + modelo lógico inicial |
| 2.1 | 03/10–09/10 | Início de responsabilidade social/diversidade/acessibilidade | Login+MFA, cadastro de aeronaves/voos/rotas | Login e consulta de voo (mock da API) | `schema.sql` inicial + procedures básicas |
| 2.2 | 10/10–16/10 | Conclui a Etapa 3 (responsabilidade social/diversidade/acessibilidade) e documenta a Etapa 6 (arquitetura, com o Isaak) | Cadastro de passageiros/funcionários, área administrativa | Status/horários/dados de viagem, integração real com a API; ambiente local em containers (ADR-0005) | Triggers, otimização, segurança do banco |
| 3.1 | 17/10–23/10 | Revisão final dos textos de negócio (Etapas 1, 2, 3 e 9) | Integração entre módulos, testes de segurança; rascunho da Introdução | Sincronização de dados, consulta/reserva completos | Revisão da arquitetura vs. implementado, ajuste de ADRs |
| 3.2 | 24/10–30/10 | Consolida indicadores e backlog | Testes integrados ponta a ponta (todos); montagem do documento final | Pipeline CI/CD funcionando fim a fim | Revisão da parte técnica (arquitetura e banco) no documento final |
| Buffer 1 | 31/10–06/11 | 🎯 Meta de entrega completa (01/11) - revisão cruzada de tudo | idem | idem | idem |
| Buffer 2 | 07/11–14/11 | Checagem de plágio, revisão ABNT, ajustes finais, postagem no sistema da UNIP | idem | idem | idem |

## Marcos críticos

- **26/09–02/10:** `docs/api-contract.md` fechado (Web ⇄ Mobile).
- **30/10:** documento final montado pelo Alexandre (2ª pessoa), com o
  conteúdo de cada etapa, pronto para a revisão cruzada do Buffer 1.
- **01/11:** meta interna - código e relatório completos.
- **14/11:** prazo oficial de entrega.
