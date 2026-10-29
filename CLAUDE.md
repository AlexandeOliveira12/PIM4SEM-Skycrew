# SkyCrew  PIM IV (ADS, 4º semestre)

## O que é este projeto

Projeto Integrado Multidisciplinar (PIM IV) do curso de Análise e Desenvolvimento
de Sistemas (UNIP). Consiste em desenvolver e documentar uma solução tecnológica
corporativa integrada para uma empresa fictícia do segmento de **transporte aéreo**:
a **SkyCrew**.

O tema oficial do PIM IV é: *"Desenvolvimento e Implantação de uma Solução
Tecnológica Corporativa Integrada para Apoiar a Transformação Digital de uma
Empresa"*.

O trabalho tem duas frentes que precisam nascer juntas:
1. **O sistema em si** (código: web, mobile, banco, infraestrutura).
2. **O relatório acadêmico** em normas ABNT, que documenta e justifica tudo.

Este repositório organiza as duas frentes. O conteúdo de `docs/` alimenta
diretamente o relatório final.

## Prazos

- **Meta interna do grupo:** 01/11/2026 - código + relatório completos.
- **Prazo oficial de entrega (UNIP):** 14/11/2026. Não há prorrogação, tolerância
  ou meio alternativo de envio (nem e-mail, nem Dropbox) - só pelo sistema oficial
  da UNIP.
- **Escopo do código:** cada item do Product Backlog tem o campo "Escopo"
  (Obrigatório ou Se der tempo, decidido em 12/10/2026). Fazer todos os
  obrigatórios antes de qualquer "se der tempo".
- O período entre 31/10 e 14/11 é buffer para revisão, checagem de plágio e
  ajustes finais - não para terminar funcionalidades. (Buffer 1: 31/10 a 06/11,
  com a meta interna de 01/11 dentro dele. Buffer 2: 07/11 a 14/11.)

## Stack técnica

| Frente | Tecnologia |
|---|---|
| Web | Blazor (.NET) |
| Mobile | Flutter / Dart |
| Banco de dados | Microsoft SQL Server |
| Infraestrutura | Local em containers (Docker Compose: API, Web, banco e caixa de e-mail falsa) + pipeline CI/CD; nuvem como arquitetura planejada para o futuro (ADR-0005) |
| Gestão de projeto | Metodologia ágil (Product Backlog, Sprint Backlog, Kanban), com o Notion como ferramenta do Kanban |

## Divisão de responsabilidades

| Pessoa | Responsabilidade | Arquivos-chave |
|---|---|---|
| **Laura (1ª pessoa)** | Negócio da SkyCrew, planejamento da solução, responsabilidade social/diversidade/acessibilidade. Documentação das decisões de arquitetura/BD para o relatório. Mantém viva a gestão ágil (atualiza backlog/kanban a cada sprint). | `docs/01-*`, `docs/02-*`, `docs/03-*`, `docs/09-*`, `project-management/` |
| **Alexandre (2ª pessoa)** | Sistema Web completo em Blazor: login, dashboards, cadastros (aeronaves, voos, rotas, passageiros/clientes), reservas (o atendente reserva pelo Web), controle de funcionários, consulta de voos, APIs REST (inclui o cadastro público de passageiro com segundo fator), autenticação multifator, segurança, área administrativa, integração dos módulos. Também monta o relatório final e escreve as partes gerais (Introdução, Conclusão, Resumo/Abstract, Referências). | `web/`, `docs/04-*`, `docs/10-*` (segurança), `docs/api-contract.md`, `final-document/` |
| **Vinícius (3ª pessoa)** | Sistema Mobile em Flutter (login, cadastro de passageiro com segundo fator, consulta/status de voo, horários, dados de viagem, consulta/reserva, integração com a API, sincronização) **+** Infraestrutura e DevOps (containers locais, pipeline CI/CD e a arquitetura de nuvem planejada da Etapa 8). | `mobile/`, `devops/`, `docs/05-*`, `docs/08-*`, `docs/api-contract.md` |
| **Isaak (4ª pessoa)** | Parte técnica de Arquitetura de Software (camadas, padrões de projeto, modularização) e Banco de Dados (modelo lógico, tabelas, procedures, triggers, otimização, segurança). | `architecture/`, `database/`, `docs/06-*`, `docs/07-*` |

