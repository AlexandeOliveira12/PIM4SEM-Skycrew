# Projeto de Banco de Dados

**Responsável:** Isaak (4ª pessoa)
**Etapa do manual:** Etapa 7 - Projeto do Banco de Dados
**Disciplina aplicada:** Programação de Banco de Dados
**Tecnologia:** Microsoft SQL Server

> O schema real e as migrations ficam em `database/`. Este arquivo documenta
> as decisões para o relatório.

## Decisões já tomadas

Valem para o modelo lógico que o Isaak está remodelando (ver `pendencias.md`).

- **Valores em reais:** usar `decimal(10,2)`. Nunca `float`.
- **Status do voo:** `Programado`, `Embarque`, `Atrasado`, `Cancelado`,
  `Concluído`.
- **Status da reserva:** a reserva tem o campo `status`, com os valores
  `Confirmada` e `Cancelada`. Não há campo de assento por enquanto.
- **Nome social:** o passageiro tem uma coluna opcional `NomeSocial`, além
  do nome civil obrigatório (RN-20 em `docs/regras-de-negocio.md`).
- **Sem dados sensíveis de diversidade:** o banco não guarda raça, etnia,
  religião nem origem de passageiros ou funcionários (RN-21, LGPD).
- **Dados de teste:** sempre fictícios (nomes, CPFs, e-mails, prefixos),
  conforme a regra do `CLAUDE.md`.

## Modelo lógico

> **Fechado em 12/10/2026.** Montado por Claude a partir das decisões já
> tomadas (ADRs 0001 a 0005, `docs/api-contract.md` e
> `docs/regras-de-negocio.md`); os 4 pontos que estavam em aberto foram
> decididos pelo Alexandre (fim desta seção). Scripts escritos em
> 26/10/2026 (seção "Scripts do banco"); falta o Isaak revisar e rodar.

**Regras que valem para todas as tabelas:**

- Chave primária `Id` (`int IDENTITY`; `bigint IDENTITY` nas tabelas que
  crescem muito: `ReservaLog`, `RefreshToken`, `CodigoVerificacao`).
- Textos em `nvarchar` (aceita acento). Dinheiro em `decimal(10,2)`.
- Datas e horas em `datetime2`, sempre em UTC (o contrato usa ISO 8601 UTC).
  Valor padrão das datas de criação: `SYSUTCDATETIME()`.
- `Ativo bit NOT NULL DEFAULT 1` nas tabelas de cadastro: nada é excluído.
- Valores fixos (status, perfil, função) são `nvarchar` com uma regra `CHECK`
  listando os valores exatos do contrato.
- Hashes (`TokenHash`, `CodigoHash`, `DesafioHash`) em `binary(32)` (SHA-256 /
  HMAC-SHA256, ADR-0003).

### Usuario

| Coluna | Tipo | Regra |
|---|---|---|
| Id | int | PK |
| Email | nvarchar(254) | obrigatório, único (RN-13) |
| SenhaHash | nvarchar(256) | pode ser nulo enquanto o funcionário não fez o primeiro acesso; texto gerado pelo `PasswordHasher` do ASP.NET Core (84 caracteres, ADR-0002) |
| Perfil | nvarchar(20) | `CHECK`: `Passageiro`, `Atendente`, `Operações`, `Administrativo`, `Financeiro`, `Diretoria`, `Administrador` |
| Status | nvarchar(10) | `CHECK`: `Pendente`, `Ativo`, `Bloqueado`; padrão `Pendente` |
| TentativasFalhas | int | padrão 0; 5 erros seguidos bloqueiam (RN-15) |
| BloqueadoAte | datetime2 | nulo; bloqueio temporário de 15 min (ADR-0003). `Status = Bloqueado` é o bloqueio feito pelo TI |
| CriadoEm | datetime2 | padrão agora |

### Passageiro

