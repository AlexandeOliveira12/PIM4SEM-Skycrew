# Indicadores de Acompanhamento - SkyCrew PIM IV

**Responsável:** Laura (1ª pessoa)

> Atualizar ao final de cada sub-sprint.

Contagem feita por Claude em 12/10/2026, olhando o que existe no repo e no
Notion. Uma tarefa conta como concluída só quando o entregável existe (texto
escrito, arquivo criado, código funcionando). Rascunho que ainda falta aprovar
não conta. As tarefas planejadas são as células de cada linha do
`cronograma.md` (uma por pessoa).

| Sub-sprint | Tarefas planejadas | Tarefas concluídas | % concluído | Observações |
|---|---|---|---|---|
| 1.1 | 4 | 4 | 100% | Etapa 1 feita (25/09). Rascunhos de telas Web/Mobile em `docs/04` e `docs/05` e de entidades no Notion ("Banco de Dados"). Marcada como "Done" no Notion em 12/10 |
| 1.2 | 4 | 4 | 100% | Etapa 2 (Laura), contrato de API (Alexandre + Vinícius) e ADR-0001 + modelo lógico (Isaak) concluídos em 12/10. Todas as tarefas Done no Notion |
| 2.1 | 4 | 1 | 25% | Início da Etapa 3 concluído em 12/10 (Laura). Nenhum código ainda (`web/`, `mobile/`, `database/` vazios) |
| 2.2 | 6 | 1 | 17% | Só a Etapa 3 (Laura). Etapa 6, Docker, cadastros Web, integração Mobile e triggers não começaram |
| 3.1 | 5 | 0 | 0% | Nenhuma tarefa começou |
| 3.2 | 5 | 0 | 0% | Em andamento (24/10–30/10) |

## Visão geral em 07/11/2026

- **Tempo:** Buffer 2 (07/11 a 14/11); faltam 7 dias para o prazo oficial.
- **Tarefas (Cronograma do Notion, sem os buffers):** 25 de 27 com "Done"
  (93%). Fechadas hoje: 3.1 Revisão final dos textos de negócio e 3.2
  Consolidar indicadores e backlog (Laura, feitas pelo Alexandre com o
  Claude: seção "Situação final" nos `docs/01`, `02` e `03` e Etapa 9 escrita
  no `docs/09`) e 3.1 Rascunho da Introdução (está na v1 do relatório).
  Abertas: 3.2 Montagem do documento final ("In progress", v1 entregue pelo
  grupo e revisada, nota 8,6) e 3.2 Revisão técnica no documento final
  (Isaak).
- **Backlog:** sem mudança (17 de 17 obrigatórios).
- **Projeto inteiro:** cerca de 82% (código 100%, docs 100%, relatório cerca
  de 75%, verificação final e entrega cerca de 10%).
- **Maior risco agora:** fechar o relatório (prints das telas e correções da
  v1) com tempo para plágio, ABNT e envio até 13/11.

## Visão geral em 02/11/2026 (fim do dia, depois do app)

- **Tempo:** Buffer 1 (até 06/11); faltam 12 dias para o prazo oficial
  (14/11).
- **Tarefas (Cronograma do Notion, sem os buffers):** 22 de 27 com "Done"
  (81%). Fechadas no fim do dia: 2.1 e 2.2 do banco (revisão do Isaak
  confirmada pelo Alexandre), 3.1 Revisão da arquitetura (feita pelo
  Alexandre no lugar do Isaak) e 3.2 Testes integrados. Abertas: 3.1 e 3.2
  da Laura ("In progress", o Alexandre está fazendo), 3.1 Introdução e 3.2
  Montagem do documento (Alexandre, relatório ainda não começou) e 3.2
  Revisão técnica no documento final (Isaak, depende do relatório). Antes:
  18 de 27 (67%). Novas: as 3 tarefas do mobile (2.1, 2.2 e 3.1), feitas pelo
  Vinícius em 02/11, e "2.2 - Documentar a Etapa 6" (aprovada pelo
  Alexandre no fim do dia). Correção: a contagem anterior dizia 26 tarefas, mas o
  Cronograma tem 27 (14 de 27 antes do app).
