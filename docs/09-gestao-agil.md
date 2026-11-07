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

> **Revisão final (07/11/2026):** as seções abaixo foram escritas por Claude,
> a pedido do Alexandre (2ª pessoa), com o mesmo conteúdo do capítulo 10 do
> relatório (v1). Os artefatos vivos continuam em `project-management/` e no
> Notion; aqui fica o texto que explica cada um para o relatório.

## Product Backlog

O Product Backlog (lista priorizada de tudo o que o produto deve ter) reúne
**25 itens**, cada um com frente, prioridade e escopo. O escopo foi decidido
em 12/10/2026: cada item é **Obrigatório** ou **Se der tempo**, e nenhum
"se der tempo" começa antes de todos os obrigatórios ficarem prontos.

Em **26/10/2026**, com o código ainda em 0%, o grupo fez um **corte de
escopo** para manter a meta de 01/11: o check-in (item 11), o cadastro de
passageiros pelo Web (item 13) e o aviso de direitos (item 16) passaram para
"Se der tempo"; o controle de funcionários (14) ficou só com 7 perfis fixos e
o painel (15) com 4 indicadores; e as verificações de segurança (25)
entraram como obrigatórias.

Situação em 02/11/2026 (sem mudança até 07/11):

| Escopo | Total | Concluído | Em andamento | A fazer |
|---|---|---|---|---|
| Obrigatório | 17 | 17 | 0 | 0 |
| Se der tempo | 8 | 1 (16) | 1 (17) | 6 (11, 13, 18, 19, 23, 24) |

Fonte: `project-management/backlog.md` e database "Product Backlog" do
Notion. Os itens "se der tempo" que não foram feitos entram no relatório
como evolução futura (capítulo 11).

## Sprint Backlog

A cada sub-sprint, as tarefas da semana são separadas por integrante, com
status individual (A fazer, Em andamento, Em revisão, Concluído). Cada pessoa
cuida da sua frente: Negócio e gestão (Laura, 1ª pessoa), Web (Alexandre, 2ª
pessoa), Mobile e DevOps (Vinícius, 3ª pessoa) e Arquitetura e banco (Isaak,
4ª pessoa). Fonte: `project-management/sprint-backlog.md`.

## Cronograma das sprints

Seis sub-sprints de uma semana, seguidas de dois períodos de folga (buffers):

| Sub-sprint | Negócio e gestão | Web | Mobile e DevOps | Arquitetura e banco |
|---|---|---|---|---|
| 1.1 (19/09 a 25/09) | Segmento, serviços, estrutura e processos | Rascunho das telas Web | Rascunho das telas Mobile | Rascunho das entidades |
| 1.2 (26/09 a 02/10) | Problema, objetivos, público e proposta de valor | Contrato da API (reunião conjunta) | Contrato da API (reunião conjunta) | ADR-0001 e modelo lógico |
| 2.1 (03/10 a 09/10) | Início da responsabilidade social | Login com MFA e cadastros | Login e consulta de voo | Scripts e procedures iniciais |
| 2.2 (10/10 a 16/10) | Etapa 3 e documentação da Etapa 6 | Passageiros, funcionários e administração | Status, integração e contêineres | Triggers, otimização e segurança |
| 3.1 (17/10 a 23/10) | Revisão dos textos de negócio | Integração entre módulos e testes | Sincronização e reserva | Revisão da arquitetura |
| 3.2 (24/10 a 30/10) | Indicadores e backlog | Testes ponta a ponta e relatório | Esteira CI/CD | Revisão técnica do relatório |
| Buffers (31/10 a 14/11) | Revisão cruzada, plágio, ABNT e postagem | idem | idem | idem |

Fonte: `project-management/cronograma.md` e database "Cronograma das
Sprints" do Notion.

## Quadro Kanban

O Kanban é feito no Notion (visão "Kanban" do database "Product Backlog"),
com as colunas **A fazer, Em andamento, Em revisão e Concluído**, e
espelhado em `project-management/kanban.md`. Situação ao final do
desenvolvimento (02/11/2026):

| A fazer | Em andamento | Em revisão | Concluído |
|---|---|---|---|
| 11, 13, 18, 19, 23, 24 | 17 (falta a edição no Web) | - | 1 a 10, 12, 14, 15, 16, 20, 21, 22, 25 |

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

Os indicadores foram medidos ao final de cada sub-sprint. Uma tarefa só conta
como concluída quando o entregável existe e funciona (texto escrito, arquivo
criado, código rodando); rascunho sem aprovação não conta.

| Data | Tarefas do cronograma concluídas | Itens obrigatórios concluídos | Observação |
|---|---|---|---|
| 26/10/2026 | 9 de 22 (41%) | 3 de 17 | Atraso de três semanas no código; corte de escopo |
| 02/11/2026 (manhã) | 14 de 26 (54%) | 11 de 17 | API, Web e contêineres prontos; app em 0% |
| 02/11/2026 (fim do dia) | 22 de 27 (81%) | 17 de 17 | Todos os obrigatórios concluídos |
| 07/11/2026 | 25 de 27 (93%) | 17 de 17 | Textos de negócio revisados, Etapa 9 escrita, relatório v1 montado e revisado |

O total de tarefas mudou de 22 para 26 e depois 27 porque tarefas novas
entraram no Cronograma nas revisões de 26/10 (DevOps assumido pelo
Alexandre) e de 02/11 (tarefas do app e "Documentar a Etapa 6"). Fonte:
`project-management/indicadores.md`.

## Lições do processo

- **Contrato antes do código:** fechar o `docs/api-contract.md` em 12/10
  deixou Web e Mobile trabalharem em paralelo.
- **Decisões registradas:** os ADRs evitaram discussões repetidas.
- **Indicador objetivo:** medir o andamento mostrou o atraso a tempo e levou
  ao corte de escopo de 26/10, que garantiu os 17 obrigatórios.