| Coluna | Tipo | Regra |
|---|---|---|
| Id | int | PK |
| UsuarioId | int | FK -> `Usuario`, obrigatório, único (1 para 1) |
| Nome | nvarchar(150) | obrigatório (nome civil, vai na passagem) |
| NomeSocial | nvarchar(150) | opcional (RN-20) |
| Cpf | char(11) | obrigatório, único, só números, `CHECK` de 11 dígitos; sem conta do dígito verificador (RN-13). Teste: `00000000001`, `00000000002`... |
| Ativo | bit | padrão 1 |

Sem coluna de raça, etnia, religião ou origem (RN-21).

### Funcionario

| Coluna | Tipo | Regra |
|---|---|---|
| Id | int | PK |
| UsuarioId | int | FK -> `Usuario`, obrigatório, único (1 para 1) |
| Nome | nvarchar(150) | obrigatório |
| Cargo | nvarchar(60) | obrigatório |
| Matricula | nvarchar(20) | obrigatório, único |
| Ativo | bit | padrão 1 |

### Aeronave

| Coluna | Tipo | Regra |
|---|---|---|
| Id | int | PK |
| Prefixo | nvarchar(10) | obrigatório, único (ex fictício: `PR-SK01`; o número garante que não é prefixo de avião real, ver `docs/10-seguranca.md`) |
| Modelo | nvarchar(60) | obrigatório |
| Capacidade | int | obrigatório, `CHECK > 0` |
| Ativo | bit | padrão 1 |

### Destino

| Coluna | Tipo | Regra |
|---|---|---|
| Id | int | PK |
| Cidade | nvarchar(100) | obrigatório, único |
| TextoCultura | nvarchar(500) | opcional (RN-19) |
| Ativo | bit | padrão 1 |

### Rota

| Coluna | Tipo | Regra |
|---|---|---|
| Id | int | PK |
| CidadeOrigem | nvarchar(100) | obrigatório |
| DestinoId | int | FK -> `Destino`, obrigatório (decisão 1) |
| PrecoBase | decimal(10,2) | obrigatório, `CHECK >= 0` (RN-07) |
| Ativo | bit | padrão 1 |

Único: (`CidadeOrigem`, `DestinoId`).

### Voo

| Coluna | Tipo | Regra |
|---|---|---|
| Id | int | PK |
| Numero | nvarchar(10) | obrigatório (ex fictício: `SKY-1001`) |
| RotaId | int | FK -> `Rota`, obrigatório |
| AeronaveId | int | FK -> `Aeronave`, obrigatório |
| HorarioPartida | datetime2 | obrigatório |
| HorarioChegada | datetime2 | obrigatório, `CHECK HorarioChegada > HorarioPartida` (RN-02) |
| Status | nvarchar(12) | `CHECK`: `Programado`, `Embarque`, `Atrasado`, `Cancelado`, `Concluído`; padrão `Programado` |

Único: (`Numero`, `HorarioPartida`) (decisão 3). Índices:
`HorarioPartida` (busca e dashboard) e (`AeronaveId`, `HorarioPartida`)
(RN-03). Sem coluna `Ativo`: o voo é cancelado pelo status.

### Tripulacao

| Coluna | Tipo | Regra |
|---|---|---|
| Id | int | PK |
| VooId | int | FK -> `Voo`, obrigatório |
| FuncionarioId | int | FK -> `Funcionario`, obrigatório |
| Funcao | nvarchar(12) | `CHECK`: `Piloto`, `Copiloto`, `Comissário` (RN-22) |
| Ativo | bit | padrão 1 |

Único: (`VooId`, `FuncionarioId`).

### Reserva

