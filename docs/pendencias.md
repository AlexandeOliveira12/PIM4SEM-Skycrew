# Pendências do Projeto

Lista de decisões que o grupo ainda precisa tomar. Atualizar conforme forem
resolvidas (mover para "Resolvidas" com a data e a decisão tomada). Quando uma
decisão mudar algo, atualizar o repo e o Notion juntos (ver a regra em
`CLAUDE.md`, seção "Notion e repositório").

Origem: o levantamento Notion x repositório de 20/09/2026 (`LER-IMPORTANTE.md`).
Os itens abertos daquele levantamento foram movidos para cá.

**Ordem:** do mais barato (menos energia) para o mais caro. O prazo de cada item
está na linha "Prazo". Atenção (12/10/2026): os itens 1, 4, 5, 6, 7, 8 e 9 já
passaram do prazo e travam o código. Os itens 8 (ER) e 9 (ADR-0001) travam o
`schema.sql`, o Web e o DevOps; os itens 4 e 7 travam o Mobile. Resolver
esses primeiro, mesmo estando no fim da lista.

## Em aberto

### Próxima sessão (depois de 13/11/2026) - Alexandre (2ª pessoa)

**Mudança de rumo (12/11):** o professor disse que o relatório **não tem
máximo de páginas**. Os cortes por tamanho pararam; a meta é a nota.

Relatório: a versão de trabalho é a `Relatorio/versions/v9-alexandre/`
(fora do Git), gerada pelo Claude a partir da v8 (= v7 = v6 + Prompt 4).
O que mudou e o passo a passo estão em `PASSOS-v9.txt` na mesma pasta; a
revisão da v8 (nota 8,9) está em `v8-alexandre/REVISAO-v8.txt`. Entrega: 14/11.

- [x] ~~Abrir a v9 no Word e gerar o PDF~~ - feito pelo Google Docs (v10
      e v11). **A versão final é a v11 do Google Docs** (PDF, 74 páginas),
      conferida página por página em 13/11: nota 9,5. A pasta
      `Relatorio/versions/` foi apagada pelo Alexandre em 13/11; ficaram
      `Relatorio/prints/` e `Relatorio/ferramentas/`.
- [ ] **Baixar do Google Docs o PDF final (e o .docx)** e guardar em
      `Relatorio/` antes de postar: não há mais cópia local.
- [ ] Opcional (layout, ~9,6): página 7 só com 2 linhas (encurtar 2 linhas
      da Introdução) e títulos A.4 e A.5 sozinhos no pé da página (ligar
      "Manter com o próximo" neles e no parágrafo logo abaixo).
- [ ] **Antes de postar:** decidir quem é o líder (só ele posta e monta o
      grupo na plataforma); **cópia impressa para o coordenador do PIM**
      (exigência do manual); checagem de plágio.
- [ ] **Avisar a Laura (1ª pessoa):** o relatório agora cita Salvador (BA)
      como destino (os prints mostram voos para lá), mas os `docs/01` a `03`
      ainda dizem só "Sudeste e Sul". E o `docs/10`, seção 6, cita a seção
      11.3 do relatório, que não existe mais.
- [ ] Opcional (código, área web): falha do B8 (respostas de erro sem os
      cabeçalhos de segurança), descrita mais abaixo.

**Histórico (02/11):** dia encerrado em 02/11/2026; ao voltar, ler o
`LOG.md` (entradas de 02/11) e esta lista.

**Feito em 02/11:** todas as telas obrigatórias do Web, testadas no navegador
e com 84 conferências de segurança; Docker com os 4 serviços (`db`, `mail`,
`api`, `web`) e pipeline mínimo (itens 20 e 21, assumidos do Vinícius);
Notion e repo alinhados; commits enviados (push com liberação, `LOG.md`).

**Para ligar o ambiente:** só o Docker Desktop e `docker compose up -d` em
`devops/docker` (a API e o Web agora sobem juntos, não precisa mais de
`dotnet run`).

**Atualização de 02/11 (noite):** o Vinícius (3ª pessoa) terminou o app
(itens 5, 7, 8, 10, 16 e 22; 17 só a parte do app). Revisão completa feita
e Notion atualizado pelo Claude (ver `LOG.md`). Todos os obrigatórios de
código estão prontos; o risco agora é o relatório.

**Continuar, nesta ordem:**

- [x] ~~Acompanhar o Vinícius no mobile~~ - feito em 02/11.
- [x] ~~Item 25 (segurança)~~ - feito em 02/11 (noite): todos os SEG
      registrados no `docs/10`, seção 5. Só o SEG-52 (conferir os prints)
      fica para a montagem do relatório.
