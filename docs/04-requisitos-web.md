# Requisitos - Sistema Web (Blazor)

**Responsável:** Alexandre (2ª pessoa)
**Etapa do manual:** Etapa 4 - Desenvolvimento da solução Web
**Disciplina aplicada:** Desenvolvimento Web com .NET

> Preencher cada seção conforme as telas/funcionalidades forem definidas.
> Ver `docs/api-contract.md` para o contrato de API compartilhado com o mobile.

## Telas

Escopo decidido em 12/10/2026 e cortado de novo em 26/10/2026
(`project-management/backlog.md`): as telas marcadas com **(se der tempo)**
só são feitas depois de todas as outras.

- Login
- Dashboard
- Cadastro de aeronaves
- Cadastro de voos
- Tripulação do voo (Operações escala os funcionários de cada voo, RN-22) **(se der tempo)**
- Cadastro de rotas
- Cadastro de passageiros/clientes pelo Administrativo (com campo opcional de
  nome social, RN-20; sem campos de raça, etnia ou religião, RN-21) **(se der
  tempo, item 13)**; até lá, o passageiro se cadastra pelo app e o atendente
  só busca o passageiro (`GET /passageiros`) para fazer a reserva
- Reservas (o atendente cria e consulta reservas de passageiros pelo Web)
- Controle de funcionários (permissões só pelos 7 perfis fixos da tabela
  `Usuario`; não há tela para montar permissões, corte de 26/10/2026)
- Consulta de voos
- Área administrativa
- Cadastro de destinos com o texto de cultura (RN-19) **(se der tempo)**; até
  lá, os destinos vêm dos dados de teste fictícios
- Cadastro de despesas (RN-17) **(se der tempo)**
- Troca de senha e de e-mail com código (ADR-0003) **(se der tempo)**

## Dashboard

**Versão obrigatória (corte de 26/10/2026):** só 4 números, cada um em um
card: voos do dia, voos atrasados ou cancelados, vendas do período e
receitas. Os outros indicadores abaixo são se der tempo.

Indicadores iniciais. Todos usam dados que já existem no banco:

- **Voos do dia** - quantos voos têm partida hoje.
- **Reservas por voo** - quantas reservas cada voo tem.
- **Voos atrasados ou cancelados** - quantos voos estão com esses status.
- **Passageiros cadastrados** - total de passageiros no sistema.

Indicadores financeiros (escopo incluído em 12/10/2026, vindo do `docs/01`):

- **Vendas do período** - quantas passagens (reservas confirmadas) foram
  vendidas.
- **Receitas** - soma dos valores das reservas confirmadas no período.
- **Gastos** - soma das despesas da empresa no período (tabela `Despesa`)
  **(se der tempo, backlog item 19)**.
- **Resultado do período** - receitas menos gastos **(se der tempo, backlog
  item 19)**.

Regra de expansão: cada indicador é um bloco (card) independente. Adicionar um
indicador novo não deve exigir mexer nos outros.

_(adicionar os novos indicadores quando o grupo decidir, um por linha: nome - o
que mostra - de onde vem o dado, ex: "Ocupação por voo - reservas divididas pela
capacidade da aeronave - tabelas Reserva e Aeronave")_

## Arquitetura da aplicação

Decidido em 12/10/2026 (ADR-0001):

- **Dois projetos separados:** `SkyCrew.Web` (Blazor WebAssembly, só as
  telas, roda no navegador) e `SkyCrew.Api` (ASP.NET Core Web API). O Blazor
  chama a API por HTTP, do mesmo jeito que o app Mobile, e o navegador cuida
  dos cookies de login.
- **Camadas dentro da API:** Endpoints -> Services (regras de negócio) ->
  Repositories (acesso ao banco) -> SQL Server, com as Entities usadas por
  todas. Cada Repository tem uma interface (ex: `IVooRepository`), entregue
  ao Service por injeção de dependência.
- **Acesso ao banco:** EF Core nos cadastros comuns e procedures nas regras
  críticas (ADR-0004).

## APIs REST

_(ver docs/api-contract.md)_

## Autenticação

Seguir ADR-0002 (../architecture/decisions/0002-estrategia-autenticacao-seguranca.md)
para configuração de cookies e tratamento do JWT no cliente Blazor, e o
ADR-0003 (../architecture/decisions/0003-metodo-mfa.md) para o MFA por e-mail
(código de 8 caracteres) e a sessão. Rotas em `docs/api-contract.md`, seção
"Autenticação".

## Segurança

Já decidido (ADRs 0002, 0003 e 0005 e o contrato de API):

- HTTPS obrigatório no Web e na API.
- JWT em cookies `Secure`, `HttpOnly` e `SameSite=Lax`; nada de token no
  JavaScript.
- MFA por e-mail em todo login e em ações sensíveis (trocar senha ou e-mail),
  seguindo o OWASP Multifactor Authentication Cheat Sheet.
- Senhas, códigos e refresh tokens guardados só como hash.
- Permissões por perfil em toda rota (RN-16); registro de outra pessoa
  responde 404.
- Mensagens de erro genéricas, sem stack trace, e nada sensível no log.
- Chaves e senhas fora do código (variáveis de ambiente).

_(adicionar as medidas próprias do Blazor quando o código começar, ex:
"proteção contra CSRF nos formulários")_

## Integração entre módulos

_(escrever como os módulos (cadastros, consulta de voos, área administrativa)
usam os dados uns dos outros, ex: "o cadastro de voos usa as aeronaves e rotas já
cadastradas")_
