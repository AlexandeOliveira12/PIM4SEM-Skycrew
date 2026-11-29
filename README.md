# SkyCrew - PIM IV

> [!IMPORTANT]
> **TRABALHO ACADÊMICO.** Projeto Integrado Multidisciplinar IV (PIM IV) feito
> por um grupo de alunos do **4º semestre do curso de Análise e
> Desenvolvimento de Sistemas da UNIP (Universidade Paulista)**, em 2026.
> Não é um produto comercial e não tem ligação com nenhuma companhia aérea.

> [!CAUTION]
> **TODOS OS DADOS SÃO FICTÍCIOS.** A **SkyCrew não existe**: é uma companhia
> aérea inventada para o trabalho. Nomes, CPFs, e-mails, telefones, voos,
> aeronaves, valores e senhas foram criados para os testes e **não pertencem a
> nenhuma pessoa ou empresa real**. Os CPFs seguem a sequência de teste
> `000.000.000-01`, `000.000.000-02`... e os e-mails usam o domínio reservado
> `.example`, que não recebe mensagens.

> [!WARNING]
> **USO SÓ PARA ESTUDO, NO SEU COMPUTADOR.** O sistema foi feito para rodar
> localmente (`localhost`) e **não deve ser publicado na internet** nem usado
> com dados reais. As senhas e chaves de teste deste repositório são públicas
> e servem só para demonstração. Nunca cadastre dados verdadeiros (seus ou de
> outra pessoa).

## Sobre o trabalho

Tema do PIM IV: *"Desenvolvimento e Implantação de uma Solução Tecnológica
Corporativa Integrada para Apoiar a Transformação Digital de uma Empresa"*.

O grupo desenvolveu e documentou uma solução para a SkyCrew com:

- **Sistema Web** (Blazor, .NET 10): login com segundo fator por e-mail,
  dashboard, cadastros (aeronaves, voos, rotas, passageiros), reservas feitas
  pelo atendente, controle de funcionários e área administrativa.
- **API REST** (ASP.NET Core): usada pelo Web e pelo app.
- **App do passageiro** (Flutter): cadastro com segundo fator, consulta de
  voos e status, horários, dados da viagem e reservas.
- **Banco de dados** (SQL Server): tabelas, procedures, triggers e dados de
  teste.
- **Infraestrutura** (Docker Compose): API, Web, banco e uma caixa de e-mail
  falsa (Mailpit) rodando em containers, mais o pipeline de CI/CD planejado.
- **Relatório acadêmico** em normas ABNT, alimentado pelos arquivos de `docs/`.

### Grupo

| Integrante | Responsabilidade |
|---|---|
| Laura (1ª pessoa) | Negócio da SkyCrew, planejamento, responsabilidade social e gestão ágil |
| Alexandre (2ª pessoa) | Sistema Web, API, segurança e montagem do relatório |
| Vinícius (3ª pessoa) | App mobile e infraestrutura (DevOps) |
| Isaak (4ª pessoa) | Arquitetura de software e banco de dados |

## Como utilizar

O sistema roda **só no seu computador** (todos os serviços ficam em
`127.0.0.1`, ninguém de fora acessa). Os comandos abaixo foram testados no
Windows com o Git Bash.

### 1. Instalar