- [x] ~~`docs/06` e ADR-0002~~ - escritos e aprovados pelo Alexandre em
      02/11 (noite); Cronograma "2.2 - Documentar a Etapa 6" "Done".
- [x] ~~Isaak: 2.1 e 2.2 do banco~~ - revisão confirmada (Alexandre,
      02/11); "Done" no Notion.
- [x] ~~Isaak: 3.1 Revisão da arquitetura e dos ADRs~~ - feita pelo
      Alexandre com o Claude em 02/11: cada ADR ganhou a seção
      "Conferência com o código (02/11/2026)".
- [x] ~~Laura (1ª pessoa), feitas pelo Alexandre: 3.1 Revisão final dos
      textos de negócio e 3.2 Consolidar indicadores e backlog~~ - feito em
      07/11: seção "Situação final" nos `docs/01`, `02` e `03` e Etapa 9
      escrita no `docs/09`; "Done" no Notion.
- [x] ~~**Relatório v2 revisado (08/11, nota 8,9; v1 era 8,6):**~~ -
      superado em 09/11: as duas v3 do grupo chegaram e a sem "(1)" virou
      a base; R$ 925,00 adotado; prints do Web e do Burp no Apêndice B.
      Seguir a "Próxima sessão (depois de 09/11)" acima. Texto antigo: a lista
      está em `Relatorio/versions/v2/REVISAO-v2.txt` (só na cópia do
      Alexandre, fora do Git). Faltam, com prioridade alta: prints das
      telas (SEG-52; os voos de teste podem precisar ser recriados antes)
      e R$ 500,00 (Tabela 4) x R$ 925,00 (Tabela 15). Próxima versão em
      `Relatorio/versions/v3/`. **Ao chegar a v3:** revisar seguindo
      `Relatorio/versions/CHECKLIST-v3.txt` item por item (só na cópia
      do Alexandre).
- [ ] **Prints novos para a v3 (08/11):** W1 a W5 e B1 a B6 (mais B7 e B10
      opcionais) **tirados e conferidos pelo Alexandre** e enviados ao grupo
      (ficam em `Relatorio/prints/`, fora do Git). Prints do app (A1 a
      A3) não entram nesta versão (decisão do grupo, passada pelo Alexandre
      em 08/11; **revista em 09/11:** a Etapa 5 do manual pede as telas do
      app, ver "Próxima sessão" acima). B9 não
      feito. Cada print tem uma ficha
      (o que aparece, contexto, onde entra, título e frase pronta) na
      seção 3 da `REVISAO-v2.txt`, com o texto pronto da seção nova 5.7
      (Burp Suite, R86).
- [ ] **Falha achada no print B8 (Alexandre, área web):** respostas de erro
      da API (400, 404, 409, 500) saem **sem os cabeçalhos de segurança**,
      porque o `UseExceptionHandler` (`Comum/TratamentoErros.cs`) limpa a
      resposta depois do middleware de cabeçalhos (`Program.cs`, linha 145).
      401 e 403 saem certos. Corrigir, ex: gravar os cabeçalhos em
      `Response.OnStarting`, criar um teste para um 409, rodar os testes,
      recriar a API e registrar no `docs/10` (seção 5). Até lá, o B8 não
      entra no relatório.
- [x] ~~**Relatório:** atenção ao ADR-0003. Os avisos por e-mail (código
      errado, conta bloqueada, troca de e-mail) e o código para trocar
      senha ou e-mail **não foram feitos** (item 23): no relatório, só como
      evolução futura.~~ - decidido em 09/11 (Alexandre): os itens "se der
      tempo" não feitos saem do relatório; o item 23 não aparece mais.
- [x] ~~Push com liberação~~ - feito pelo Alexandre em 02/11 (noite).
- [ ] **Voos de teste para a apresentação:** as datas da carga de teste
      vencem; criar voos novos pela API (ou pelo Web) perto da data da
      apresentação, sempre fictícios (ex: SKY-1009).
- [ ] **Relatório (Laura e Isaak começam, com o Alexandre):** montagem do
      documento final e Introdução (Cronograma 3.1 e 3.2, os 3 como
      responsáveis). Seguir o `final-document/CLAUDE.md`: estrutura, regras
      tiradas da nota 8 do PIM III (estilos do Word nos títulos, "Fonte:"
      em toda figura e tabela, citar as referências em cada capítulo) e o
      checklist "Antes de enviar". O PDF do PIM III fica só na cópia do
      Alexandre (`Relatorio/`, fora do Git: tem nome e RA do grupo).
