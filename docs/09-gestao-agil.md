# Gerenciamento Ágil do Projeto

**Responsável:** Laura (1ª pessoa) (cria e mantém viva, atualizando a cada sprint)
**Etapa do manual:** Etapa 9 - Gerenciamento Ágil do Projeto
**Disciplina aplicada:** Gerenciamento de Projetos Ágil

> Os artefatos vivos (backlog, sprint backlog, cronograma, kanban, indicadores)
> ficam em `project-management/`. Este arquivo documenta a metodologia para o
> relatório.

## Metodologia utilizada

> Rascunho gerado por Claude em 12/10/2026 a partir do que o grupo já usa
> (cronograma, backlogs e Notion). O Alexandre (que monta o relatório) aprova
> antes de ir para o relatório.

O grupo usa um **Scrum adaptado**, combinado com um **quadro Kanban**. O
projeto foi dividido em **sub-sprints de uma semana** (7 dias), de 19/09/2026
a 30/10/2026, seguidas de dois períodos de folga (buffers) para revisão e
entrega, até 14/11/2026.

- **Papéis:** a Laura (1ª pessoa) cuida da gestão ágil e mantém o backlog e o
  quadro atualizados. Cada integrante é dono de uma frente de trabalho (Web,
  Mobile e DevOps, Arquitetura e Banco de Dados, Negócio).
- **Product Backlog:** lista única de tudo que o produto precisa ter, com
  prioridade (Alta, Média, Baixa) e frente.
- **Sprint Backlog:** a cada sub-sprint, as tarefas da semana são separadas
  por pessoa, com status individual.
- **Kanban:** o andamento é acompanhado no Notion, nas colunas A fazer, Em
  andamento, Em revisão e Concluído.
- **Reuniões:** cada reunião do grupo é registrada no banco "Reuniões" do
  Notion, com pauta, decisões e ações. As decisões vão para o repositório
  (pendências ou ADRs).
- **Ferramentas:** Notion para a parte visual (Kanban, status e reuniões) e o
  repositório do projeto como fonte principal do conteúdo (documentos, decisões
  e código).

A adaptação em relação ao Scrum tradicional é que não há um Product Owner
externo nem cerimônias diárias: por ser um grupo de 4 estudantes, o
acompanhamento é feito pelo quadro e pelas reuniões de alinhamento.

## Product Backlog

_(ver project-management/backlog.md. No Notion: database "Product Backlog")_

## Sprint Backlog

_(ver project-management/sprint-backlog.md)_

## Cronograma das sprints

_(ver project-management/cronograma.md. No Notion: database "Cronograma das Sprints")_

## Quadro Kanban

O Kanban é feito no Notion (visão "Kanban" do database "Product Backlog").
_(ver project-management/kanban.md)_

## Definição das entregas

Tirado do `project-management/cronograma.md` em 12/10/2026. Se o cronograma
mudar, atualizar aqui também.

| Data | Entrega |
|---|---|
| 25/09/2026 | Caracterização da SkyCrew (Etapa 1) e rascunhos de telas e entidades |
| 02/10/2026 | Contrato de API Web ⇄ Mobile fechado, ADR-0001 e modelo lógico inicial, Etapa 2 |
| 09/10/2026 | Login com MFA e cadastros básicos (Web), login e consulta de voo com mock (Mobile), `schema.sql` inicial |
| 16/10/2026 | Cadastros de passageiros e funcionários e área administrativa (Web), integração real com a API (Mobile), triggers e segurança do banco, início da nuvem, Etapas 3 e 6 |
| 23/10/2026 | Integração entre módulos, sincronização e reserva completas (Mobile), revisão da arquitetura, rascunho da Introdução (Alexandre) |
| 30/10/2026 | Testes ponta a ponta, pipeline CI/CD funcionando e documento final montado pelo Alexandre |
| 01/11/2026 | Meta interna: código e relatório completos |
| 14/11/2026 | Entrega oficial no sistema da UNIP |

## Indicadores de acompanhamento

_(ver project-management/indicadores.md)_
