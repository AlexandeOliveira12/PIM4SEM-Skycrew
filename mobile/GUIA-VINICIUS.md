# Guia de início - Vinícius (3ª pessoa): Mobile + DevOps

> Escrito em 29/10/2026 pelo Alexandre (2ª pessoa), com o Claude.
> Este guia **não substitui** nenhum arquivo do projeto. Ele é um mapa: diz
> o contexto, onde está cada coisa, o que já está pronto, o que falta decidir
> e as datas. O conteúdo de verdade continua nos arquivos citados aqui.
> Se algo aqui divergir de um desses arquivos, **o arquivo citado vale**.

## 0. Novidades de 02/11/2026 (ler primeiro)

1. **A API mudou, sem quebrar nada do app.** Ler em
   `../docs/api-contract.md` a parte **"Acréscimos de 02/11/2026"** (fim da
   seção "Notas da implementação"):
   - `GET /passageiros` e `GET /funcionarios` agora trazem também
     `usuarioId` e `statusConta`;
   - mudar a própria conta (desativar ou trocar o perfil) responde 409;
   - toda resposta da API traz cabeçalhos de segurança
     (`X-Frame-Options`, `X-Content-Type-Options`, CSP).
   Se o app usa um mock, acrescente os dois campos novos nele.
   Dúvida ou discordância: falar com o Alexandre antes de mudar o contrato.
2. **O Web (Blazor) ficou pronto** em `../web/src/SkyCrew.Web`
   (`https://localhost:5002`), com todas as telas obrigatórias testadas
   (resultados em `../docs/10-seguranca.md`, seção 5).
3. **O Docker e o pipeline já estão prontos (itens 20 e 21).** O
   Alexandre assumiu essa parte para você focar **só no mobile**. O
   `docker compose` agora sobe também a API e o Web; o pipeline é o
   `../devops/ci-cd/pipeline.sh`. Como rodar: seção 9. O que continua com
   você em DevOps: a proposta de nuvem e o texto do `../docs/08` (seção 6,
   decisão 5).

## 1. Para o Claude do Vinícius: ordem de leitura

Antes de qualquer tarefa, ler nesta ordem:

1. `../CLAUDE.md` - regras do projeto inteiro (dados fictícios, placeholders,
   Notion, `LOG.md`, Git). **Obrigatório.**
2. `../LOG.md` - as entradas mais recentes (topo), para saber o que já foi
   feito e não refazer.
3. Este guia.
4. `CLAUDE.md` desta pasta (`mobile/`) e `../devops/CLAUDE.md`.
5. Para a tarefa do momento, os arquivos indicados na seção 4 (mapa).

Regras de escrita que valem para todo `.md` do projeto: usar hífen (`-`),
nunca travessão longo; frases curtas e objetivas; placeholder no formato
`_(o que escrever, ex: exemplo concreto)_`.

## 2. Contexto geral em 1 minuto

- **PIM IV** (ADS, UNIP, 4º semestre): sistema + relatório ABNT para a
  **SkyCrew**, uma companhia aérea **fictícia**.
- **Frentes:** Web em Blazor + API REST em .NET (Alexandre), Mobile em
  Flutter + DevOps (Vinícius), Arquitetura e Banco SQL Server (Isaak),
  Negócio e gestão ágil (Laura).
- **Gestão:** Notion (Kanban, Cronograma, Reuniões) para status; o repo
  manda no conteúdo (`../CLAUDE.md`, seção "Notion e repositório").
- **Todo dado é fictício e marcado como fictício** (`../CLAUDE.md`, seção
  "Dados fictícios"). Ex: `ana.teste@skycrew.example`, CPF `000.000.000-01`,
  voo `SKY-1001`, aeronave `PR-SK01`. A tela de login do app precisa do aviso
  "Sistema acadêmico (PIM IV - UNIP). Todos os dados são fictícios."

## 3. Mapa da aplicação

```
 App Flutter (mobile/)                 Site Blazor (web/, a fazer)
   passageiro: login, cadastro,          funcionários: cadastros, reservas,
   voos, status, reserva                 dashboard, administração
          \                                 /
           \  HTTPS + cookies (JWT)        /
            v                             v
        API REST .NET 10  (web/src/SkyCrew.Api)   rotas em /api/v1
          |                          |
          v                          v
   SQL Server 2022              Mailpit (e-mail falso)
   container skycrew-db         container skycrew-mail
   (procedures, triggers)       códigos do MFA: http://localhost:8025
```