| Coluna | Tipo | Regra |
|---|---|---|
| Id | int | PK |
| PassageiroId | int | FK -> `Passageiro`, obrigatório |
| VooId | int | FK -> `Voo`, obrigatório |
| Valor | decimal(10,2) | obrigatório; copiado do `PrecoBase` na compra (RN-07) |
| FormaPagamento | nvarchar(20) | `CHECK`: `Pix`, `Cartão de crédito`, `Cartão de débito` (valores fictícios, decisão 2) |
| Status | nvarchar(10) | `CHECK`: `Confirmada`, `Cancelada`; padrão `Confirmada` |
| CriadaEm | datetime2 | padrão agora |
| CanceladaEm | datetime2 | nulo até cancelar |
| CheckinEm | datetime2 | nulo até o check-in (RN-10, RN-11) |
| CodigoEmbarque | nvarchar(12) | nulo até o check-in; único quando preenchido (RN-12) |

Concorrência: a `usp_CriarReserva` conta os lugares e grava a reserva numa
transação, travando as reservas do voo (`WITH (UPDLOCK, HOLDLOCK)`), para
duas pessoas não reservarem o último lugar ao mesmo tempo (ADR-0004).

Índices: único filtrado (`PassageiroId`, `VooId`) `WHERE Status =
'Confirmada'` (RN-06); (`VooId`, `Status`) para contar lugares (RN-05);
`CriadaEm` para o dashboard (RN-17); único filtrado `CodigoEmbarque WHERE
CodigoEmbarque IS NOT NULL`.

### ReservaLog

| Coluna | Tipo | Regra |
|---|---|---|
| Id | bigint | PK |
| ReservaId | int | FK -> `Reserva`, obrigatório |
| Acao | nvarchar(20) | `CHECK`: `Criada`, `Cancelada`, `Checkin` |
| StatusAnterior | nvarchar(10) | nulo na criação |
| StatusNovo | nvarchar(10) | obrigatório |
| UsuarioId | int | FK -> `Usuario`; lido de `SESSION_CONTEXT(N'UsuarioId')`; nulo quando a mudança vem do próprio banco (ex: trigger RN-09) (decisão 4) |
| Em | datetime2 | padrão agora |

Preenchida pelo trigger `tr_Reserva_Auditoria` (ADR-0004). O `UsuarioId` vem
do `SESSION_CONTEXT`, gravado por um interceptador do EF Core a cada conexão
aberta (ADR-0004).

### Despesa

| Coluna | Tipo | Regra |
|---|---|---|
| Id | int | PK |
| Descricao | nvarchar(200) | obrigatório |
| Valor | decimal(10,2) | obrigatório, `CHECK > 0` |
| Data | date | obrigatório |
| Categoria | nvarchar(50) | obrigatório (ex fictício: `Combustível`) |
| Ativo | bit | padrão 1 |

Índice: `Data` (dashboard, RN-17).

### RefreshToken

| Coluna | Tipo | Regra |
|---|---|---|
| Id | bigint | PK |
| UsuarioId | int | FK -> `Usuario`, obrigatório |
| TokenHash | binary(32) | obrigatório, único |
| CriadoEm | datetime2 | padrão agora |
| ExpiraEm | datetime2 | obrigatório (3 dias) |
| RevogadoEm | datetime2 | nulo até ser trocado ou cancelado |
| SubstituidoPorId | bigint | FK -> `RefreshToken` (o token novo da rotação), nulo |

Índice: `UsuarioId` (cancelar todos os tokens do usuário, ADR-0003).

### CodigoVerificacao

| Coluna | Tipo | Regra |
|---|---|---|
| Id | bigint | PK |
| UsuarioId | int | FK -> `Usuario`, obrigatório |
| Finalidade | nvarchar(15) | `CHECK`: `Login`, `Cadastro`, `PrimeiroAcesso`, `TrocarSenha`, `TrocarEmail` |
| CodigoHash | binary(32) | obrigatório (HMAC-SHA256 do código de 8 caracteres) |
| DesafioHash | binary(32) | hash do valor do cookie `mfa_pendente`; único quando preenchido; só no login |
| CriadoEm | datetime2 | padrão agora |
| ExpiraEm | datetime2 | obrigatório (10 min) |
| Tentativas | int | padrão 0 (máximo 5) |
| Reenvios | int | padrão 0 (máximo 3) |
| UsadoEm | datetime2 | nulo até ser usado (uso único) |