## Dependências críticas (evitar gargalo)

1. **`docs/api-contract.md`** - fechado e revisado em 12/10/2026. O mobile
   trabalha com mock baseado no contrato até a API ficar pronta, sem esperar o
   web terminar 100%.
2. **DevOps (Vinícius, 3ª pessoa) depende das ADRs de Arquitetura (Isaak, 4ª pessoa)** -
   `architecture/decisions/` deve ser alimentado cedo e aos poucos, não entregue
   de uma vez no final.
3. Ver `docs/pendencias.md` para decisões ainda em aberto.

## Como usar este repositório com o Claude Code

- Cada pasta de frente de trabalho (`web/`, `mobile/`, `database/`, `architecture/`,
  `devops/`) tem seu próprio `CLAUDE.md` com contexto específico daquela parte.
- Os arquivos em `docs/` são o "caderno de anotações" de cada etapa - vão sendo
  preenchidos ao longo das semanas. Aponte para eles ao pedir para gerar código
  ou texto (“leia docs/04-requisitos-web.md antes de sugerir a tela de cadastro”).
- `project-management/cronograma.md` tem o cronograma detalhado por sub-sprint.

## Convenção de placeholders

Todo trecho ainda não preenchido neste projeto usa o formato `_(...)_ `. Essa
convenção só funciona se o placeholder for específico o suficiente pra quem
for preencher (ou pra uma IA gerando conteúdo) saber exatamente o que
escrever ali, sem precisar perguntar ou adivinhar.

Regra: todo placeholder deve conter, resumidamente, (1) o que precisa ser
decidido/escrito e (2) um exemplo concreto do formato esperado. Nunca deixar
um placeholder vago que só diz "completar depois" sem dizer o quê.

**Ruim (vago):**
`_(completar)_`

**Bom (específico, com exemplo):**
`_(nome do cookie que carrega o token, ex: "access_token")_`

Isso vale para qualquer novo arquivo criado no projeto - docs/, ADRs,
requisitos, etc. Ao criar um placeholder, sempre se pergunte: "se eu sumir
amanhã, a próxima pessoa (ou uma IA) entende o que fazer só lendo isso?"
Se a resposta for não, o placeholder precisa de mais contexto.

## Dados fictícios (regra obrigatória, sem exceção)

> ⚠️ **A SkyCrew não existe. TODO dado do projeto é FICTÍCIO e precisa
> estar MARCADO como fictício.** Vale para código, banco, dados de teste,
> telas, prints, e-mails do sistema, exemplos da API, testes e relatório.

Regra do grupo (12/10/2026, reforçada em 26/10/2026):

- **Nunca** usar dado real de pessoa ou empresa: nome, CPF, e-mail,
  telefone, prefixo de aeronave, número de voo, valor, senha. Nem de colega,
  professor ou de alguém do grupo.
- **Nunca** escrever dado pessoal de quem participa do projeto (e-mail,
  telefone, CPF, usuário de rede social) em nenhum arquivo do repo, nem no
  `LOG.md`, nem no Notion. Identificar as pessoas só pelo nome e pelo papel,
  ex: "Alexandre (2ª pessoa)". Se o e-mail de alguém aparecer no contexto de
  uma sessão, ele não entra em arquivo nenhum.
- **Sempre** marcar como fictício: "R$ 48.000,00 (valor fictício)", aviso no
  início da tabela, comentário no topo do arquivo de dados de teste, legenda
  "(dados fictícios)" nos prints.
- **Formatos fixos** (detalhe em `docs/10-seguranca.md`, seção 1): nomes com
  "Teste" (ex: `Ana Teste Souza`), e-mails só no domínio `.example` (ex:
  `ana.teste@skycrew.example`), CPF de teste em sequência (`000.000.000-01`,
  `000.000.000-02`...), prefixo `PR-SK` + números (ex: `PR-SK01`), voo
  `SKY-1001`.
- **Aviso visível** no rodapé do Web e na tela de login do app: "Sistema
  acadêmico (PIM IV - UNIP). Todos os dados são fictícios."
- Leis e normas citadas (ex: LGPD, resoluções da ANAC, OWASP) continuam
  reais, porque são referências, não dados.

