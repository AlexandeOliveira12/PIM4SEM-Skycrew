# Arquitetura de Software

**Responsável técnico:** Isaak (4ª pessoa) (define camadas, padrões, modularização)
**Responsável pela documentação/justificativa:** Laura (1ª pessoa) (explica as escolhas para o relatório)
**Etapa do manual:** Etapa 6 - Arquitetura de Software
**Disciplina aplicada:** Programação Aplicada em .NET

> As decisões técnicas devem ser registradas uma a uma em
> `architecture/decisions/` (ADRs), à medida que forem tomadas - não esperar
> o projeto estar pronto para documentar.

> **02/11/2026:** escrito pelo Claude a partir do código que já existe em
> `web/src/` e `mobile/lib/` e dos ADRs 0001 a 0005, conferido no código e
> aprovado pelo Alexandre (2ª pessoa). Pode ir para o relatório.

## Visão geral

A solução tem três aplicações que conversam por HTTPS e um banco de dados:

```
 Navegador (funcionários)        Celular Android (passageiros)
 SkyCrew.Web - Blazor WASM       skycrew_mobile - Flutter
            \                          /
             \   HTTPS + cookies     /
              v                     v
            SkyCrew.Api - ASP.NET Core (REST, /api/v1)
                         |
                         v
            SQL Server (tabelas, procedures, triggers)
```

O Web e o app não acessam o banco: os dois usam a mesma API, que concentra
todas as regras de negócio (RN-01 a RN-22) e a segurança (ADR-0001). A API
segue o estilo REST (FIELDING, 2000), com as rotas descritas em
`docs/api-contract.md`. Tudo roda local em containers (Docker Compose), e a
nuvem é uma arquitetura planejada (ADR-0005, `docs/08`).

## Orientação a objetos

Os quatro pilares da orientação a objetos aparecem no código da API
(`web/src/SkyCrew.Api`) e também no Web e no app.

- **Classes e objetos:** cada tabela do banco tem uma classe em `Entities/`
  (ex: `Voo`, `Reserva`, `Passageiro`, `Aeronave`, `Usuario`). Um objeto
  `Reserva` representa uma reserva real do sistema, com seus dados e o que
  ela sabe fazer.
- **Encapsulamento:** as propriedades das entidades têm `private set`, ou
  seja, ninguém de fora muda um dado direto. A mudança passa por um método
  que confere a regra antes. Ex: `Reserva.Cancelar(perfil, agora)` aplica a
  RN-08 (prazo de 24 h, check-in, voo já partido) e só então muda o
  `Status`; se a regra não deixar, devolve o motivo e nada muda. O mesmo
  vale para `Usuario.RegistrarSenhaErrada`, que bloqueia a conta por 15 min
  na 5ª tentativa (RN-15). Os construtores validam os dados e lançam
  `DadoInvalidoException` quando algo está errado (a API devolve 400).
- **Herança:** usada onde o .NET já oferece uma classe base pronta.
  `AppDbContext` herda de `DbContext` (EF Core); `DadoInvalidoException`
  herda de `ArgumentException`; `ErroApi` herda de `Exception`;
  `SessionContextInterceptor` herda de `DbConnectionInterceptor`. No Web,
  todas as telas herdam de `TelaBase` (classe abstrata que trata erro,
  sucesso e o botão "ocupado"). As entidades do domínio não usam herança
  entre si (ex: `Passageiro` e `Funcionario` são classes separadas ligadas a
  `Usuario`), porque os dados de cada uma são bem diferentes e a herança só
  complicaria o mapeamento das tabelas.
- **Polimorfismo e abstração:** cada Repository tem uma interface (ex:
  `IVooRepository`) e uma implementação (`VooRepository`). O Service conhece
  só a interface, então em produção recebe a classe que usa o banco e nos
  testes pode receber outra. O mesmo acontece com `IEmailService` e com
  `IPasswordHasher<Usuario>`. No app, as telas dependem de serviços
  (`VoosServico`, `ReservasServico`) e não do cliente HTTP direto.

## Organização em camadas

Decidida no ADR-0001. Dentro da API, cada camada só chama a camada logo
abaixo dela:

| Camada | Pasta | O que faz |
|---|---|---|
| Apresentação (Web e app) | `web/src/SkyCrew.Web`, `mobile/lib` | Telas. Chamam a API por HTTP e mostram a mensagem que ela devolve. Não têm regra de negócio que decida algo sozinha (a API sempre confere de novo) |
| Endpoints | `SkyCrew.Api/Endpoints/` | Recebem o pedido HTTP, conferem o login e o perfil (RN-16), validam o formato dos dados e devolvem a resposta (código HTTP + JSON) |
| Services | `SkyCrew.Api/Services/` | Aplicam as regras de negócio (ex: `ReservaService`, `AuthService`) |
| Repositories | `SkyCrew.Api/Repositories/` | Único lugar que acessa o banco: EF Core nos cadastros e chamada às procedures nas regras críticas (ADR-0004) |
| Entities | `SkyCrew.Api/Entities/` | Classes do domínio, com as regras que dependem só dos próprios dados |
| Data | `SkyCrew.Api/Data/` | `AppDbContext` (mapeamento das tabelas) e o interceptador que grava o usuário logado na conexão (`SESSION_CONTEXT`, usado pela auditoria) |
| Banco | `database/` | Tabelas, 6 procedures `usp_` e 2 triggers (ex: trava de lotação na `usp_CriarReserva` e o log `tr_Reserva_Auditoria`) |

Motivo: separar a regra de negócio do acesso ao banco deixa cada parte
testável sozinha e permite trocar a forma de acesso (EF Core ou procedure)
sem mexer no Service (ADR-0001 e ADR-0004).

## Modularização

O sistema é dividido em módulos de negócio. Cada módulo tem as suas rotas,
o seu Service e o seu Repository na API, e telas próprias no Web ou no app.

| Módulo | O que faz | Web | App |
|---|---|---|---|
| Autenticação | Login com MFA por e-mail, cadastro do passageiro com segundo fator, renovação da sessão e logout (ADR-0002 e ADR-0003) | Login, Primeiro acesso | Login, Criar conta, Código |
| Voos | Cadastro, consulta e mudança de status dos voos (RN-01 a RN-03, RN-09) | Voos, Detalhe, Editar | Voos, Detalhe do voo |
| Reservas | Reservar e cancelar, com trava de lotação e auditoria (RN-04 a RN-08) | Reservas, Nova reserva | Detalhe do voo (Reservar), Minhas reservas |
| Cadastros | Aeronaves, rotas e destinos | Aeronaves, Rotas | - |
| Pessoas | Passageiros e funcionários, com os 7 perfis fixos (RN-16) | Passageiros, Funcionários | - |
| Administração | Bloquear e desbloquear contas | Administração | - |
| Dashboard | 4 números da operação e das vendas | Início | - |
| Passageiro (informativo) | Aviso de direitos (RN-18), cultura do destino (RN-19), privacidade (LGPD) | - | Detalhe do voo, Sobre e privacidade |

Na API, as rotas são agrupadas por módulo em 3 arquivos de Endpoints
(`AuthEndpoints`, `CadastrosEndpoints`, `OperacaoEndpoints`). No app, cada
módulo é uma pasta em `lib/features/` (`auth`, `voos`, `reservas`,
`inicio`, `sobre`).

## Padrões de projeto utilizados

| Padrão | Onde | Por quê |
|---|---|---|
| Repository (FOWLER, 2002, R39) | `SkyCrew.Api/Repositories/` | Isola o acesso ao banco; o Service não conhece EF Core nem SQL |
| Injeção de dependência (MICROSOFT, 2026, R23) | `Program.cs` da API (`AddScoped`, `AddSingleton`) e `provider` no app | Cada classe recebe pronto o que precisa; facilita os testes e a troca de implementação |
| DTO e Mapeador | `SkyCrew.Api/Contratos/` (`Mapeadores.cs`) | A API nunca devolve a entidade direto: só os campos do contrato. Assim o hash da senha nunca sai (SEG-18) e campos extras mandados pelo cliente são ignorados (SEG-13) |
| Options | `SkyCrew.Api/Comum/Opcoes.cs` (`JwtOpcoes`, `MfaOpcoes`, `EmailOpcoes`, `CorsOpcoes`) | Configuração lida de variável de ambiente, sem senha no código (ADR-0005) |
| Interceptador / Middleware | `SessionContextInterceptor` (EF Core), `TratamentoErros` (API), `ApiCredenciaisHandler` (Web) e `InterceptorsWrapper` do `dio` (app) | Fazem uma tarefa comum em todo pedido sem repetir código: gravar o usuário na conexão, devolver erro sem detalhe interno, renovar a sessão uma vez ao receber 401 |
| Observer | `Sessao` (`ChangeNotifier`) no app e `EstadoAutenticacao` no Web | A tela se atualiza sozinha quando o login muda (entrou, saiu, sessão expirou) (GOOGLE, 2026, R72) |
| Classe base abstrata (reaproveitamento por herança) | `TelaBase` no Web (`ExecutarAsync`) | Todas as telas herdam o mesmo roteiro ao chamar a API: liga "ocupado", chama, mostra erro ou sucesso. Cada tela só passa a ação que quer fazer |
| ADR (NYGARD, 2011) | `architecture/decisions/` | Cada decisão de arquitetura fica registrada com contexto, alternativas e consequências |