Índice: (`UsuarioId`, `Finalidade`).

### Pontos decididos (Alexandre, 12/10/2026)

1. **Rota -> Destino por chave (`DestinoId`)**, e não pelo nome da cidade em
   texto: comparar pelo nome quebra se a cidade for escrita de outro jeito. O
   contrato foi ajustado: `POST` e `PUT /rotas` recebem `destinoId`, e o `GET`
   devolve também o nome da cidade (`cidadeDestino`).
2. **`FormaPagamento`:** `Pix`, `Cartão de crédito` e `Cartão de débito`
   (valores fictícios), com `CHECK`.
3. **Número do voo:** único junto com o horário de partida (`Numero`,
   `HorarioPartida`), porque o mesmo número se repete todo dia.
4. **Quem fez a mudança no log:** antes de cada comando, a API grava o Id do
   usuário logado com `sp_set_session_context 'UsuarioId', @Id`, e o trigger
   `tr_Reserva_Auditoria` lê com `SESSION_CONTEXT(N'UsuarioId')`.
   (`sp_set_session_context` é uma procedure do próprio SQL Server, por isso o
   prefixo `sp_`.)

## Principais tabelas

Nomes em PascalCase no singular, chave `Id` (ver `database/CLAUDE.md`). Lista
parcial de 12/10/2026: o Isaak completa as colunas no modelo lógico.

- `Aeronave`, `Rota`, `Voo`, `Passageiro`, `Funcionario`, `Reserva` - as
  entidades do ER inicial.
- `Usuario` - login de passageiros e funcionários: `Email` (único),
  `SenhaHash`, `Perfil`, `Status` e os dados do MFA (ex: `MfaCodigoHash`,
  `MfaExpiraEm`, o formato final depende do ADR-0003). `Perfil` = um dos 7 da
  RN-16 (Passageiro, Atendente, Operações, Administrativo, Financeiro,
  Diretoria, Administrador). `Status` = `Pendente` (conta criada pelo app,
  esperando o segundo fator), `Ativo` ou `Bloqueado`.
- `Tripulacao` - os funcionários escalados em cada voo: `VooId`,
  `FuncionarioId` e `Funcao` (RN-22). O `Funcionario` não tem `AeronaveId`.
- `Despesa` (RN-17), um texto de cultura por cidade de destino (RN-19, ex:
  tabela `Destino`) e `ReservaLog` (auditoria, ADR-0004).
- `RefreshToken` e `CodigoVerificacao` - sessão e códigos do MFA (colunas no
  ADR-0003, seção "Consequências").
- **Coluna `Ativo` (bit)** em `Aeronave`, `Rota`, `Funcionario`, `Passageiro`,
  `Tripulacao`, `Destino` e `Despesa`: nada é excluído, só desativado
  (`docs/api-contract.md`, "Regras gerais").
- **Coluna `Numero` em `Voo`** (ex fictício: `SKY-1001`), usada no cartão de
  embarque (RN-12).

## Relacionamentos

Decididos em 12/10/2026:

- **Voo -> Reserva:** 1 para N - um voo tem várias reservas (o 1 para 1 do
  ER inicial impedia vender mais de um lugar por voo).
- **Passageiro -> Reserva:** 1 para N - um passageiro tem várias reservas.
- **Aeronave -> Voo:** 1 para N - uma aeronave opera vários voos.
- **Rota -> Voo:** 1 para N - uma rota tem vários voos.
- **Usuario -> Passageiro / Funcionario:** 1 para 1 - cada passageiro ou
  funcionário que entra no sistema tem um usuário.
- **Destino -> Rota:** 1 para N, pela chave `DestinoId` (decidido em
  12/10/2026).