Ao gerar qualquer dado (código, SQL, texto), conferir esta regra antes. Na
dúvida se um dado parece real, trocar por um claramente inventado.

## Referências do relatório

Tudo o que o projeto usa ou cita (lei, norma, tecnologia, pacote, método)
fica em `final-document/referencias.md`, em ABNT e com link. Quem passar a
usar algo novo adiciona a referência lá, na mesma hora. Ao escrever texto
para o relatório, citar no formato autor-data usando essa lista.

## Segurança da aplicação

Checklist de verificações em `docs/10-seguranca.md` (backlog item 25,
obrigatório). Cada frente testa a sua parte quando a funcionalidade fica
pronta; rodada completa em 31/10/2026. Coordenação: Alexandre.

## Status

🚧 Estrutura ainda em avaliação pelo grupo - nenhum conteúdo aqui deve ser tratado
como definitivo até revisão e aprovação do time.

## Notion e repositório: como trabalhar juntos

**Quem manda em quê:**

- O **repo é a fonte principal** para o que vira código ou entra no relatório
  (`docs/`, ADRs, contrato de API, cronograma).
- O **Notion é a ferramenta visual e de organização** do grupo: Kanban, status das
  tarefas e sub-sprints. O grupo atualiza o status lá, e o repo espelha.
- O Notion pode resumir. O que não pode divergir entre os dois: datas,
  responsáveis, status e escopo.

**Conteúdo que nasce no Notion:** a Laura estrutura a empresa (caracterização
etc.) pelo Notion. Quando o usuário pedir, ler a página no Notion e passar a
informação para o arquivo certo do repo (ex: Etapa 1 do Notion para
`docs/01-empresa-negocio.md`). Se o texto do Notion e o do repo forem diferentes,
mostrar a diferença e perguntar antes de sobrescrever o repo.

**Antes de criar uma nova seção** (em `docs/`, ADR, `project-management/` etc.),
sempre:

1. Ler no Notion o database "Cronograma das Sprints" (uma linha por tarefa, agrupada por sub-sprint) e o
   "Product Backlog" (com a visão Kanban). Ver se algo mudou: datas, status, itens
   novos, responsáveis.
2. Ler o `LOG.md`. Ver se alguma mudança recente do repo ainda não foi para o
   Notion, para `project-management/backlog.md` ou para `project-management/kanban.md`.
3. Ler o banco "Reuniões" (página "Histórico de Reuniões" no Notion). Ver se
   existe reunião com Status "Realizada" e "Decisões no repo" desmarcado. Se
   existir, passar as decisões para o repo (`docs/pendencias.md`, seção
   "Resolvidas", ou um ADR) antes de seguir.
4. Se achar diferença, listar para o usuário e atualizar o lado desatualizado
   antes de seguir. O Notion manda no status. O repo manda no conteúdo.

Links: Cronograma das Sprints = https://app.notion.com/p/0a38fdf23d9d8380a4488154cf081ccd,
Product Backlog = https://app.notion.com/p/ba5253085ae44776ae813c35c7c45324
e Histórico de Reuniões = https://app.notion.com/p/3e18fdf23d9d810681f2edbf1ecabe57

## Git: como trabalhar juntos

Regra do Alexandre (29/10/2026). Repositório: `PIM4SEM-Skycrew` no GitHub
(privado), branch principal `main`.

1. **`main` sempre funciona.** Ninguém trabalha direto nela. Ela só recebe
   mudanças por Pull Request (PR) no GitHub.
2. **Uma branch por tarefa**, com a frente no nome: `web/login-mfa`,
   `mobile/login`, `devops/dockerfile-api`.
3. **Começo do dia:** `git switch main`, `git pull`, depois voltar para a
   sua branch e trazer o que mudou: `git merge main`.
4. **Commits pequenos e frequentes**, com mensagem dizendo o que mudou (ex:
   "Tela de login do app com MFA"). `git push` da sua branch ao fim de cada
   parte, para não perder trabalho.
5. **Terminou uma parte:** abrir o PR para `main`. Se o PR só mexe na sua
   pasta, pode fazer o merge você mesmo. Se mexe em arquivo compartilhado
   (item 7), avisar o grupo antes do merge.
