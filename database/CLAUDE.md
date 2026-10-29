# Database - SkyCrew (SQL Server)

**Responsável:** Isaak (4ª pessoa)
**Stack:** Microsoft SQL Server

## Contexto

Ver `../CLAUDE.md` para o contexto geral e `../docs/07-banco-dados.md` para as
decisões documentadas do modelo de dados.

## Escopo desta pasta

- `schema.sql` - o banco completo como está agora (0001 + 0002 juntos)
- `migrations/` - evolução incremental do schema:
  `0001_criar_tabelas.sql`, `0002_procedures_triggers.sql` e
  `0003_usuario_aplicacao.sql` (login da API, senha pelo `sqlcmd -v SenhaApp=...`)
- `seed/dados-teste.sql` - carga de teste fictícia (só desenvolvimento)

Escritos em 26/10/2026 a partir do modelo lógico do `docs/07` e **ainda não
rodados num SQL Server** (não havia banco na máquina). Isaak: revisar e rodar
assim que o Docker do Vinícius subir (ordem em `../web/src/README.md`,
seção "Banco"). Ao criar uma migration nova, gerar o `schema.sql` de novo.

## Decisões já tomadas

Valor em reais como `decimal(10,2)` (nunca `float`), status do voo, status da
reserva e reserva sem assento. Lista completa em `../docs/07-banco-dados.md`,
seção "Decisões já tomadas".

## Segurança e dados fictícios

- Verificações desta frente: `../docs/10-seguranca.md`, SEG-30 a SEG-34.
- Arquivo de dados de teste começa com
  `-- DADOS FICTÍCIOS: nenhum dado pertence a pessoa ou empresa real`.
  Nomes com "Teste", e-mails `.example`, CPF de teste em sequência (`00000000001`,
  `00000000002`...), prefixo
  `PR-SK01`.

## Contas de teste

Todas fictícias, com a senha fictícia de teste do `../docs/10-seguranca.md`
(seção 1). Criadas pelo `seed/dados-teste.sql`.

| E-mail | Perfil | Observação |
|---|---|---|
| `admin.teste@skycrew.example` | Administrador (TI) | Carlos Teste Lima |
| `atendente.teste@skycrew.example` | Atendente | Bruna Teste Rocha |
| `operacoes.teste@skycrew.example` | Operações | Diego Teste Alves |
| `administrativo.teste@skycrew.example` | Administrativo | Elisa Teste Prado |
| `financeiro.teste@skycrew.example` | Financeiro | Fabio Teste Nunes |
| `diretoria.teste@skycrew.example` | Diretoria | Gabriela Teste Dias |
| `ana.teste@skycrew.example` | Passageiro | Ana Teste Souza, CPF de teste 000.000.000-01 |
| `passageiro.teste@skycrew.example` | Passageiro | Nome social "Bia Teste" (RN-20), CPF 000.000.000-02 |
| `pedro.teste@skycrew.example` | Passageiro | Sem reservas; CPF 000.000.000-03 |
| `carla.teste@skycrew.example` | Passageiro | Conta `Pendente` (testar a confirmação do cadastro); CPF 000.000.000-04 |

Voos de teste (horários contados a partir de quando a carga roda): SKY-1001
(daqui a 3 dias), SKY-1002 (30 h, janela do check-in), SKY-1003 (6 h,
`Atrasado`, aeronave PR-SK03 com 3 lugares e 2 já ocupados, para testar a
lotação), SKY-1004 (ontem, `Concluído`), SKY-1005 (`Cancelado`) e SKY-1006
(10 h, o passageiro já não cancela sozinho, RN-08).

## Convenções

Decididas em 12/10/2026 (Alexandre; Isaak revisa). Detalhes no ADR-0004.

- **Nomes:** tabelas e colunas em PascalCase, tabela no singular, sem acento
  (ex: `Voo`, `Reserva`, `Funcionario`, `Usuario`). É o padrão do EF Core e bate
  com os diagramas de classes, então não precisa de mapeamento.
- **Chaves:** chave primária sempre `Id` (`int IDENTITY`); chave estrangeira
  sempre `<Tabela>Id` (ex: `VooId`, `PassageiroId`).
- **Onde fica cada regra:** cadastros comuns pelo EF Core; procedures e
  triggers só nas regras críticas (lista no ADR-0004).
- **Prefixos:** procedures com `usp_` (nunca `sp_`, ver ADR-0004), triggers
  com `tr_<Tabela>_<Acao>` (ex: `tr_Voo_CancelarReservas`).
- **Mudanças no banco:** um arquivo SQL numerado por mudança em `migrations/`
  (ex: `0001_criar_tabelas.sql`). Nunca editar um arquivo já aplicado: criar
  um novo. O `schema.sql` mostra o banco completo como está agora.
- **Dados de teste:** sempre fictícios e marcados como tal (regra do
  `CLAUDE.md` da raiz).