- **Usuario -> RefreshToken / CodigoVerificacao:** 1 para N (ADR-0003).
- **Reserva -> ReservaLog:** 1 para N (auditoria, ADR-0004).
- **Funcionario x Voo:** N para N, pela tabela `Tripulacao` - um voo tem
  vários funcionários e um funcionário trabalha em vários voos. A tripulação é
  escalada por voo, não por aeronave, porque a mesma aeronave voa com
  tripulações diferentes. Assim, funcionários sem aeronave (diretoria, TI,
  atendimento) não precisam de nenhuma coluna vazia. Opções descartadas:
  `AeronaveId` opcional no funcionário (significado errado e retrabalho se o
  sistema precisar saber quem tripula cada voo) e tripulação em uma tabela
  separada dos outros funcionários (cadastro duplicado).

## Scripts do banco

Criados em 26/10/2026 a partir do modelo lógico acima (o Isaak revisa e roda
no SQL Server do Docker, que ainda não existe nesta data). Ordem para rodar:

| Arquivo | O que faz |
|---|---|
| `database/migrations/0001_criar_tabelas.sql` | Cria o banco `SkyCrew` e as 13 tabelas, com chaves, `CHECK`, valores padrão e índices |
| `database/migrations/0002_procedures_triggers.sql` | Cria as 6 procedures e os 2 triggers |
| `database/migrations/0003_usuario_aplicacao.sql` | Cria o login `skycrew_app` da API, com pouca permissão (senha vem do `.env`) |
| `database/seed/dados-teste.sql` | Carga de teste, toda fictícia (só em desenvolvimento) |

O `database/schema.sql` junta o 0001 e o 0002 e mostra o banco completo.

**Erros das procedures:** cada regra quebrada usa `THROW` com um número que
leva o código HTTP: 50400 (dado inválido), 50404 (não existe), 50409 (regra
impediu). A API tira 50000 do número, responde com esse código e repassa a
mensagem, que é curta e sem detalhe interno (ex: `THROW 50409, N'Voo
lotado.', 1` vira 409 + `{ "mensagem": "Voo lotado." }`).

## Procedures

| Procedure | Regras | O que faz | Quem chama |
|---|---|---|---|
| `usp_CadastrarVoo` | RN-02, RN-03 | Confere rota e aeronave ativas, horário de chegada depois da partida, aeronave livre no horário e número repetido no mesmo horário; cria o voo `Programado` | `POST /voos` |
| `usp_AlterarVoo` | RN-02, RN-03 | As mesmas conferências, sem contar o próprio voo; recusa voo `Concluído` ou `Cancelado` | `PUT /voos/{id}` |
| `usp_AtualizarStatusVoo` | RN-01 | Só aceita os caminhos de status permitidos (ex: `Programado` -> `Embarque`); `Concluído` e `Cancelado` são finais | `PATCH /voos/{id}/status` |
| `usp_CriarReserva` | RN-04 a RN-07 | Confere voo aberto e no futuro, reserva repetida e lotação; grava a reserva com o preço base da rota naquele momento | `POST /reservas` |
| `usp_FazerCheckin` | RN-10 a RN-12 | Confere a janela de 48 h a 1 h antes da partida e grava o check-in com o código de embarque sorteado pela API (item 11, se der tempo) | `POST /reservas/{id}/checkin` (ainda não feita) |
| `usp_ObterDashboard` | RN-17 | Conta voos do dia, voos atrasados ou cancelados, passageiros ativos, vendas e soma as receitas do período | `GET /dashboard` |

**Concorrência:** as procedures que conferem e gravam rodam numa transação
com `SET XACT_ABORT ON` (qualquer erro desfaz tudo) e travam o que conferem.
Na `usp_CriarReserva`, a trava `UPDLOCK` na linha do voo faz as reservas do
mesmo voo esperarem uma pela outra, então duas pessoas nunca ficam com o
último lugar (ADR-0004). Na `usp_CadastrarVoo`, a trava `UPDLOCK, HOLDLOCK`
impede dois cadastros ao mesmo tempo de colocar a mesma aeronave em dois
voos.