## Organização do código

```
SkyCrew/
  web/src/
    SkyCrew.sln
    SkyCrew.Api/          API REST (.NET 10)
      Endpoints/          rotas por módulo
      Services/           regras de negócio
      Repositories/       acesso ao banco (interface + classe)
      Entities/           classes do domínio
      Contratos/          DTOs do contrato e mapeadores
      Data/               AppDbContext e interceptador
      Comum/              erros, validação, opções, valores fixos
    SkyCrew.Api.Tests/    79 testes automáticos (xUnit)
    SkyCrew.Web/          Blazor WebAssembly
      Pages/              uma tela por arquivo .razor
      Components/         partes reutilizadas (paginador, alertas, aviso)
      Services/           clientes HTTP da API, um por módulo
      Models/             objetos do contrato e formulários
  mobile/                 app Flutter (Android)
    lib/core/             cliente da API, configuração, formatos, widgets
    lib/features/<módulo>/  telas, serviço e modelos de cada módulo
    test/                 38 testes automáticos (flutter_test)
  database/
    migrations/           scripts SQL numerados (0001, 0002, 0003)
    seed/                 carga de teste fictícia
  devops/                 Docker Compose, Dockerfiles e pipeline
  architecture/decisions/ ADRs
  docs/                   documentação de cada etapa
```

- API e Web são projetos separados na mesma solução (ADR-0001), para o app
  usar a API sem depender do Web e cada um ser publicado sozinho.
- Nomes em português e em PascalCase no .NET (ex: `ReservaService`); no app,
  arquivos em `snake_case` (padrão do Dart, ex: `tela_voo_detalhe.dart`).
- O banco muda só por arquivos SQL numerados; um script já aplicado nunca é
  editado, sempre se cria o próximo (ADR-0004). O guardrail `pre-push`
  bloqueia a edição de migration aplicada.

## Estratégias de manutenção e evolução do sistema

- **Testes automáticos:** 79 na API (regras de negócio, entidades,
  segurança e o SQL gerado, sem precisar de banco, com o xUnit; XUNIT.NET,
  2026, R51) e 38 no app (GOOGLE, 2026, R77). O script
  `devops/ci-cd/pipeline.sh` compila tudo, roda os testes, procura pacotes
  com falha conhecida e confere o Docker Compose antes de qualquer entrega.
- **Contrato de API versionado:** todas as rotas começam com `/api/v1`. Uma
  mudança que quebre o app vira `/api/v2`, e a versão antiga continua
  funcionando até o app ser atualizado.
- **Decisões registradas:** toda mudança de arquitetura vira um ADR novo
  (NYGARD, 2011), sem apagar o antigo, para quem chegar depois entender o
  porquê.
- **Camadas independentes:** como o Service conhece só a interface do
  Repository, trocar o banco ou passar uma consulta para procedure não muda
  a regra de negócio. As pastas da API podem virar projetos separados
  (estilo Clean Architecture) sem reescrever as classes (ADR-0001).
- **Pronto para a nuvem:** configuração por variável de ambiente, API sem
  estado (sessão em cookie e no banco), rota `/health` e logs na saída
  padrão; a proposta no Azure (`docs/08`) usa os mesmos containers
  (ADR-0005).
- **Evoluções já previstas:** os itens "se der tempo" do backlog (check-in,
  tripulação, dashboard financeiro, troca de senha) já têm tabela no banco e
  lugar no contrato; entram como novos módulos, sem mudar os existentes.
- **Guardrails do repositório:** hooks do Git bloqueiam segredo, dado real,
  push forçado e mudança fora da área de cada pessoa (`CLAUDE.md`, seção
  "Git e guardrails").