- O app **só fala com a API**, nunca com o banco.
- Login em 2 passos: senha -> código de 8 caracteres por e-mail (MFA). Os
  tokens vêm em **cookies**, não em header `Authorization: Bearer`. O app
  precisa de um cliente HTTP que guarde e reenvie cookies.
- No **emulador Android**, a API do computador é `https://10.0.2.2:5001`. Num
  celular físico não funciona: a API só escuta em `localhost`.

## 4. Onde procurar cada coisa

| Preciso de... | Arquivo |
|---|---|
| Rotas da API, JSON de entrada e saída, erros, cookies | `../docs/api-contract.md` (fechado em 12/10/2026) |
| Descrição automática de todas as rotas (para mock ou Postman) | `https://localhost:5001/openapi/v1.json` com a API rodando |
| Regras de negócio (RN-01 a RN-21), ex: cancelamento RN-08 | `../docs/regras-de-negocio.md` |
| Requisitos e telas do app (texto do relatório, Etapa 5) | `../docs/05-requisitos-mobile.md` |
| Contexto e convenções da pasta mobile | `CLAUDE.md` (desta pasta) |
| Autenticação, cookies e MFA (decisões) | `../architecture/decisions/0002-*.md` e `0003-metodo-mfa.md` |
| Ambiente em containers e nuvem (decisão) | `../architecture/decisions/0005-ambiente-local-e-nuvem.md` |
| Docker Compose atual (banco + Mailpit) | `../devops/docker/` (`docker-compose.yml`, `.env.exemplo`, `banco-inicializar.sh`) |
| Texto de DevOps e nuvem do relatório (Etapa 8) | `../docs/08-devops-nuvem.md` |
| Contexto da pasta DevOps | `../devops/CLAUDE.md` |
| Como rodar a API (variáveis, `user-secrets`, testes) | `../web/src/README.md` |
| Contas de teste (e-mails e perfis) | `../database/CLAUDE.md`, seção "Contas de teste" |
| Senha fictícia de teste e formatos de dados fictícios | `../docs/10-seguranca.md`, seção 1 |
| Checklist de segurança do mobile e do DevOps | `../docs/10-seguranca.md`, SEG-20 a SEG-25 e SEG-40 a SEG-44 |
| Decisões em aberto | `../docs/pendencias.md` (itens 1, 5 e 6 são seus) |
| Itens do backlog, escopo e status | `../project-management/backlog.md` e `kanban.md` (espelho do Notion) |
| Datas por sub-sprint | `../project-management/cronograma.md` |
| Referências ABNT (todo pacote novo entra aqui) | `../final-document/referencias.md` |
| Histórico do que foi feito | `../LOG.md` |

## 5. Situação em 29/10/2026

**Pronto (pode usar):**

- Contrato da API fechado (`../docs/api-contract.md`).
- API com 43 rotas obrigatórias e 74 testes (`../web/src/SkyCrew.Api`).
  **Validada com o banco de verdade em 29/10/2026:** login com MFA,
  cadastro e confirmação, reservas, lotação, cancelamentos (RN-08, RN-09),
  permissões e dashboard (ver `../LOG.md`).
- Banco: tabelas, procedures, triggers e dados de teste (`../database/`).
- Docker Compose com `db` (SQL Server) e `mail` (Mailpit), em
  `../devops/docker/`.

**Ainda não existe:**

- Nenhuma linha do app Flutter (`mobile/lib/` está vazia).
- ~~Dockerfiles da API e do Web~~ e ~~script de CI~~: prontos em 02/11/2026
  (seção 0).
- ~~Site Blazor~~ pronto em 02/11/2026 (ver seção 0).

No Notion (Cronograma), todas as suas tarefas a partir da 2.1 estão "Not
started" e com a data já vencida. Atualizar o status lá conforme for
avançando.

## 6. Decisões que você precisa tomar

Cada decisão tem onde registrar. Ao decidir, mover o item para "Resolvidas"
no `../docs/pendencias.md` com data e motivo.

