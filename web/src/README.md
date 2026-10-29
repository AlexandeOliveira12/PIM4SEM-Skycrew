# SkyCrew - API (e, depois, o Web)

Solução .NET 10 com:

| Projeto | O que é |
|---|---|
| `SkyCrew.Api` | API REST usada pelo Web (Blazor) e pelo app (Flutter). Rotas em `../../docs/api-contract.md` |
| `SkyCrew.Api.Tests` | Testes automáticos (regras e segurança, sem precisar do banco) |
| `SkyCrew.Web` | _(ainda não criado: projeto Blazor WebAssembly do Alexandre, ADR-0001 item 3, ex: `dotnet new blazorwasm -n SkyCrew.Web`)_ |

> Sistema acadêmico (PIM IV - UNIP). Todos os dados são fictícios.

## Como as pastas da API se dividem (ADR-0001)

| Pasta | O que tem |
|---|---|
| `Endpoints/` | Rotas HTTP: recebem o pedido, conferem o formato e devolvem a resposta |
| `Services/` | Coordenam cada operação (buscar, chamar a entidade, salvar, responder), as regras que dependem de outras linhas do banco ou do perfil de quem pede, e a autenticação (ADR-0003) |
| `Repositories/` | Único lugar que fala com o banco (EF Core e procedures `usp_`) |
| `Entities/` | Classes iguais às tabelas do `docs/07`, com as regras do próprio dado (ex: capacidade de 1 a 1000, RN-08, RN-15) |
| `Data/` | `AppDbContext`, interceptador do `SESSION_CONTEXT` e tradução dos erros do SQL |
| `Contratos/` | Objetos de entrada e saída (os JSON do contrato) e os mapeadores entidade <-> DTO (`Mapeadores.cs`) |
| `Comum/` | Peças usadas por todos: valores fixos, erros, validação, paginação, fuso de Brasília |

## Padrões de código (disciplina PANET)

O código segue o que foi visto nas aulas de Programação Aplicada em .NET
(anotações em `PadroesCodigoNET/`, na raiz do repo). Cada arquivo explica,
nos comentários, qual padrão usa e de qual aula ele vem.

| Padrão | Onde ver | Aula |
|---|---|---|
| Entidade com `private set`, construtor que valida e métodos de ação (ex: `aeronave.AlterarDados(...)`) | `Entities/` | Aula 1, seções 4 e 5 |
| Método de fábrica que cria usuário e cadastro juntos (`Usuario.CriarPassageiro`) | `Entities/Usuario.cs` | Aula 1, seção 2.3 |
| Regra prevista devolve o motivo em vez de lançar exceção (`reserva.Cancelar(...)`) | `Entities/Reserva.cs` | Aula 1, seção 11 |
| DTO como `record`; conversão por método de extensão (`aeronave.ParaDto()`, `dados.ParaEntidade()`) | `Contratos/` | Aula 2, seções 4 e 6 |
| Lista privada por dentro, `IReadOnlyList<T>` por fora (`Voo.Reservas`) | `Entities/Operacao.cs` | Aula 2.5, seção 8.3 |
| Retorno de lista pronta como `IReadOnlyList<T>` | `Repositories/`, `Services/` | Aula 2.5, seção 8.2 |
| Consulta montada como `IQueryable`, com `AsNoTracking` + `Select` para o DTO (projeção) e paginação ordenada | `Repositories/` | Aula 4, seções 1 a 4 |
| `async`/`await` do início ao fim, sem `.Result` | toda a API | Aula 3, seção 7.1 |
| Teste do SQL gerado sem banco (`ToQueryString`) e teste da API com `WebApplicationFactory` | `SkyCrew.Api.Tests/` | Aula 4, seção 8; Plano de Ensino, item 8.1 |

Dado inválido numa entidade lança `DadoInvalidoException` (um
`ArgumentException`), que o `TratamentoErros` devolve como 400 com a mensagem.

## Configuração

Nada secreto fica no código (ADR-0005). A API não sobe sem estas 3
variáveis e diz qual falta:

| Variável | O que é | Exemplo fictício |
|---|---|---|
| `ConnectionStrings__SkyCrew` | Conexão com o banco, com o login `skycrew_app` | `Server=127.0.0.1,1433;Database=SkyCrew;User Id=skycrew_app;Password=<senha do .env>;TrustServerCertificate=True` |
| `Jwt__Chave` | Chave que assina o JWT, 32 caracteres ou mais | gerar uma (comando abaixo) |
| `Mfa__ChaveHmac` | Chave do hash dos códigos do segundo fator, 32 caracteres ou mais | gerar outra (comando abaixo) |

Opcionais (já têm valor padrão no `appsettings.json`): `Email__Host`
(`localhost`), `Email__Porta` (`1025`, porta SMTP do Mailpit),
`Cors__OrigemWeb` (`https://localhost:5002`).

**Rodando fora do Docker (desenvolvimento):** guardar as chaves com o
`user-secrets`, que fica fora da pasta do projeto:

```bash
cd web/src/SkyCrew.Api
dotnet user-secrets set "Jwt:Chave" "$(openssl rand -base64 48)"
dotnet user-secrets set "Mfa:ChaveHmac" "$(openssl rand -base64 48)"
dotnet user-secrets set "ConnectionStrings:SkyCrew" "Server=127.0.0.1,1433;Database=SkyCrew;User Id=skycrew_app;Password=<senha>;TrustServerCertificate=True"
```

**No Docker (Vinícius, backlog item 20):** as mesmas variáveis vêm do `.env`
pelo `docker-compose.yml`.

## Banco

Jeito mais fácil: o banco em container (`devops/docker`). Lá, `docker compose up -d`
e depois `./banco-inicializar.sh` rodam tudo abaixo de uma vez.

Ou rodar, nesta ordem, com o `sqlcmd -I` (ou o SSMS):

1. `database/migrations/0001_criar_tabelas.sql`
2. `database/migrations/0002_procedures_triggers.sql`
3. `database/migrations/0003_usuario_aplicacao.sql` (com `-v SenhaApp="<senha do .env>"`)
4. `database/seed/dados-teste.sql` (só em desenvolvimento)

Contas de teste: `database/CLAUDE.md`, seção "Contas de teste".

## Rodar

```bash
cd web/src
dotnet run --project SkyCrew.Api      # https://localhost:5001
dotnet test                           # testes (não precisam do banco)
```

- `GET https://localhost:5001/health` responde `{ "status": "ok" }`.
- Em desenvolvimento, a descrição de todas as rotas fica em
  `https://localhost:5001/openapi/v1.json`. Dá para importar no Postman ou no
  Insomnia, ou usar para montar o mock do app.
- Na primeira vez, confiar no certificado HTTPS de desenvolvimento:
  `dotnet dev-certs https --trust`.

## Como o Web e o app chamam a API

1. `POST /api/v1/auth/login` com `{ email, senha }`. A API grava o cookie
   `mfa_pendente` e manda o código para a caixa de e-mail falsa (Mailpit:
   `http://localhost:8025`).
2. `POST /api/v1/auth/mfa` com `{ codigo }`. A API grava os cookies
   `access_token` e `refresh_token`.
3. Todas as outras chamadas só reenviam os cookies. **Nunca** usar o header
   `Authorization: Bearer` (a API recusa, ADR-0002).
4. Recebeu 401? Chamar `POST /api/v1/auth/refresh` **uma vez só** (as outras
   chamadas esperam) e repetir a chamada (ADR-0003).

Todo erro vem como `{ "mensagem": "..." }`, com o código HTTP do contrato.

## O que ainda não está na API (se der tempo)

Rotas marcadas como "se der tempo" no contrato ("Escopo das rotas"): troca
de senha e de e-mail (item 23), despesas (19), tripulação (18), cadastro de
destinos (17), check-in e cartão de embarque (11, a procedure já existe) e
cadastro de passageiro pelo Administrativo (13). No dashboard, `gastos`,
`resultado` e `reservasPorVoo` vêm `null`.
