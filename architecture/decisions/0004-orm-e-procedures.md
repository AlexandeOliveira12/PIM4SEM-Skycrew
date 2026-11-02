# ADR 0004 - EF Core, Procedures e Triggers

**Status:** Aceito (decidido em 12/10/2026)
**Data:** 12/10/2026
**Responsável:** Isaak (4ª pessoa) -> Decidido por Alexandre (2ª pessoa), Isaak revisa

> Numeração: o ADR-0003 está reservado para o método de MFA (Alexandre +
> Vinícius, ver `docs/pendencias.md`, item 4).

## Contexto

A Etapa 7 do manual do PIM exige procedures e triggers no banco. Ao mesmo
tempo, a API usa o EF Core (o ORM do .NET, que transforma tabelas em classes),
que resolve sozinho os cadastros comuns. Era preciso decidir onde fica cada
tipo de regra, e como as mudanças no banco são registradas.

## Decisão

**1. Modelo misto.**

- **EF Core** para os cadastros comuns (listar, criar, alterar e excluir
  aeronaves, rotas, passageiros, funcionários etc.), dentro dos Repositories
  (ADR-0001).
- **Procedures e triggers** só para as regras críticas, em que o banco
  garante a regra mesmo se duas pessoas agirem ao mesmo tempo (ex: duas
  reservas para o último lugar):

| Regra | Objeto no banco (nome sugerido) |
|---|---|
| RN-03 - aeronave sem voos sobrepostos | Procedure `usp_CadastrarVoo` |
| RN-01 - mudança de status do voo | Procedure `usp_AtualizarStatusVoo` |
| RN-04, RN-05, RN-07 - criar reserva (voo aberto, lotação, preço) | Procedure `usp_CriarReserva` |
| RN-10 a RN-12 - check-in e código de embarque | Procedure `usp_FazerCheckin` |
| RN-09 - voo cancelado cancela as reservas | Trigger `tr_Voo_CancelarReservas` |
| Auditoria das reservas | Trigger `tr_Reserva_Auditoria` (grava em `ReservaLog`) |

Regras simples de formato ficam em `CHECK` e índices únicos (ex: RN-02, RN-06,
RN-13), sem procedure. A lista completa está no briefing do Isaak e vai para
`docs/07-banco-dados.md`.

**2. Mudanças no banco em arquivos SQL numerados**, em `database/migrations/`
(ex: `0001_criar_tabelas.sql`, `0002_procedures_triggers.sql`). O
`database/schema.sql` mostra o banco completo como está agora. Não usar as
migrations do EF Core (`dotnet ef migrations`): o EF Core só lê o banco que os
scripts criaram.

**3. Prefixo `usp_` nas procedures, não `sp_`.** O SQL Server procura primeiro
no banco `master` as procedures que começam com `sp_` (prefixo das procedures
do sistema), o que deixa a chamada mais lenta e pode dar conflito de nome.

## Alternativas consideradas

- Tudo pelo EF Core - descartada: a Etapa 7 exige procedures e triggers, e
  regras como a lotação do voo ficam mais seguras no banco.
- Tudo por procedures - descartada: muito SQL repetido para cadastros simples,
  que o EF Core já resolve.
- Migrations do EF Core - descartada: os scripts SQL numerados são mais fáceis
  de mostrar no relatório e deixam o Isaak no controle do schema.

## Consequências

- **Web/API (Alexandre):** os Repositories chamam as procedures com
  `ExecuteSql`/`FromSql` do EF Core. As classes de entidade precisam bater com
  as tabelas criadas pelos scripts (o EF Core não cria o banco).
- **Quem fez a mudança (auditoria):** o Id do usuário logado é gravado com
  `sp_set_session_context 'UsuarioId', @Id`, e o trigger
  `tr_Reserva_Auditoria` lê com `SESSION_CONTEXT(N'UsuarioId')` (decidido em
  12/10/2026, `docs/07`). **A gravação é feita por um interceptador do EF
  Core** (`DbConnectionInterceptor`, no evento de conexão aberta), toda vez
  que uma conexão é aberta. Motivo: o EF Core abre e fecha a conexão a cada
  operação, e o SQL Server limpa o `SESSION_CONTEXT` quando a conexão volta
  para o pool; gravar com um comando separado antes do `SaveChanges` pode cair
  em outra conexão e o trigger leria vazio.
- **Concorrência nas procedures críticas:** `usp_CriarReserva` e
  `usp_FazerCheckin` rodam dentro de uma transação e travam o que conferem
  (ex: `WITH (UPDLOCK, HOLDLOCK)` ao contar as reservas do voo). Sem a trava,
  duas pessoas reservando o último lugar ao mesmo tempo veriam "1 lugar livre"
  e as duas conseguiriam reservar (RN-05).
- **Tabelas com trigger:** no EF Core 7 ou mais novo, marcar a tabela no
  mapeamento com `ToTable(t => t.HasTrigger("<nome do trigger>"))`. Sem isso,
  o `SaveChanges` falha nas tabelas `Voo` e `Reserva`, porque o EF Core usa um
  recurso do SQL (`OUTPUT`) que não funciona junto com triggers.
- **Banco (Isaak):** escreve os scripts em `database/migrations/`, nunca edita
  um script que já foi aplicado (cria um novo) e mantém o `schema.sql`
  atualizado.
- **DevOps (Vinícius):** o pipeline roda os scripts em ordem numérica ao criar
  o banco de cada ambiente.
- **Relatório (Etapa 7):** procedures, triggers e scripts entram como exemplos
  de código no `docs/07`.

## Conferência com o código (02/11/2026)

Feita pelo Alexandre (2ª pessoa), no lugar do Isaak (4ª pessoa), com o Claude,
comparando este ADR com o código em `web/src/`, `mobile/` e `database/`. O
modelo misto foi seguido: EF Core nos cadastros, procedures e triggers nas
regras críticas, travas `UPDLOCK, HOLDLOCK`, `HasTrigger` no mapeamento de
`Voo` e `Reserva` e o `SESSION_CONTEXT` gravado pelo
`SessionContextInterceptor` (SEG-31 e SEG-32 testados). Diferenças:

- **Procedures:** o banco tem 6, não 4. Além das da tabela, existem
  `usp_AlterarVoo` (as mesmas conferências do cadastro ao editar um voo,
  RN-02 e RN-03) e `usp_ObterDashboard` (os números do dashboard, RN-17).
  Lista completa no `docs/07`.
- **`usp_FazerCheckin`:** existe no banco, mas a API ainda não chama, porque
  o check-in é o item 11 do backlog ("se der tempo").
- **Quem roda os scripts:** é o `devops/docker/banco-inicializar.sh`, na
  ordem numérica. O pipeline (`devops/ci-cd/pipeline.sh`) não mexe no banco.
- **"Excluir" cadastros (seção 1):** o contrato de API decidiu que nada é
  excluído: os cadastros têm o campo `Ativo` e são desativados, e voo e
  reserva mudam de status. O login da API tem `DELETE` negado (SEG-30).