- [ ] **Referências:** validar os links (25 de 83 marcados) e escrever a
      R46 (manual do PIM IV, título e ano da capa do PDF).
- [x] ~~`docs/10`, seção 6~~ - decidido em 07/11: seções 5.4 (Web e API),
      6.6 (app), 8.6 (banco) e 11.3 (limite conhecido), como na v1.
- [x] ~~**Se der tempo, nesta ordem:** troca de senha (23), cadastro de
      destinos (17), tripulação (18), despesas e dashboard financeiro (19),
      cadastro de passageiro pelo Administrativo (13). Cada um precisa
      primeiro da rota na API.~~ - decidido em 09/11 (Alexandre): não serão
      feitos nesta entrega ("a aplicação já cobre todos os obrigatórios") e
      saíram do relatório. Continuam no backlog (Apêndice C) como registro.
- [ ] **Apagar a branch `docs/guia-vinicius`** no GitHub (ainda existe): o
      Alexandre apaga pelo botão "Delete branch" no PR #1 (já juntado). O
      guardrail não deixa o Claude apagar branch remota.

Lembrete: a meta interna de 01/11 passou. O Buffer 1 vai até 06/11 e a
entrega oficial é em 14/11.

### Prioridade agora (26/10/2026)

10. **Validar a API e o banco num SQL Server de verdade** - Isaak (4ª pessoa)
    + Vinícius (3ª pessoa), com o Alexandre. A API (`web/src/SkyCrew.Api`) e os
    scripts (`database/`) foram escritos em 26/10, mas nunca rodaram com um
    banco: a máquina do Alexandre não tem SQL Server e ele decidiu não
    instalar nada nela. Os testes atuais (74 em 27/10/2026) não usam banco.
    - Decidir onde roda o primeiro teste: Docker do Vinícius (item 20) ou um
      SQL Server que alguém do grupo já tenha (ex: "Isaak roda no SQL Server
      Express da máquina dele").
    **28/10/2026:** decidido. O Alexandre instalou o Docker Desktop e o
    banco roda no container `skycrew-db` (`devops/docker/docker-compose.yml`).
    Os 4 scripts rodaram sem erro pelo `devops/docker/banco-inicializar.sh`
    (a carga de teste exige `sqlcmd -I`). Falta o teste de ponta a ponta com
    a API (abaixo).
    - Rodar os scripts na ordem do `web/src/README.md` (seção "Banco") e
      corrigir o que der erro (nova migration, nunca editar uma aplicada).
    - Testar de ponta a ponta: login com MFA, cadastro e confirmação,
      reservar até lotar (SKY-1003), cancelar conforme a RN-08, cancelar um
      voo e ver as reservas caírem (RN-09), dashboard.
    - Proposta em aberto (Alexandre decide): Claude escrever esses testes de
      ponta a ponta automáticos, que ficam desligados sem banco e rodam com
      `dotnet test` quando houver uma conexão configurada.
    Prazo: antes da rodada de segurança de 31/10 (`docs/10`).

### Custo baixo - conversa de alguns minutos

1. **Detalhes do ADR-0002** (autenticação) - Vinícius e Alexandre.
   - Vinícius: escolher o pacote Flutter que guarda e reenvia os cookies.
   - ~~Alexandre: dizer se o refresh token é outro JWT ou um valor guardado no
     banco, e o nome dos cookies.~~ Resolvido em 12/10/2026 (ADR-0003).
   - ~~Escrever as outras alternativas descartadas (ex: sessão tradicional,
     OAuth).~~ Resolvido em 12/10/2026 (ADR-0002).
   Falta só o pacote Flutter (Vinícius).
   **02/11/2026:** resolvido (ver "Resolvidas"). Falta o Isaak (4ª pessoa)
   trocar o placeholder do ADR-0002 (`architecture/`, área dele).
   Prazo: 02/10 (junto com o contrato de API) - **atrasado**.

2. **Quem escreve o rascunho de cada parte geral do relatório** - resolvido
   em 12/10/2026 (ver "Resolvidas"). Número mantido para não quebrar as
   referências.

3. **Etapa 9 e páginas espelho no Notion** - resolvido em 12/10/2026 (ver
   "Resolvidas"). Número mantido para não quebrar as referências aos itens
   seguintes.

### Custo médio - decisão técnica ou trabalho de escrita

4. **MFA e fluxo de autenticação** - resolvido em 12/10/2026 (ADR-0003, ver
   "Resolvidas"). Texto antigo abaixo, só como histórico.
   Alexandre (2ª pessoa) + Vinícius (3ª pessoa).
   - Escolher o método. Sugestão: código de 6 dígitos por e-mail (mais simples
     de fazer em Blazor e Flutter) ou app autenticador.
   - Escrever o fluxo completo em `docs/api-contract.md`: login, retorno "MFA
     necessário", `POST /api/auth/mfa`, refresh e logout.
   - O mesmo método valida o segundo fator do cadastro de passageiro. Falta a
     rota dessa validação no contrato.
   - Registrar a decisão em um ADR novo (0003).
   Prazo: 02/10 (Sub-sprint 1.2) - **atrasado**.

5. **Convenções de código e de nomes** - cada dono da frente. Preencher a seção
   "Convenções" do `CLAUDE.md` de `web/`, `mobile/` e `database/`. Banco e Web
   resolvidos em 12/10/2026; falta só o `mobile/` (Vinícius).
   **02/11/2026:** `mobile/` resolvido (ver "Resolvidas"). Item fechado.
   Prazo: sugerido até 03/10 (início da Sub-sprint 2.1, quando começa o código) -
   **atrasado**.

6. **Nuvem planejada e CI/CD** - Vinícius (3ª pessoa). Já decidido em
   12/10/2026 (ADR-0005, ver "Resolvidas"): tudo local em containers agora, e
   a nuvem como arquitetura planejada na Etapa 8. Falta:
   - Escolher o provedor da proposta (ex: Azure ou AWS) e escrever no `docs/08`
     os serviços, com custos fictícios.
   - ~~Decidir como o pipeline CI/CD funciona.~~ Resolvido em 12/10/2026 com
     o escopo: script local obrigatório (backlog 21) e pipeline completo se
     der tempo (backlog 24). Falta só o provedor da proposta.
   **02/11/2026:** resolvido (ver "Resolvidas"). Item fechado.
   Prazo: ambiente local até o fim da Sub-sprint 2.2 (16/10); proposta de
   nuvem e CI/CD na 3.2 (30/10).

7. **Endpoints do contrato de API (CRUD)** - resolvido em 12/10/2026
   (`docs/api-contract.md` fechado, ver "Resolvidas"). Texto antigo abaixo,
   só como histórico. Alexandre (2ª pessoa) + Vinícius (3ª pessoa).
   - Listar o CRUD de cada entidade: `/api/aeronaves`, `/api/rotas`,
     `/api/passageiros`, `/api/funcionarios`, e `PUT` e `DELETE` de voos e
     reservas. Dá para gerar a lista quase direto dos diagramas de classes.
   - Definir os filtros de busca de voos (origem, destino, data).
   - Completar Request/Response, Base URL, versionamento e a rota de refresh.
   - Escopo novo (12/10/2026): incluir as rotas de check-in e cartão de
     embarque, ex: `POST /api/reservas/{id}/checkin`, e do dashboard, ex:
     `GET /api/dashboard`.
   Prazo: 02/10 (Sub-sprint 1.2) - **atrasado**.

### Custo alto - trabalho de verdade

8. **Modelo de dados (ER)** - resolvido em 12/10/2026 (modelo lógico fechado,
    ver "Resolvidas"). Texto abaixo só como histórico.
    Isaak (4ª pessoa) vai remodelar o banco.
    Já decidido em 12/10/2026 (ver "Resolvidas"): Reserva x Voo, Usuários e
    perfis, padrão de nomes e Funcionário x Aeronave (tabela `Tripulacao`).
    **12/10/2026:** Claude escreveu o rascunho do modelo lógico completo (13
    tabelas, em `docs/07`, seção "Modelo lógico"), trocou o ER do Notion e
    criou os 4 diagramas de classes que faltavam (`Usuario`, `Destino`,
    `Despesa` e dashboard). Os 4 pontos em aberto foram decididos pelo
    Alexandre no mesmo dia (ver "Resolvidas"). Falta só o Isaak revisar o
    rascunho. Itens que o modelo cobre:
    - **Escopo novo (12/10/2026):** o ER precisa cobrir também (1) o
      check-in, ex: campos `checkin_em` (data e hora) e `codigo_embarque`
      (código único do cartão de embarque) na reserva; e (2) os gastos do
      dashboard financeiro, ex: tabela `despesa` (descricao, valor
      `decimal(10,2)`, data, categoria); e (3) o preço base da rota, ex:
      coluna `preco_base decimal(10,2)` em `rota` (ver RN-07 em
      `docs/regras-de-negocio.md`); e (4) o texto de cultura de cada cidade de
      destino (RN-19), ex: tabela `destino` (cidade, texto_cultura) ligada a
      `rota`; e (5) a coluna opcional `nome_social` em `passageiro` (RN-20),
      sem nenhuma coluna de raça, etnia ou religião (RN-21). As regras RN-01 a
      RN-21 desse arquivo
      também dizem quais procedures, triggers e índices o banco precisa.
    - **Onde guardar:** levar o ER do Notion para `docs/07-banco-dados.md` e
      `database/schema.sql`.
    - Já decidido e aplicado no ER do Notion: `valor` como `decimal` e `status`
      na reserva (ver "Resolvidas").
    Prazo: 02/10 (Sub-sprint 1.2) - **atrasado**.

9. **Arquitetura (ADR-0001), ORM e onde roda a API** - resolvido em
   12/10/2026 (ver "Resolvidas"). Texto antigo abaixo, só como histórico.
   Isaak (4ª pessoa).
    - **Camadas:** os diagramas do Notion mostram só Entidade + Service +
      Endpoints, com `AppDbContext` direto no Service. Escolher: (a) manter essa
      estrutura simples e justificar; ou (b) evoluir para camadas com repositório.
      Escrever o motivo no ADR-0001 (hoje vazio).
    - **Procedures/triggers x ORM:** a Etapa 7 exige procedures e triggers, e o
      `AppDbContext` sugere ORM. Sugestão: "leitura e escrita comum via EF Core;
      procedures e triggers só para regras críticas (cálculo de reserva, log de
      auditoria)". Registrar em ADR.
    - **Onde roda a API:** no mesmo projeto do Blazor ou em projeto separado.
      Escrever em `docs/04-requisitos-web.md`, seção "Arquitetura da aplicação".
    Prazo: 02/10 (Sub-sprint 1.2) - **atrasado**.

10. **Etapa 2** - Laura (1ª pessoa). Etapa 1 foi concluída (ver "Resolvidas").
    Falta a Etapa 2 (`docs/02`): problema a ser resolvido, objetivos da
    solução, público-alvo, proposta de valor, benefícios esperados e
    diferenciais competitivos. Também entra a seção "Modelo de negócio e
    viabilidade" (já criada em `docs/02`, com placeholder). A Laura estrutura
    no Notion (página "Etapa 2") e o conteúdo é copiado para o repo (ver
    `CLAUDE.md`).
    **12/10/2026:** resolvido, ver "Resolvidas".
    Prazo: 02/10 - **atrasado**, já passou.

## Resolvidas

- **02/11/2026 - Provedor da proposta de nuvem (item 6, Vinícius):**
  Microsoft Azure, porque a solução já é .NET + SQL Server e o Azure tem
  serviço gerenciado para cada peça. Proposta no `docs/08`: Container Apps
  (API e Web), Container Registry, SQL Database, Communication Services
  (e-mail do MFA), Key Vault e Monitor/Application Insights, com custos
  fictícios (R$ 925,00 por mês, valor fictício) e regra de escala. Só
  proposta (ADR-0005): nada foi criado no Azure. Registrado também no
  `devops/CLAUDE.md` e no `referencias.md` (R64 a R69).
- **02/11/2026 - Pacote de cookies e convenções do mobile (itens 1 e 5,
  Vinícius):** `dio` + `dio_cookie_manager` + `cookie_jar`
  (`PersistCookieJar`) na pasta privada do app (`path_provider`, SEG-20),
  porque o `dio` tem interceptador pronto para o "401 -> refresh -> repete"
  do ADR-0003; estado com `provider` (simples e citado na documentação do
  Flutter, cabe no prazo); pastas `lib/core/` e `lib/features/<módulo>/`;
  lint `flutter_lints`. Desenvolvimento direto na API real do Docker (sem
  mock) e certificado de desenvolvimento aceito só em debug (SEG-21).
  Registrado no `mobile/CLAUDE.md` (Convenções) e no `referencias.md`
  (R31, R32, R60 a R63). Falta o Isaak (4ª pessoa) atualizar o ADR-0002.
- **12/10/2026 - Alternativas do ADR-0002 (parte do item 1):** sessão
  tradicional no servidor (descartada: a API guardaria estado, contra o
  ADR-0005) e OAuth com provedor externo (descartado: serviço de fora, sem
  cadastro próprio com CPF e complexo demais para o prazo).
- **12/10/2026 - Tipo de Blazor e pastas do Web (parte do item 5):** Blazor
  WebAssembly, para o navegador cuidar dos cookies `HttpOnly` da API (CORS
  com credenciais na API). Pastas `Pages/`, `Components/`, `Services/` e
  `Models/`. Registrado no ADR-0001 (item 3) e no `web/CLAUDE.md`.
- **12/10/2026 - Ambiente e nuvem (parte do item 6, ADR-0005):** o
  desenvolvimento roda local em containers (Docker Compose com `api`, `web`,
  `db` e `mail`). A Etapa 8 documenta a infraestrutura de nuvem como
  arquitetura planejada para evolução futura, e o código segue regras para
  subir para a nuvem sem reescrita (configuração por variável de ambiente, API
  sem estado, `GET /health`, logs na saída padrão).
- **12/10/2026 - MFA e sessão (antigo item 4, ADR-0003):** código de 8
  caracteres (letras maiúsculas e números) por e-mail, enviado para uma caixa
  de e-mail falsa local; pedido em todo login, na confirmação de conta e em
  ações sensíveis (trocar senha ou e-mail); sessão mantida pelo refresh token
  (3 dias, trocado a cada uso), então o usuário só faz login de novo depois de
  sair; refresh token aleatório com hash no banco e cancelamento efetivo no
  logout. Regras de segurança baseadas no OWASP Multifactor Authentication
  Cheat Sheet.
- **12/10/2026 - Contrato de API (antigo item 7):** `docs/api-contract.md`
  fechado: prefixo `/api/v1` (novas versões depois, se precisar), nada é
  excluído (voo e reserva mudam de status, os outros cadastros têm `Ativo`),
  `PUT` nos cadastros e rotas próprias para mudanças pontuais, busca de voos
  com filtros opcionais (origem, destino, data, status), paginação em voos e
  reservas, rotas `/me` e `/minhas` sempre validadas pelo usuário do token
  (404 para registro de outra pessoa), datas em ISO 8601 UTC e Base URL local.
- **12/10/2026 - Funcionário x Aeronave (Alexandre):** opção (b). Tabela
  `Tripulacao` (Id, VooId, FuncionarioId, Funcao), funcionário escalado por
  voo (N:N), sem `AeronaveId` no `Funcionario`. Motivo e opções descartadas
  em `docs/07`, seção "Relacionamentos"; regra RN-22. Tela "Tripulação do
  voo" no Product Backlog (item 18, prioridade Baixa).
- **12/10/2026 - Decisões de banco e arquitetura (Alexandre; Isaak revisa):**
  (1) Voo -> Reserva é 1 para N; (2) tabela `Usuario` (e-mail, hash da senha,
  perfil, status `Pendente`/`Ativo`/`Bloqueado`, dados do MFA) com os 7 perfis
  da RN-16; (3) nomes em PascalCase no singular, chave sempre `Id`; (4)
  camadas com Repository (ADR-0001); (5) API em projeto separado do Blazor
  (ADR-0001); (6) EF Core nos cadastros e procedures/triggers nas regras
  críticas (ADR-0004); (7) mudanças no banco em arquivos SQL numerados em
  `database/migrations/` (ADR-0004). Registrado em `docs/07`, `docs/04`,
  `database/CLAUDE.md` (item 5 resolvido para o banco) e nos ADRs 0001 e 0004.
  Procedures com prefixo `usp_` (não `sp_`). Funcionário x Aeronave foi
  decidido logo depois (ver acima).
- **12/10/2026 - Etapas 2 e 3 concluídas (antigo item 10):** a Laura escreveu
  as duas no Notion em 12/10/2026. O texto dela virou a base de `docs/02` e
  `docs/03`, passado para a forma impessoal e com ajustes aprovados pelo
  Alexandre: check-in digital e "Modelo de negócio e viabilidade" (Business
  Model Canvas + viabilidade com valores fictícios, retorno em cerca de 8
  meses) na Etapa 2; aviso de direitos do passageiro, nome social (RN-20),
  ocorrências de discriminação como processo do Atendimento fora do sistema,
  campanhas em datas comemorativas como processo de marketing fora do
  sistema e nenhum dado de raça, etnia ou religião no banco (RN-21) na Etapa
  3. O indicador de diversidade no dashboard foi retirado. Notion e repo têm
  o mesmo texto.
- **12/10/2026 - Contrato de API e modelo lógico fechados (antigo item 8):**
  o `docs/api-contract.md` foi dado como fechado e revisado, e o modelo
  lógico do `docs/07` (13 tabelas) foi fechado pelo Alexandre. Com isso, a
  Sub-sprint 1.2 ficou com todas as tarefas Done no Notion e os itens 2 e 3 do
  Product Backlog foram para "Concluído". Próximo passo do banco: o
  `schema.sql` (Isaak).
- **12/10/2026 - Escopo do código (Alexandre):** campo "Escopo" no Product
  Backlog (Notion e `backlog.md`). Obrigatório: itens 1 a 16 (o 15 só com a
  operação + vendas e receitas), 20 (Docker local), 21 (pipeline mínimo) e 22
  (sincronização mínima). Se der tempo: 17 (cultura do destino), 18
  (tripulação), 19 (gastos, resultado e despesas), 23 (troca de senha e
  e-mail + avisos) e 24 (pipeline completo). O que não for feito continua no
  relatório como evolução futura. Marcado também em `docs/04`, `docs/05`,
  `docs/08` e no contrato ("Escopo das rotas").
- **12/10/2026 - 4 pontos do modelo lógico (Alexandre):** (1) Rota ligada
  ao Destino por `DestinoId` (contrato ajustado: `POST`/`PUT /rotas` recebem
  `destinoId`); (2) `FormaPagamento` = `Pix`, `Cartão de crédito`,
  `Cartão de débito` (fictícios); (3) voo único por (`Numero`,
  `HorarioPartida`); (4) usuário no log via `SESSION_CONTEXT` (ADR-0004).
- **12/10/2026 - Relatório final (antigo item 2):** o Alexandre (2ª pessoa)
  monta o relatório final e escreve os rascunhos das partes gerais
  (Introdução, Conclusão, Resumo/Abstract e Referências). Ele também aprova os
  rascunhos das Etapas 2 e 3. Substitui a decisão de 20/09 ("todos juntos").
  Atualizados: `final-document/CLAUDE.md`, `cronograma.md` (3.1, 3.2 e marco
  de 30/10), `docs/09` e as sub-sprints 3.1 e 3.2 no Notion.
- **12/10/2026 - Organograma:** entra no relatório como Figura 1, na seção
  "Estrutura organizacional". Imagem baixada do Notion para
  `final-document/figuras/organograma-skycrew.jpeg`.
- **12/10/2026 - Recursos da Etapa 3:** aviso de direitos do passageiro (ANAC
  400/2016) e cultura dos destinos entram no Product Backlog (itens 16 e 17,
  regras RN-18 e RN-19). Pedido de assistência especial na reserva não entra.
- **12/10/2026 - Dados fictícios:** todo dado do projeto (valores, nomes,
  CPFs, prefixos, e-mails etc.) é explicitamente fictício e marcado como tal.
  Regra no `CLAUDE.md`, seção "Dados fictícios".
- **12/10/2026 - Escopo:** tudo que o `docs/01` promete entrou no Product
  Backlog (itens 10 a 15: reserva pelo app, check-in com cartão de embarque,
  consulta de voos no Web, cadastro de passageiros no Web, controle de
  funcionários com permissões e dashboard financeiro). O programa de
  fidelidade saiu do escopo (repo e Notion). Prioridades dos itens novos
  sugeridas por Claude, falta o grupo confirmar.
- **12/10/2026 - Sub-sprint 1.1:** trabalho da Laura validado (Etapa 1
  completa). Marcada como "Done" no Notion e item 1 do Product Backlog como
  "Concluído". O checklist da página "Etapa 1" foi marcado e o erro
  "Seguimento" virou "Segmento".
- **12/10/2026 - Etapa 9 e páginas espelho no Notion (antigo item 3):** a
  página "Etapa 9" ganhou a seção "Onde fica cada artefato", que aponta para o
  repo (Sprint Backlog, Indicadores, Definição das entregas e Metodologia). A
  página "API" ganhou um aviso dizendo que a fonte principal é
  `docs/api-contract.md`. O database "Cronograma das Sprints" ganhou a coluna
  "Responsável", preenchida com as 4 pessoas em todas as sub-sprints (pelo
  cronograma, todos têm tarefa em todas).
- **12/10/2026 - Git:** o projeto vai ter um repositório git remoto, mas ele
  só sobe depois que boa parte do que está atrasado estiver alinhado. Quem
  decide a hora é o Alexandre. Até lá, nada é enviado para fora (corrigido no
  mesmo dia: antes estava "fica só local").
  **28/10/2026:** o repositório remoto já existe e o grupo faz commits nele
  (informado pelo Alexandre).

- **25/09/2026 - Etapa 1 (Caracterização da organização):** a Laura escreveu o
  conteúdo completo na página "Etapa 1" do Notion (segmento de atuação,
  produtos/serviços, estrutura organizacional, principais processos,
  problemas identificados, oportunidades de melhoria e resultado esperado).
  Copiado para `docs/01-empresa-negocio.md` em 11/10/2026. O organograma entra
  como figura (decidido em 12/10/2026).
- **20/09/2026 - Autenticação:** JWT em cookies (`Secure`, `HttpOnly`,
  `SameSite=Lax`) para Web e Mobile. Não usar `Authorization: Bearer`. Registrado
  no ADR-0002 (status Aceito).
- **20/09/2026 - Documento final (substituída em 12/10/2026, ver acima):** o relatório é montado por todos juntos (Laura,
  Alexandre, Vinícius e Isaak). Não há um único responsável.
- **20/09/2026 - Orientador:** Breno Oliveira.
- **20/09/2026 - Backlogs:** renomear e separar. No Notion, o database "Backlog do
  Projeto" virou "Cronograma das Sprints" e foi criado o "Product Backlog" (9
  itens). No repo, `cronograma.md` e `backlog.md` são espelhos de cada um.