- **Backlog:** 17 de 17 obrigatórios concluídos (o 25 fechou no fim do
  dia: só o SEG-52, prints do relatório, fica para a montagem do
  relatório). "Se der tempo": 16 concluído, 17 em andamento (falta o Web).
- **Código:** todos os itens obrigatórios de código prontos (API, Web,
  Docker, pipeline e app). Testes: 79 da API e 38 do app.
- **Maior risco agora:** o relatório: documento final não montado e
  Introdução não escrita. Todos os `docs/` de etapa já têm conteúdo.

## Visão geral em 02/11/2026 (manhã)

- **Tempo:** a meta interna (01/11) passou. Estamos no Buffer 1 (até 06/11);
  faltam 12 dias para o prazo oficial (14/11).
- **Tarefas (Cronograma do Notion, sem os buffers):** 14 de 26 com "Done"
  (54%). Novas desde 26/10: as 3 tarefas Web do Alexandre (2.1, 2.2 e 3.1)
  e as 2 de DevOps (2.2 containers e 3.2 pipeline), feitas pelo Alexandre
  em 02/11 para o Vinícius focar no mobile.
- **Backlog:** 11 de 17 obrigatórios concluídos (1, 2, 3, 4, 6, 9, 12, 14,
  15, 20 e 21). Em andamento: 25 (segurança: Web e DevOps feitos, falta o
  mobile). Faltam: mobile (5, 7, 8, 10, 22).
- **Código:** API, Web e Docker completos no escopo obrigatório (79 testes
  automáticos e 84 conferências de segurança passando, também com tudo em
  container). App mobile em 0%: é o maior risco agora.

## Visão geral em 26/10/2026

- **Tempo:** 37 de 56 dias do projeto já passaram (66%). Faltam 6 dias para a
  meta interna (01/11, mantida pelo Alexandre em 26/10) e 19 dias para o
  prazo oficial (14/11).
- **Tarefas:** 9 de 22 tarefas que já deviam estar prontas (sub-sprints 1.1 a
  3.1) foram concluídas (41%). Nada novo desde 12/10. Atraso do código: cerca
  de 3 semanas (devia ter começado em 03/10). Em 12/10 o atraso era de 1
  semana: **o atraso cresceu**.
- **Escopo:** corte de 26/10 (itens 11, 13 e 16 para "se der tempo"; 14 e 15
  simplificados; item 25 de segurança entrou). Agora são 25 itens: 17
  obrigatórios (3 concluídos) e 8 "se der tempo".
- **Código (atualizado no fim de 26/10):** a API está escrita (43 rotas
  obrigatórias, 56 testes passando sem banco; 74 em 27/10) e os scripts do banco também,
  mas nada foi testado num SQL Server (`pendencias.md`, item 10). Telas do
  Web e app ainda em 0%. Pela regra deste arquivo ("código funcionando"),
  nenhuma tarefa nova conta como concluída: continuam 9 de 22.

## Visão geral em 12/10/2026 (histórico)

- **Tempo:** 23 de 56 dias do projeto já passaram (41%). Faltam 20 dias para a
  meta interna (01/11) e 33 dias para o prazo oficial (14/11).
- **Tarefas:** 9 de 12 tarefas que já deviam estar prontas foram concluídas
  (75%). Sub-sprints 1.1 e 1.2 completas. Em atraso: 3 tarefas, todas de
  código ou banco, da 2.1: `schema.sql` (Isaak), login + cadastros no Web
  (Alexandre) e login + consulta com mock no Mobile (Vinícius). A frente de
  negócio (Laura) está em dia, menos a Etapa 6.
- **Product Backlog:** 3 de 24 itens "Concluído" (itens 1, 2 e 3); 19 itens são
  obrigatórios e 5 são "se der tempo" (escopo de 12/10). Os itens 10 a 15
  entraram em 12/10 (escopo do `docs/01`) e os itens 16 e 17 também em 12/10
  (decisões da Etapa 3). O item 18 entrou em 12/10 (tripulação do voo).
- **Código:** 0%. Ainda não há código nas pastas `web/`, `mobile/`,
  `database/` e `devops/`.