| # | Decisão | Onde registrar | Observação |
|---|---|---|---|
| 1 | **Pacote Flutter que guarda e reenvia cookies** (pendência 1) | `CLAUDE.md` desta pasta (Convenções), ADR-0002 e `../docs/pendencias.md` | Os cookies ficam em pasta privada do app (SEG-20), ex: `getApplicationSupportDirectory`. Ex de combinação comum: `dio` + `dio_cookie_manager` + `cookie_jar` (`PersistCookieJar`). A escolha é sua. |
| 2 | **Convenções do mobile** (pendência 5): gerência de estado, pastas e lint | Seção "Convenções" do `CLAUDE.md` desta pasta | Ex: "Provider", "lib/features/<módulo>/", "flutter_lints". |
| 3 | **Mock ou API real** para desenvolver | `CLAUDE.md` desta pasta | A API já está pronta e validada. Com Docker e .NET na sua máquina, dá para ir direto na API real. Sem eles, mock a partir do `openapi/v1.json`. |
| 4 | **Certificado HTTPS no emulador** | `CLAUDE.md` desta pasta | O certificado de desenvolvimento não é confiável no emulador. `badCertificateCallback` só no modo debug, nunca na versão de entrega (SEG-21). |
| 5 | **Provedor de nuvem da proposta** (pendência 6) | `../docs/08-devops-nuvem.md` e `../devops/CLAUDE.md` | Só proposta no relatório (ADR-0005), com custos fictícios. Ex: "Azure, porque a stack é .NET + SQL Server". |
| 6 | **Textos em aberto do `docs/05`**: fluxo de navegação, autenticação, sincronização e rotas usadas | `../docs/05-requisitos-mobile.md` | É o texto do relatório (Etapa 5). |

Mudança no contrato da API: **não editar sozinho**. Combinar com o
Alexandre, porque muda a API e o Web juntos.

## 7. O que fazer, por ordem

Regra do grupo: fazer todos os itens **Obrigatório** antes de qualquer **Se
der tempo** (`../project-management/backlog.md`).

**Mobile - Obrigatório:**

1. Item 5 - Login (com o MFA e o aviso de dados fictícios na tela).
2. Item 8 - Cadastro de passageiro validado por segundo fator (nome social
   opcional, RN-20; nenhum campo de raça, etnia ou religião, RN-21).
3. Item 7 - Consulta de voo e status.
4. Item 10 - Reserva pelo app (o passageiro reserva para si).
5. Item 22 - Sincronização mínima: recarregar ao abrir a tela e ao puxar
   para baixo.

**DevOps - Obrigatório:** ~~itens 20 e 21~~ feitos pelo Alexandre em
02/11/2026 (Docker com API e Web, e `../devops/ci-cd/pipeline.sh`). Para
você fica só o texto da proposta de nuvem no `../docs/08`.

**Relatório:** `../docs/05` (Etapa 5) e `../docs/08` (Etapa 8). O Alexandre
monta o documento final com esse conteúdo.

**Se der tempo:** itens 11 (check-in e cartão de embarque), 16 (aviso de
direitos do passageiro), 17 (cultura do destino) e 24 (pipeline completo).

**Segurança:** testar SEG-20 a SEG-25 (mobile) e SEG-40 a SEG-44 (DevOps)
quando cada parte ficar pronta (`../docs/10-seguranca.md`).

## 8. Datas

| Data | O quê |
|---|---|
| 30/10/2026 | Fim da sub-sprint 3.2 (CI/CD e testes ponta a ponta). Marco: o Alexandre monta o documento final. |
| 31/10/2026 | Rodada completa de segurança (`../docs/10-seguranca.md`). |
| 01/11/2026 | **Meta interna:** código + relatório completos. |
| 31/10 a 06/11 | Buffer 1: revisão cruzada de código e relatório. |
| 07/11 a 14/11 | Buffer 2: plágio, ABNT, ajustes finais, envio. |
| **14/11/2026** | **Entrega oficial na UNIP.** Sem prorrogação e só pelo sistema da UNIP. |

O período depois de 31/10 é para revisão, não para terminar funcionalidade
(`../CLAUDE.md`, seção "Prazos").

