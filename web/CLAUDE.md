# Web - SkyCrew (Blazor)

**Responsável:** Alexandre (2ª pessoa)
**Stack:** Blazor (.NET)

## Contexto

Ver `../CLAUDE.md` para o contexto geral do projeto e `../docs/04-requisitos-web.md`
para os requisitos detalhados desta frente.

## Escopo desta pasta

- Login, dashboards
- Cadastro de aeronaves, voos, rotas, passageiros/clientes
- Reservas (o atendente reserva pelo Web)
- Controle de funcionários
- Consulta de voos
- Tripulação do voo, despesas, cultura dos destinos e dashboard financeiro
- APIs REST (incluindo check-in e cartão de embarque, usados pelo app) (consumidas pelo mobile - ver `../docs/api-contract.md`), incluindo o
  endpoint público de cadastro de passageiro, sempre validado por segundo fator
- Autenticação com multifator
- Segurança
- Área administrativa
- Integração entre módulos

## Situação (26/10/2026)

- **API pronta** em `src/SkyCrew.Api`, com as 43 rotas obrigatórias do
  contrato e 74 testes passando (`src/README.md` explica como rodar). Ainda
  não foi testada com o banco de verdade (falta o Docker).
- **27/10/2026:** código ajustado aos padrões da disciplina PANET (entidades
  com `private set` e construtor que valida, mapeadores, `IReadOnlyList`,
  projeção com `AsNoTracking`). Tabela em `src/README.md`, seção "Padrões de código".
- **29/10/2026:** API testada com o banco de verdade, tudo passou.
- **02/11/2026: Web começado** em `src/SkyCrew.Web` (Blazor WebAssembly,
  `https://localhost:5002`): login com MFA, renovação do login, Sair e
  início com os 4 números do dashboard. Como está montado:
  `src/README.md`, seção "Como o Web (Blazor) está montado".
- **02/11/2026 (tarde): todas as telas obrigatórias prontas** (voos,
  reservas, passageiros, aeronaves, rotas, funcionários, administração e
  primeiro acesso) e testadas no navegador e pela API. Resultados em
  `../docs/10-seguranca.md`, seção 5. Falta: cabeçalhos de segurança do Web
  no servidor do Docker (Vinícius) e as telas "se der tempo".

## Dependências

- O contrato de API em `../docs/api-contract.md` foi fechado e revisado em
  12/10/2026. Mudança que quebra o app vira `/api/v2`.

## Segurança e dados fictícios

- Verificações desta frente: `../docs/10-seguranca.md`, SEG-01 a SEG-19.
  Rodar as de cada tela quando ela ficar pronta.
- Rodapé fixo em todas as páginas: "Sistema acadêmico (PIM IV - UNIP). Todos
  os dados são fictícios."
- Só dados fictícios (regra do `../CLAUDE.md`). Nunca `MarkupString` com
  dado digitado pelo usuário.
- Senhas: `PasswordHasher<Usuario>` com 210.000 repetições. Como usar e
  regras no ADR-0002, seção "Armazenamento de senhas".

## Convenções

Decididas em 12/10/2026 (ADRs 0001, 0004 e 0005):

- **Projetos:** `SkyCrew.Api` (ASP.NET Core Web API) e `SkyCrew.Web` (Blazor).
  O Blazor só chama a API, nunca o banco.
- **Pastas da API:** `Endpoints/`, `Services/`, `Repositories/` (interface +
  implementação, ex: `IVooRepository` / `VooRepository`), `Entities/`, `Data/`,
  mais `Contratos/` (os JSON de entrada e saída) e `Comum/` (valores fixos,
  erros, validação), acrescentadas em 26/10/2026.
- **Erros:** regra de negócio lança `ErroApi` (ex: `ErroApi.Conflito("Voo
  lotado.")`) e o tratador devolve `{ "mensagem": "..." }`. Procedures usam
  `THROW 50409, ...` (o número leva o código HTTP, `docs/07`).
- **Validação:** anotações nos objetos de `Contratos/` + `.Validar<T>()` na
  rota. **Permissão:** `.Perfis(...)` na rota (RN-16); toda rota exige login,
  a não ser as com `.AllowAnonymous()`.
- **Estilo C#:** classes, métodos e propriedades em PascalCase; variáveis
  locais e parâmetros em camelCase; interfaces começam com `I`.
- **Padrões PANET (27/10/2026):** entidade nunca tem `set` público: muda só
  por método (ex: `rota.AlterarDados(...)`) e valida no construtor
  (`DadoInvalidoException` vira 400). Conversão entidade <-> DTO só em
  `Contratos/Mapeadores.cs`. Leitura para tela = `AsNoTracking` + `Select`
  com a `Projecao` do mapeador; lista pronta volta como `IReadOnlyList<T>`.
  Código sempre comentado para estudo, citando a aula do padrão.
- **Banco:** EF Core nos cadastros, procedures `usp_` nas regras críticas;
  tabelas com trigger marcadas com `HasTrigger` (ADR-0004).
- **Configuração:** só por variável de ambiente; nada de senha ou chave no
  código (ADR-0005). Rota `GET /health` e logs na saída padrão.
- **Blazor WebAssembly** (ADR-0001, item 3), com as pastas `Pages/` (telas),
  `Components/` (partes reutilizáveis), `Services/` (clientes HTTP da API, um
  por módulo) e `Models/` (os objetos do contrato). Todo pedido para a API
  envia os cookies (`BrowserRequestCredentials.Include`).