- **20/09/2026 - Formato de erros:** sempre o código HTTP mais adequado, com um
  JSON `{ "mensagem": "..." }` genérico, sem campo `codigo`. Nunca expor stack
  trace. Ver `docs/api-contract.md`.
- **20/09/2026 - Status do voo:** `Programado`, `Embarque`, `Atrasado`,
  `Cancelado`, `Concluído`.
- **20/09/2026 - Validade do token:** JWT de 15 minutos e refresh token de 3 dias.
- **20/09/2026 - Kanban:** feito no Notion (visão "Kanban" do "Product Backlog").
  Só organizar visualmente.
- **20/09/2026 - Valor em reais:** `decimal(10,2)`, nunca `float`.
- **20/09/2026 - Reserva:** tem só status (`Confirmada`, `Cancelada`, valores
  confirmados pelo grupo). Assento fica de fora por enquanto.
- **20/09/2026 - Tela de reservas no Web:** o atendente reserva pelo Web.
- **20/09/2026 - Cadastro de passageiro:** feito pelo app, com endpoint público
  (`POST /api/auth/cadastro`, nome de rascunho) e sempre validado por segundo
  fator.
- **20/09/2026 - Prioridades no Product Backlog:** cadastro no app = Alta, tela de
  reservas no Web = Média (confirmadas pelo grupo).