## 9. Como rodar o ambiente na sua máquina

Atualizado em 02/11/2026: a API e o Web também rodam no Docker. Não precisa
mais de `dotnet run` nem de `user-secrets` para usar a API.

Instalar (você mesmo): Docker Desktop, .NET 10 SDK (para o certificado e o
pipeline), Flutter e Android Studio (emulador).

Primeira vez (dentro de `../devops/docker`):

1. Clonar o repositório e ligar os guardrails (seção 10).
2. Copiar `.env.exemplo` para `.env` e preencher: as 2 senhas do banco, as
   2 chaves da API (cada uma com `openssl rand -base64 48`) e a pasta do
   certificado (passo 4). O `.env` nunca vai para o Git (seção 12).
3. `dotnet dev-certs https --trust` (abre uma janela do Windows: "Sim").
4. `./certificado-exportar.sh` e copiar para o `.env` a linha
   `SKYCREW_CERTS_DIR=...` que ele mostra no final.
5. `docker compose up -d --build` (a primeira vez baixa as imagens e demora).
6. `./banco-inicializar.sh` (só na primeira vez: tabelas e dados de teste).
7. `docker ps`: os 4 (`skycrew-db`, `skycrew-mail`, `skycrew-api`,
   `skycrew-web`) devem aparecer como "healthy".

No dia a dia:

- Ligar: `docker compose up -d`. Desligar: `docker compose stop`.
  **Nunca** `docker compose down -v` (o `-v` apaga o banco).
- API: `https://localhost:5001/health` responde `{"status":"ok"}`.
  Descrição das rotas (para o mock): `https://localhost:5001/openapi/v1.json`.
- No app (emulador): base `https://10.0.2.2:5001/api/v1`.
- Web: `https://localhost:5002`. E-mails do MFA: `http://localhost:8025`.
- Entrar com uma conta de teste (`../database/CLAUDE.md`).
- Antes de enviar código: `bash devops/ci-cd/pipeline.sh` (da raiz do
  repo). Quando o app existir, ele também roda `flutter analyze` e
  `flutter test`.

Cuidados:

- No SSMS, conectar em `127.0.0.1,1433`, não `localhost` (o Windows tenta IPv6).
- As datas dos voos de teste são calculadas no dia em que o
  `banco-inicializar.sh` roda e vão "vencendo". Para testar regras de
  horário, criar voos novos pelo Web (perfil Operações ou Administrador).

## 10. Git e guardrails: como trabalhar sem sobrescrever

Regras completas no `../CLAUDE.md`, seção "Git e guardrails". Resumo:
**commit direto na `main`**, cada um só nas pastas da sua frente. Sua área
(`mobile`): `mobile/`, `devops/`, `docs/05-*` e `docs/08-*`. Arquivos
compartilhados (ex: `LOG.md`, `docs/pendencias.md`) passam com aviso.
Arquivos de outra frente e arquivos de regra (`CLAUDE.md` da raiz,
`.githooks/`, `.claude/`) são bloqueados no push.

O projeto tem **guardrails** que bloqueiam sozinhos, no Git e no Claude
Code: push forçado, `.env`, senha ou chave no código, e-mail que não é
`.example`, CPF que não é de teste, migration já aplicada editada, entre
outros. Se algo for bloqueado, **não contornar**: ler a mensagem e corrigir.

**Primeira vez (você roda, não o Claude):**

```bash
git clone https://github.com/AlexandeOliveira12/PIM4SEM-Skycrew.git SkyCrew
cd SkyCrew
git config --local core.hooksPath .githooks     # liga os guardrails do Git
git config --local skycrew.frente mobile        # diz qual é a sua área
bash .githooks/guardrails.sh verificar          # tudo deve sair [OK]
```

Dentro do Claude Code, rodar esses comandos com o prefixo `!` (ex:
`! git config --local skycrew.frente mobile`). O Claude é bloqueado de
rodá-los de propósito. Na primeira vez que abrir o Claude Code na pasta,
aceitar a confiança no projeto: é isso que liga os hooks do
`.claude/settings.json`.

**Todo dia:**