## Triggers

| Trigger | Tabela | Quando dispara | O que faz |
|---|---|---|---|
| `tr_Voo_CancelarReservas` | `Voo` | Depois de um `UPDATE` que muda o `Status` | Se o voo virou `Cancelado`, todas as reservas `Confirmada` dele viram `Cancelada` (RN-09) |
| `tr_Reserva_Auditoria` | `Reserva` | Depois de `INSERT` e `UPDATE` | Grava em `ReservaLog` quando a reserva é criada, cancelada ou faz check-in, com o status anterior, o novo e quem fez |

**Quem fez a mudança:** o `tr_Reserva_Auditoria` lê o usuário do
`SESSION_CONTEXT(N'UsuarioId')`, gravado pela API a cada conexão aberta
(`Data/SessionContextInterceptor.cs`, ADR-0004). Quando a mudança vem de
outro trigger (`TRIGGER_NESTLEVEL() > 1`, ex: o cancelamento automático da
RN-09), o usuário fica nulo, como pede a decisão 4.

## Estratégias de otimização

- Índice em `Voo.HorarioPartida` (com `Status` incluído): busca de voos por
  data e contagens do dashboard.
- Índice em `Voo (AeronaveId, HorarioPartida)`: conferência de horário
  sobreposto da RN-03 sem ler a tabela inteira.
- Índice em `Reserva (VooId, Status)`: contagem de lugares ocupados (RN-05) e
  lugares disponíveis na lista de voos.
- Índice em `Reserva.CriadaEm` (com `Status` e `Valor` incluídos): vendas e
  receitas do dashboard sem voltar à tabela (RN-17).
- Índice em `Despesa.Data`: gastos por período (item 19).
- Índices filtrados: `Reserva (PassageiroId, VooId) WHERE Status =
  'Confirmada'` (RN-06) e `CodigoEmbarque WHERE CodigoEmbarque IS NOT NULL`
  (único só quando preenchido). Ficam menores, porque só guardam as linhas
  que interessam.
- Índices em `RefreshToken.UsuarioId` e `CodigoVerificacao (UsuarioId,
  Finalidade)`: logout e troca de código sem varrer a tabela.
- CPF como `char(11)` e mapeado como texto não Unicode no EF Core: sem isso o
  EF mandaria `nvarchar` e o SQL Server deixaria de usar o índice do CPF.
- Listas de voos e reservas sempre paginadas (máximo 100 por página).

## Mecanismos de segurança

Verificações do banco em `docs/10-seguranca.md` (SEG-30 a SEG-34).

- A API usa o login `skycrew_app`, nunca o `sa`: só lê, grava e executa as
  procedures (`db_datareader`, `db_datawriter`, `EXECUTE`), e `DELETE` é
  negado, porque nada é excluído (SEG-30). A senha vem do `.env`, por
  variável do `sqlcmd`.
- Procedures sem SQL montado por texto: todos os valores entram como
  parâmetro (SEG-31). A API também só usa parâmetros (`SqlParameter`).
- Regras críticas garantidas no banco (procedures, `CHECK`, índices únicos),
  mesmo se alguém chamar sem passar pela API.
- Senhas só como hash do `PasswordHasher` (ADR-0002); códigos do segundo
  fator e refresh tokens só como hash de 32 bytes (`binary(32)`, ADR-0003).
- Auditoria das reservas em `ReservaLog`, com quem fez cada mudança (SEG-32).
- Nenhuma coluna de raça, etnia, religião ou origem (RN-21, SEG-33).
- Carga de teste com aviso de dados fictícios no topo, e-mails `.example`,
  nomes com "Teste" e CPFs da sequência de teste (SEG-34).