- **20/09/2026 - Buffer:** começa em 31/10 (Buffer 1). O texto do `CLAUDE.md` foi
  corrigido.
- **20/09/2026 - Organização:** `LOG.md` reordenado; página "Log de tarefas" do
  Notion renomeada para "Etapas"; sub-sprint 1.1 marcada como em andamento (a
  tarefa da Laura segue "A fazer", ela será avisada); objetivos geral e
  específicos copiados para `docs/02`.
- **20/09/2026 - Páginas do Notion:** "Diagramas" (vazia) apagada; "Fluxo do
  Programa" renomeada para "Descrição da aplicação". As 2 páginas do PIM III na
  lixeira foram excluídas de vez pelo usuário.
- **20/09/2026 - Sub-sprints no Notion:** ficam no Notion, porque o grupo enxerga
  melhor lá. O Notion pode resumir o cronograma do repo, mas datas, responsáveis
  e status não podem divergir. Regra criada no `CLAUDE.md`: antes de criar uma
  nova seção, ler as sub-sprints e o backlog no Notion e o `LOG.md`.
- **20/09/2026 - Fonte da verdade:** o repo é a principal. O Notion é a
  ferramenta visual e de organização. A Laura estrutura o negócio no Notion e o
  conteúdo é copiado para o repo. Regra no `CLAUDE.md`.
- **20/09/2026 - Etapas 3 e 6 no cronograma:** incluídas na Sub-sprint 2.2
  (Laura conclui a Etapa 3 e documenta a Etapa 6), no cronograma e no Notion.
- **20/09/2026 - Modelo de negócio e viabilidade:** seção criada em
  `docs/02-planejamento-solucao.md`, com placeholder. A Laura escreve o conteúdo.
- **20/09/2026 - Dashboard do Web:** 4 indicadores iniciais (voos do dia,
  reservas por voo, voos atrasados ou cancelados, passageiros cadastrados), com
  espaço para adicionar mais. Ver `docs/04-requisitos-web.md`.