```bash
git pull --rebase                               # traz o que os outros enviaram
# ... trabalhar ...
git add mobile/ docs/05-requisitos-mobile.md    # só o que é seu, nunca .env
git commit -m "Tela de login do app com MFA"
git pull --rebase                               # de novo, logo antes do push
bash .githooks/guardrails.sh verificar
git push                                        # o pre-push confere tudo
```

Push recusado porque a `main` andou: `git pull --rebase` e `git push` de
novo. **Nunca** push forçado.

**Exceção combinada** (ex: precisa mudar um arquivo de outra frente e o
dono concordou): você mesmo roda `! SKYCREW_LIBERAR=1 git push` e registra
no `LOG.md` o que liberou e por quê. Segredo, `.env`, dado pessoal e push
forçado não têm liberação.

## 11. Detalhes que evitam dor de cabeça

Aprendidos no teste de ponta a ponta de 29/10/2026:

- **Código do MFA:** 8 letras maiúsculas e números (ex fictício:
  `K7XM4QPR`), não 6 dígitos. Teclado do campo: texto, não numérico.
- **Limite nas rotas `/auth/*`:** 20 pedidos por minuto por IP. Testando
  login várias vezes seguidas, a API responde 429; esperar 1 minuto.
- **Cookies:** `mfa_pendente` (entre senha e código), `access_token` (15
  min) e `refresh_token` (3 dias). Recebeu 401: chamar `POST /auth/refresh`
  uma vez e repetir o pedido; se o refresh também der 401, voltar ao login.
- **Erros:** toda resposta de erro é `{ "mensagem": "..." }`, já em
  português e pronta para mostrar ao usuário.
- **Respostas "genéricas" de propósito:** cadastro com CPF ou e-mail
  repetido responde 202 igual a um cadastro novo, e login errado responde
  401 genérico. É segurança (não revelar quem tem conta), não bug.
- **Reserva pelo app:** o passageiro não manda `passageiroId`; a API usa o
  passageiro logado (se mandar outro, é ignorado). Corpo:
  `{ "vooId": 1, "formaPagamento": "Pix" }`.
- **Cancelamento (RN-08):** o passageiro só cancela com mais de 24 h para a
  partida; com menos, a API responde 409 com a mensagem para falar com o
  atendimento. Mostrar essa mensagem na tela.
- **Conta "Pendente":** a `carla.teste@skycrew.example` está pendente de
  propósito (cadastro não confirmado). Ela não loga e não recebe reserva.
- **Pacote novo no `pubspec.yaml`:** adicionar a referência ABNT em
  `../final-document/referencias.md` na mesma hora (regra do
  `../CLAUDE.md`).

## 12. Segredos: o `.env` e as chaves

**Ninguém envia o `.env` para ninguém.** Cada pessoa cria o seu:

1. Copiar `devops/docker/.env.exemplo` para `devops/docker/.env`.
2. Trocar as duas senhas por senhas suas (8+ caracteres com maiúscula,
   minúscula, número e símbolo):
   - `SKYCREW_DB_SA_SENHA`: administrador do banco (SSMS e
     `banco-inicializar.sh`).
   - `SKYCREW_DB_APP_SENHA`: login `skycrew_app`, o único que a API usa. A
     **mesma** senha vai na conexão do `user-secrets` (seção 9, passo 4).
3. As chaves `Jwt:Chave` e `Mfa:ChaveHmac` também são geradas por você
   (comando no `../web/src/README.md`). Não precisam ser iguais às do
   Alexandre: cada máquina tem o seu banco e a sua API.

As senhas só existem na sua máquina, para o seu container. Nunca colocar
senha ou chave no Git, no Notion, no `LOG.md` ou em mensagem do grupo.
Quando o `api` entrar no `docker-compose.yml` (item 20), as chaves passam a
vir do `.env` também: acrescentar as variáveis novas no `.env.exemplo` com
valor fictício (ex: `SKYCREW_JWT_CHAVE=TrocarEstaChave...`).

## 13. Com quem falar

| Assunto | Pessoa |
|---|---|
| API, contrato, cookies, MFA, Git, relatório final | Alexandre (2ª pessoa) |
| Banco, procedures, arquitetura, ADRs | Isaak (4ª pessoa) |
| Notion, backlog, cronograma, textos de negócio | Laura (1ª pessoa) |
