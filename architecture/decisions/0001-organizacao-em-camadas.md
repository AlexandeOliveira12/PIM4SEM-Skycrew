# ADR 0001 - Organização em Camadas

**Status:** Aceito (decidido em 12/10/2026)
**Data:** 12/10/2026
**Responsável:** Isaak (4ª pessoa) -> Decidido por Alexandre (2ª pessoa), Isaak revisa

## Contexto

O código do projeto ainda não começou, e as frentes Web, Mobile e DevOps estão
paradas esperando esta decisão. A SkyCrew tem dois clientes (o sistema Web em
Blazor e o app Mobile em Flutter) que usam os mesmos dados e as mesmas regras
de negócio (`docs/regras-de-negocio.md`), então a organização do código precisa
deixar essas regras em um lugar só.

Os diagramas de classes do Notion ("Diagrama API") mostram uma estrutura
simples: Entidade + Service + Endpoints, com o `AppDbContext` (a classe do EF
Core que acessa o banco) usado direto dentro do Service. Era preciso decidir se
o projeto segue essa estrutura ou separa o acesso ao banco em uma camada
própria, e se a API fica dentro do projeto Blazor ou em um projeto separado.

Quem depende disso: Alexandre (estrutura dos projetos e da API), Vinícius
(quantos containers montar), Isaak (onde fica o acesso ao banco) e Laura
(documentação da Etapa 6).

## Decisão

**1. A API é um projeto separado do Blazor.**

- `SkyCrew.Api` (ASP.NET Core Web API) - as rotas REST de `docs/api-contract.md`.
  É usada pelo Web e pelo Mobile.
- `SkyCrew.Web` (Blazor) - só as telas. Chama a API por HTTP, como o app.
- O app Mobile (Flutter) chama a mesma `SkyCrew.Api`.

**2. Dentro da API, o código é dividido em camadas, com o padrão Repository.**
Cada camada só chama a camada logo abaixo dela:

| Camada | Pasta (ex) | O que faz |
|---|---|---|
| Endpoints | `Endpoints/` | Recebe a requisição HTTP, valida o formato e devolve a resposta (código HTTP + JSON) |
| Services | `Services/` | Aplica as regras de negócio (RN-01 a RN-21) |
| Repositories | `Repositories/` | Único lugar que acessa o banco: EF Core nos cadastros comuns e chamada às procedures nas regras críticas (ADR-0004) |
| Entities | `Entities/` | As classes do domínio (Voo, Reserva, Passageiro etc.), usadas por todas as camadas |
| Data | `Data/` | O `AppDbContext` e o mapeamento das tabelas |

- Cada Repository tem uma interface (ex: `IVooRepository`) e uma
  implementação (ex: `VooRepository`). O Service recebe a interface por
  injeção de dependência (o ASP.NET Core entrega o objeto pronto), o que deixa
  o Service testável sem banco.
- O Service nunca usa o `AppDbContext` direto.

**3. O Web usa Blazor WebAssembly** (complemento decidido em 12/10/2026).

- O `SkyCrew.Web` roda no navegador do usuário. O próprio navegador guarda os
  cookies `HttpOnly` da API e os envia em toda chamada, como o ADR-0002 espera.
- Na API: CORS liberando só o endereço do Web (`https://localhost:5002`) com
  credenciais (`AllowCredentials`).
- No Blazor: todo pedido HTTP para a API envia os cookies
  (`SetBrowserRequestCredentials(BrowserRequestCredentials.Include)`).
- Pastas do `SkyCrew.Web`: `Pages/` (telas), `Components/` (partes
  reutilizáveis), `Services/` (clientes HTTP da API, um por módulo) e `Models/`
  (os objetos do contrato).

## Alternativas consideradas

- Estrutura simples dos diagramas (Entidade + Service + Endpoints, com o
  `AppDbContext` no Service) - descartada: mistura regra de negócio com acesso
  ao banco, dificulta os testes e espalha pelo código a escolha entre EF Core e
  procedure (ADR-0004).
- API dentro do projeto Blazor - descartada: o app Mobile passaria a depender
  do projeto Web, e os dois não poderiam ser publicados nem escalados
  separados.
- Blazor Server - descartado: o código roda no servidor do Blazor, então os
  cookies da API ficariam presos lá e não no navegador do usuário; seria
  preciso um esquema próprio para repassar a sessão, com mais trabalho e
  menos segurança.
- Camadas em projetos separados (Domain, Application, Infrastructure, no
  estilo Clean Architecture) - descartada por enquanto: mais projetos e mais
  configuração para o prazo do PIM. As pastas acima podem virar projetos
  depois, sem mudar o código das classes.

## Consequências

- **Web (Alexandre):** criar a solução com `SkyCrew.Api` e `SkyCrew.Web`. Cada
  entidade ganha Entity, interface e implementação do Repository, Service e
  Endpoints. O Blazor não acessa o banco.
- **Mobile (Vinícius):** nenhuma mudança no app: ele usa só a API, pela Base
  URL de `docs/api-contract.md`.
- **DevOps (Vinícius):** pelo menos 3 partes para implantar: Web, API e banco.
  Agora rodam local em containers, junto com a caixa de e-mail falsa; a nuvem
  fica como arquitetura planejada (ADR-0005). HTTPS obrigatório no Web e na
  API (ADR-0002).
- **Banco (Isaak):** os Repositories são o único ponto de contato com o banco;
  procedures e triggers seguem o ADR-0004.
- **Documentação (Laura):** a Etapa 6 (`docs/06-arquitetura.md`) explica as
  camadas, o padrão Repository e a injeção de dependência, com base neste ADR.
- **Diagramas de classes do Notion:** atualizados em 12/10/2026 com a camada
  Repository, sem `Delete` e com as colunas novas (Aeronave, Rota, Voo com
  Tripulacao, Passageiro, Funcionario e Reserva). Os de `Usuario`
  (autenticação), `Destino`, `Despesa` e do dashboard foram criados no mesmo
  dia, como rascunho para o Isaak revisar.

## Conferência com o código (02/11/2026)

Feita pelo Alexandre (2ª pessoa), no lugar do Isaak (4ª pessoa), com o Claude,
comparando este ADR com o código em `web/src/`, `mobile/` e `database/`. A
decisão foi seguida como escrita:

- API (`SkyCrew.Api`) e Web (`SkyCrew.Web`) são projetos separados na mesma
  solução; o app usa só a API.
- Nenhum Service nem Endpoint usa o `AppDbContext`: o acesso ao banco fica só
  nos Repositories, todos com interface (ex: `IVooRepository`), entregues por
  injeção de dependência no `Program.cs`.
- Além das pastas da tabela, a API tem `Contratos/` (objetos de entrada e
  saída e os mapeadores, para nunca devolver a entidade direto) e `Comum/`
  (erros, validação, opções e valores fixos). Detalhe no `docs/06`.