6. **Nunca** `git push --force`, nunca apagar a branch de outra pessoa,
   nunca editar o histórico da `main`.
7. **Arquivos de cada um:** cada pessoa mexe nas pastas da sua frente
   (tabela "Divisão de responsabilidades"). Arquivos compartilhados, com
   cuidado:
   - `LOG.md`: cada um adiciona a sua entrada no topo. Se der conflito,
     manter as duas entradas, a mais nova em cima.
   - `docs/api-contract.md`: só muda com acordo entre Alexandre e Vinícius,
     porque muda API, Web e Mobile juntos.
   - `docs/pendencias.md`, `project-management/`: editar só o seu item.
   - `database/migrations/`: nunca editar migration já aplicada. Antes de
     criar uma nova, fazer `git pull` da `main`, pegar o próximo número e
     avisar o grupo, para dois não criarem a mesma `0004_...`.
8. **Nunca vai para o Git:** `.env`, `user-secrets`, senha ou chave real,
   dado pessoal (ver "Dados fictícios"). Conferir com `git status` antes do
   commit.
9. **Claude:** commit e push só quando a pessoa pedir; antes de push, sempre
   `git pull` e conferir segredos.

## Log de sessões

Antes de começar qualquer tarefa neste projeto, leia `LOG.md` para saber o que já foi feito em sessões anteriores - isso evita retrabalho e decisões contraditórias.

Ao final de cada sessão em que algo relevante for decidido, criado ou alterado (não para leituras ou perguntas simples), adicione uma entrada nova no topo da lista em `LOG.md`, seguindo o formato já estabelecido no arquivo. Seja objetivo: 2-4 linhas bastam.

Se algo mudou no repo e ainda não foi para o Notion, `backlog.md` ou `kanban.md`, terminar a entrada com "Pendente no Notion: <o que falta>". É isso que a checagem "antes de criar uma nova seção" procura.

Nas entradas do `LOG.md`, identificar as pessoas só pelo nome e pelo papel (ex: "Alexandre (2ª pessoa)"). Nunca escrever e-mail, telefone ou outro dado pessoal (ver "Dados fictícios").

## Início do dia: ver as tarefas e ligar só o necessário

Regra do Alexandre (28/10/2026). Quando ele começar o dia:

1. **Ver o que fazer:** ler o `LOG.md` e a seção "Próxima sessão" do
   `docs/pendencias.md`. Resumir as tarefas do dia para o Alexandre.
2. **Dizer o que vai ligar, antes de ligar:** listar de forma explícita cada
   coisa e para qual tarefa ela serve, ex: "Vou ligar: Docker Desktop
   (`docker desktop start`); containers `skycrew-db` (banco) e
   `skycrew-mail` (Mailpit) com `docker compose up -d`, para o teste da API".
   Ligar só o que as tarefas do dia usam.
3. **Pedir permissão antes** de ligar algo fora da lista do dia ou que nunca
   foi ligado antes (ex: container novo, baixar imagem, rodar a API pela
   primeira vez com uma configuração nova). Instalar programa continua
   proibido: o Alexandre instala.
4. **Conferir e avisar:** depois de ligar, mostrar o que ficou rodando (ex:
   `docker ps` com os containers "healthy") e o que não subiu.

## Fim do dia: desligar tudo antes de encerrar

Regra do Alexandre (28/10/2026). Quando ele disser que o dia acabou, antes de
encerrar a sessão:

1. **Registrar:** entrada no `LOG.md` e tarefas do dia seguinte em
   `docs/pendencias.md` ("Próxima sessão").
2. **Desligar:** parar o que estiver rodando (API, Web, app, emulador) e os
   containers com `docker compose stop` em `devops/docker`. Nunca usar
   `docker compose down -v`: o `-v` apaga o banco. Depois fechar o Docker
   Desktop (`docker desktop stop`) e o WSL (`wsl --shutdown`).
3. **Conferir:** nenhum container rodando, nenhum processo `dotnet` ou
   `flutter` do projeto aberto, Docker Desktop fechado e WSL com tudo em
   "Stopped" (`wsl -l -v`). Mostrar o resultado ao Alexandre.
4. **Só então** encerrar o dia.