- [Git](https://git-scm.com/) (com o Git Bash, no Windows).
- [Docker Desktop](https://www.docker.com/products/docker-desktop/): sobe o
  banco, a API, o Web e o Mailpit.
- [.NET SDK 10](https://dotnet.microsoft.com/download): necessário para gerar
  o certificado HTTPS local (e para rodar os testes).
- Só para o app: [Flutter](https://docs.flutter.dev/get-started/install)
  (Dart 3.13 ou mais novo) e o Android Studio com um emulador Android.

### 2. Baixar o projeto

```bash
git clone <endereço deste repositório> SkyCrew
cd SkyCrew/devops/docker
```

### 3. Criar o arquivo de configuração (`.env`)

```bash
cp .env.exemplo .env
```

Abrir o `.env` e trocar os valores:

- `SKYCREW_DB_SA_SENHA` e `SKYCREW_DB_APP_SENHA`: duas senhas diferentes, com
  8 ou mais caracteres, maiúscula, minúscula, número e símbolo, sem `;`.
- `SKYCREW_JWT_CHAVE` e `SKYCREW_MFA_CHAVE`: duas chaves diferentes, com 32
  caracteres ou mais. Gerar cada uma com `openssl rand -base64 48`.
- `SKYCREW_CERTS_DIR`: preencher no passo 4.

> [!WARNING]
> O `.env` fica **só no seu computador** e nunca vai para o Git (o
> `.gitignore` já impede). Não envie esse arquivo por mensagem nem reaproveite
> nele uma senha que você usa em outro lugar.

### 4. Gerar o certificado HTTPS local

```bash
dotnet dev-certs https --trust     # no Windows, clicar em "Sim" na janela
./certificado-exportar.sh
```

O script mostra no final a linha `SKYCREW_CERTS_DIR=...`. Copiar essa linha
para o `.env`.

### 5. Subir o sistema

```bash
docker compose up -d --build       # a primeira vez demora alguns minutos
./banco-inicializar.sh             # só na primeira vez: cria o banco e os dados de teste
```

Conferir com `docker ps`: os containers `skycrew-db`, `skycrew-mail`,
`skycrew-api` e `skycrew-web` devem aparecer (o banco e a API como
"healthy").

### 6. Acessar

| O que | Endereço |
|---|---|
| Sistema Web | https://localhost:5002 |
| API | https://localhost:5001 |
| Caixa de e-mail falsa (Mailpit) | http://localhost:8025 |

> [!CAUTION]
> **Contas de teste fictícias.** As contas abaixo existem só no banco local
> criado pelo `./banco-inicializar.sh`. A senha é pública de propósito, para
> a demonstração. Não use essa senha em nenhum outro sistema.

Senha de todas: `TesteSkyCrew@2026`.

| Perfil | E-mail |
|---|---|
| Administrador | `admin.teste@skycrew.example` |
| Atendente | `atendente.teste@skycrew.example` |
| Operações | `operacoes.teste@skycrew.example` |
| Administrativo | `administrativo.teste@skycrew.example` |
| Financeiro | `financeiro.teste@skycrew.example` |
| Diretoria | `diretoria.teste@skycrew.example` |
| Passageiro (app) | `ana.teste@skycrew.example` |

> [!NOTE]
> Depois da senha, o sistema pede um **código de segundo fator**. Ele **não
> vai para nenhum e-mail real**: o Mailpit é uma caixa de e-mail falsa que
> só existe no seu computador. Abrir http://localhost:8025 e copiar o código
> de lá.

### 7. App do passageiro (opcional)

Com o sistema rodando (passo 5) e o emulador Android aberto:

```bash
cd mobile
flutter pub get
flutter run
```

O app acessa a API em `https://10.0.2.2:5001` (é assim que o emulador enxerga
o seu computador). Entrar com uma conta de passageiro, ex:
`ana.teste@skycrew.example`. Mais detalhes em `mobile/README.md`.

### 8. Rodar os testes automáticos (opcional)

```bash
dotnet test web/src/SkyCrew.sln    # API: regras e segurança, sem precisar do banco
cd mobile && flutter test          # app
```

### 9. Desligar

```bash
cd devops/docker
docker compose stop
```

Os dados continuam salvos para a próxima vez (`docker compose up -d` liga de
novo).

> [!WARNING]
> **Não usar `docker compose down -v`**: o `-v` apaga o banco, e aí é
> preciso repetir o `./banco-inicializar.sh`.

## Estrutura do repositório

| Pasta | O que tem |
|---|---|
| `web/` | API e sistema Web em .NET (detalhes em `web/src/README.md`) |
| `mobile/` | App do passageiro em Flutter |
| `database/` | Scripts do banco (tabelas, procedures, triggers e dados de teste) |
| `architecture/` | Decisões de arquitetura (ADRs) |
| `devops/` | Containers (Docker Compose) e pipeline de CI/CD |
| `docs/` | Conteúdo de cada etapa do PIM (negócio, requisitos, segurança etc.) |
| `project-management/` | Backlog, sprints, cronograma e kanban |
| `final-document/` | Base do relatório acadêmico (ABNT) e referências |

Contexto completo do projeto, regras do grupo e decisões: `CLAUDE.md` e
`LOG.md`.

---

> [!IMPORTANT]
> **Sistema acadêmico (PIM IV - UNIP). Todos os dados são fictícios.**
> Qualquer semelhança com pessoas, empresas, voos ou aeronaves reais é mera
> coincidência. As leis e normas citadas (ex: LGPD, resoluções da ANAC,
> OWASP) são reais, porque são referências do trabalho.
