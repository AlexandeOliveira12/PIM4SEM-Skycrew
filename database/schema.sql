-- =============================================================================
-- SkyCrew - schema.sql: o banco completo como está agora
-- Gerado juntando, em ordem, database/migrations/0001_criar_tabelas.sql e
-- 0002_procedures_triggers.sql. O 0003 (login da aplicação) fica de fora
-- porque precisa da senha do .env. Ao criar uma migration nova, gerar este
-- arquivo de novo (database/CLAUDE.md).
-- =============================================================================

-- =============================================================================
-- SkyCrew - 0001: cria o banco e as 13 tabelas
-- Base: modelo lógico fechado em 12/10/2026 (docs/07-banco-dados.md).
-- Regras de todas as tabelas: chave Id, textos nvarchar, dinheiro decimal(10,2),
-- datas datetime2 em UTC, nada é excluído (coluna Ativo ou status).
-- Nunca editar este arquivo depois de aplicado: criar um 0004, 0005...
-- (database/CLAUDE.md, "Mudanças no banco").
-- =============================================================================

IF DB_ID(N'SkyCrew') IS NULL
    CREATE DATABASE SkyCrew COLLATE Latin1_General_100_CI_AS_SC;
GO

USE SkyCrew;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- -----------------------------------------------------------------------------
-- Usuario: login de passageiros e funcionários (RN-13, RN-14, RN-15, RN-16)
-- -----------------------------------------------------------------------------
CREATE TABLE dbo.Usuario (
    Id               int            IDENTITY(1,1) NOT NULL CONSTRAINT PK_Usuario PRIMARY KEY,
    Email            nvarchar(254)  NOT NULL CONSTRAINT UQ_Usuario_Email UNIQUE,
    SenhaHash        nvarchar(256)  NULL,   -- nulo até o primeiro acesso do funcionário (ADR-0002)
    Perfil           nvarchar(20)   NOT NULL
        CONSTRAINT CK_Usuario_Perfil CHECK (Perfil IN (N'Passageiro', N'Atendente', N'Operações',
            N'Administrativo', N'Financeiro', N'Diretoria', N'Administrador')),
    Status           nvarchar(10)   NOT NULL CONSTRAINT DF_Usuario_Status DEFAULT N'Pendente'
        CONSTRAINT CK_Usuario_Status CHECK (Status IN (N'Pendente', N'Ativo', N'Bloqueado')),
    TentativasFalhas int            NOT NULL CONSTRAINT DF_Usuario_TentativasFalhas DEFAULT 0
        CONSTRAINT CK_Usuario_TentativasFalhas CHECK (TentativasFalhas >= 0),
    BloqueadoAte     datetime2      NULL,   -- bloqueio temporário de 15 min (RN-15)
    CriadoEm         datetime2      NOT NULL CONSTRAINT DF_Usuario_CriadoEm DEFAULT SYSUTCDATETIME()
);
GO

-- -----------------------------------------------------------------------------
-- Passageiro (RN-13, RN-20, RN-21: sem raça, etnia, religião ou origem)
-- -----------------------------------------------------------------------------
CREATE TABLE dbo.Passageiro (
    Id          int           IDENTITY(1,1) NOT NULL CONSTRAINT PK_Passageiro PRIMARY KEY,
    UsuarioId   int           NOT NULL
        CONSTRAINT FK_Passageiro_Usuario REFERENCES dbo.Usuario (Id)
        CONSTRAINT UQ_Passageiro_UsuarioId UNIQUE,
    Nome        nvarchar(150) NOT NULL,  -- nome civil, vai na passagem
    NomeSocial  nvarchar(150) NULL,
    Cpf         char(11)      NOT NULL
        CONSTRAINT UQ_Passageiro_Cpf UNIQUE
        CONSTRAINT CK_Passageiro_Cpf CHECK (LEN(Cpf) = 11 AND Cpf NOT LIKE '%[^0-9]%'),
    Ativo       bit           NOT NULL CONSTRAINT DF_Passageiro_Ativo DEFAULT 1
);
GO

-- -----------------------------------------------------------------------------
-- Funcionario
-- -----------------------------------------------------------------------------
CREATE TABLE dbo.Funcionario (
    Id         int           IDENTITY(1,1) NOT NULL CONSTRAINT PK_Funcionario PRIMARY KEY,
    UsuarioId  int           NOT NULL
        CONSTRAINT FK_Funcionario_Usuario REFERENCES dbo.Usuario (Id)
        CONSTRAINT UQ_Funcionario_UsuarioId UNIQUE,
    Nome       nvarchar(150) NOT NULL,
    Cargo      nvarchar(60)  NOT NULL,
    Matricula  nvarchar(20)  NOT NULL CONSTRAINT UQ_Funcionario_Matricula UNIQUE,
    Ativo      bit           NOT NULL CONSTRAINT DF_Funcionario_Ativo DEFAULT 1
);
GO

-- -----------------------------------------------------------------------------
-- Aeronave
-- -----------------------------------------------------------------------------
CREATE TABLE dbo.Aeronave (
    Id          int          IDENTITY(1,1) NOT NULL CONSTRAINT PK_Aeronave PRIMARY KEY,
    Prefixo     nvarchar(10) NOT NULL CONSTRAINT UQ_Aeronave_Prefixo UNIQUE,  -- ex fictício: PR-SK01
    Modelo      nvarchar(60) NOT NULL,
    Capacidade  int          NOT NULL CONSTRAINT CK_Aeronave_Capacidade CHECK (Capacidade > 0),
    Ativo       bit          NOT NULL CONSTRAINT DF_Aeronave_Ativo DEFAULT 1
);
GO

-- -----------------------------------------------------------------------------
-- Destino: cidade de destino e texto de cultura (RN-19)
-- -----------------------------------------------------------------------------
CREATE TABLE dbo.Destino (
    Id            int           IDENTITY(1,1) NOT NULL CONSTRAINT PK_Destino PRIMARY KEY,
    Cidade        nvarchar(100) NOT NULL CONSTRAINT UQ_Destino_Cidade UNIQUE,
    TextoCultura  nvarchar(500) NULL,
    Ativo         bit           NOT NULL CONSTRAINT DF_Destino_Ativo DEFAULT 1
);
GO

-- -----------------------------------------------------------------------------
-- Rota (RN-07: preço base)
-- -----------------------------------------------------------------------------
CREATE TABLE dbo.Rota (
    Id            int            IDENTITY(1,1) NOT NULL CONSTRAINT PK_Rota PRIMARY KEY,
    CidadeOrigem  nvarchar(100)  NOT NULL,
    DestinoId     int            NOT NULL CONSTRAINT FK_Rota_Destino REFERENCES dbo.Destino (Id),
    PrecoBase     decimal(10,2)  NOT NULL CONSTRAINT CK_Rota_PrecoBase CHECK (PrecoBase >= 0),
    Ativo         bit            NOT NULL CONSTRAINT DF_Rota_Ativo DEFAULT 1,
    CONSTRAINT UQ_Rota_OrigemDestino UNIQUE (CidadeOrigem, DestinoId)
);
GO

-- -----------------------------------------------------------------------------
-- Voo (RN-01, RN-02, RN-03). Sem coluna Ativo: o voo é cancelado pelo status.
-- -----------------------------------------------------------------------------
CREATE TABLE dbo.Voo (
    Id              int           IDENTITY(1,1) NOT NULL CONSTRAINT PK_Voo PRIMARY KEY,
    Numero          nvarchar(10)  NOT NULL,  -- ex fictício: SKY-1001
    RotaId          int           NOT NULL CONSTRAINT FK_Voo_Rota REFERENCES dbo.Rota (Id),
    AeronaveId      int           NOT NULL CONSTRAINT FK_Voo_Aeronave REFERENCES dbo.Aeronave (Id),
    HorarioPartida  datetime2     NOT NULL,
    HorarioChegada  datetime2     NOT NULL,
    Status          nvarchar(12)  NOT NULL CONSTRAINT DF_Voo_Status DEFAULT N'Programado'
        CONSTRAINT CK_Voo_Status CHECK (Status IN (N'Programado', N'Embarque', N'Atrasado',
            N'Cancelado', N'Concluído')),
    CONSTRAINT CK_Voo_Horarios CHECK (HorarioChegada > HorarioPartida),
    CONSTRAINT UQ_Voo_NumeroPartida UNIQUE (Numero, HorarioPartida)
);
GO

CREATE INDEX IX_Voo_HorarioPartida ON dbo.Voo (HorarioPartida) INCLUDE (Status);
CREATE INDEX IX_Voo_AeronaveId_HorarioPartida ON dbo.Voo (AeronaveId, HorarioPartida)
    INCLUDE (HorarioChegada, Status);
CREATE INDEX IX_Voo_RotaId ON dbo.Voo (RotaId);
GO

-- -----------------------------------------------------------------------------
-- Tripulacao: N para N entre Voo e Funcionario (RN-22)
-- -----------------------------------------------------------------------------
CREATE TABLE dbo.Tripulacao (
    Id             int           IDENTITY(1,1) NOT NULL CONSTRAINT PK_Tripulacao PRIMARY KEY,
    VooId          int           NOT NULL CONSTRAINT FK_Tripulacao_Voo REFERENCES dbo.Voo (Id),
    FuncionarioId  int           NOT NULL CONSTRAINT FK_Tripulacao_Funcionario REFERENCES dbo.Funcionario (Id),
    Funcao         nvarchar(12)  NOT NULL
        CONSTRAINT CK_Tripulacao_Funcao CHECK (Funcao IN (N'Piloto', N'Copiloto', N'Comissário')),
    Ativo          bit           NOT NULL CONSTRAINT DF_Tripulacao_Ativo DEFAULT 1,
    CONSTRAINT UQ_Tripulacao_VooFuncionario UNIQUE (VooId, FuncionarioId)
);
GO

CREATE INDEX IX_Tripulacao_FuncionarioId ON dbo.Tripulacao (FuncionarioId);
GO

-- -----------------------------------------------------------------------------
-- Reserva (RN-04 a RN-12). Criada só pela usp_CriarReserva (0002).
-- -----------------------------------------------------------------------------
CREATE TABLE dbo.Reserva (
    Id              int            IDENTITY(1,1) NOT NULL CONSTRAINT PK_Reserva PRIMARY KEY,
    PassageiroId    int            NOT NULL CONSTRAINT FK_Reserva_Passageiro REFERENCES dbo.Passageiro (Id),
    VooId           int            NOT NULL CONSTRAINT FK_Reserva_Voo REFERENCES dbo.Voo (Id),
    Valor           decimal(10,2)  NOT NULL CONSTRAINT CK_Reserva_Valor CHECK (Valor >= 0),
    FormaPagamento  nvarchar(20)   NOT NULL
        CONSTRAINT CK_Reserva_FormaPagamento CHECK (FormaPagamento IN (N'Pix', N'Cartão de crédito',
            N'Cartão de débito')),
    Status          nvarchar(10)   NOT NULL CONSTRAINT DF_Reserva_Status DEFAULT N'Confirmada'
        CONSTRAINT CK_Reserva_Status CHECK (Status IN (N'Confirmada', N'Cancelada')),
    CriadaEm        datetime2      NOT NULL CONSTRAINT DF_Reserva_CriadaEm DEFAULT SYSUTCDATETIME(),
    CanceladaEm     datetime2      NULL,
    CheckinEm       datetime2      NULL,
    CodigoEmbarque  nvarchar(12)   NULL,
    -- cancelada <=> tem data de cancelamento
    CONSTRAINT CK_Reserva_Cancelamento CHECK (
        (Status = N'Cancelada' AND CanceladaEm IS NOT NULL) OR (Status = N'Confirmada' AND CanceladaEm IS NULL)),
    -- check-in e código de embarque andam juntos (RN-12)
    CONSTRAINT CK_Reserva_Checkin CHECK (
        (CheckinEm IS NULL AND CodigoEmbarque IS NULL) OR (CheckinEm IS NOT NULL AND CodigoEmbarque IS NOT NULL))
);
GO

-- RN-06: uma reserva confirmada por passageiro por voo
CREATE UNIQUE INDEX UX_Reserva_PassageiroVoo_Confirmada ON dbo.Reserva (PassageiroId, VooId)
    WHERE Status = N'Confirmada';
-- RN-05: contar lugares ocupados do voo
CREATE INDEX IX_Reserva_VooId_Status ON dbo.Reserva (VooId, Status);
-- RN-17: vendas e receitas do dashboard por período
CREATE INDEX IX_Reserva_CriadaEm ON dbo.Reserva (CriadaEm) INCLUDE (Status, Valor);
-- RN-12: código de embarque único quando preenchido
CREATE UNIQUE INDEX UX_Reserva_CodigoEmbarque ON dbo.Reserva (CodigoEmbarque)
    WHERE CodigoEmbarque IS NOT NULL;
GO

-- -----------------------------------------------------------------------------
-- ReservaLog: auditoria das reservas, preenchida pelo tr_Reserva_Auditoria (ADR-0004)
-- -----------------------------------------------------------------------------
CREATE TABLE dbo.ReservaLog (
    Id              bigint        IDENTITY(1,1) NOT NULL CONSTRAINT PK_ReservaLog PRIMARY KEY,
    ReservaId       int           NOT NULL CONSTRAINT FK_ReservaLog_Reserva REFERENCES dbo.Reserva (Id),
    Acao            nvarchar(20)  NOT NULL
        CONSTRAINT CK_ReservaLog_Acao CHECK (Acao IN (N'Criada', N'Cancelada', N'Checkin')),
    StatusAnterior  nvarchar(10)  NULL,
    StatusNovo      nvarchar(10)  NOT NULL,
    UsuarioId       int           NULL CONSTRAINT FK_ReservaLog_Usuario REFERENCES dbo.Usuario (Id),
    Em              datetime2     NOT NULL CONSTRAINT DF_ReservaLog_Em DEFAULT SYSUTCDATETIME()
);
GO

CREATE INDEX IX_ReservaLog_ReservaId ON dbo.ReservaLog (ReservaId);
GO

-- -----------------------------------------------------------------------------
-- Despesa: gastos do dashboard financeiro (RN-17, item 19 - se der tempo)
-- -----------------------------------------------------------------------------
CREATE TABLE dbo.Despesa (
    Id         int            IDENTITY(1,1) NOT NULL CONSTRAINT PK_Despesa PRIMARY KEY,
    Descricao  nvarchar(200)  NOT NULL,
    Valor      decimal(10,2)  NOT NULL CONSTRAINT CK_Despesa_Valor CHECK (Valor > 0),
    Data       date           NOT NULL,
    Categoria  nvarchar(50)   NOT NULL,
    Ativo      bit            NOT NULL CONSTRAINT DF_Despesa_Ativo DEFAULT 1
);
GO

CREATE INDEX IX_Despesa_Data ON dbo.Despesa (Data) INCLUDE (Valor, Ativo);
GO

-- -----------------------------------------------------------------------------
-- RefreshToken: sessão de 3 dias, trocada a cada uso (ADR-0003)
-- -----------------------------------------------------------------------------
CREATE TABLE dbo.RefreshToken (
    Id                bigint     IDENTITY(1,1) NOT NULL CONSTRAINT PK_RefreshToken PRIMARY KEY,
    UsuarioId         int        NOT NULL CONSTRAINT FK_RefreshToken_Usuario REFERENCES dbo.Usuario (Id),
    TokenHash         binary(32) NOT NULL CONSTRAINT UQ_RefreshToken_TokenHash UNIQUE,
    CriadoEm          datetime2  NOT NULL CONSTRAINT DF_RefreshToken_CriadoEm DEFAULT SYSUTCDATETIME(),
    ExpiraEm          datetime2  NOT NULL,
    RevogadoEm        datetime2  NULL,
    SubstituidoPorId  bigint     NULL CONSTRAINT FK_RefreshToken_SubstituidoPor REFERENCES dbo.RefreshToken (Id)
);
GO

CREATE INDEX IX_RefreshToken_UsuarioId ON dbo.RefreshToken (UsuarioId) INCLUDE (RevogadoEm);
GO

-- -----------------------------------------------------------------------------
-- CodigoVerificacao: códigos do segundo fator (ADR-0003, RN-14)
-- -----------------------------------------------------------------------------
CREATE TABLE dbo.CodigoVerificacao (
    Id           bigint        IDENTITY(1,1) NOT NULL CONSTRAINT PK_CodigoVerificacao PRIMARY KEY,
    UsuarioId    int           NOT NULL CONSTRAINT FK_CodigoVerificacao_Usuario REFERENCES dbo.Usuario (Id),
    Finalidade   nvarchar(15)  NOT NULL
        CONSTRAINT CK_CodigoVerificacao_Finalidade CHECK (Finalidade IN (N'Login', N'Cadastro',
            N'PrimeiroAcesso', N'TrocarSenha', N'TrocarEmail')),
    CodigoHash   binary(32)    NOT NULL,  -- HMAC-SHA256 do código de 8 caracteres
    DesafioHash  binary(32)    NULL,      -- hash do cookie mfa_pendente (só no login)
    CriadoEm     datetime2     NOT NULL CONSTRAINT DF_CodigoVerificacao_CriadoEm DEFAULT SYSUTCDATETIME(),
    ExpiraEm     datetime2     NOT NULL,
    Tentativas   int           NOT NULL CONSTRAINT DF_CodigoVerificacao_Tentativas DEFAULT 0
        CONSTRAINT CK_CodigoVerificacao_Tentativas CHECK (Tentativas BETWEEN 0 AND 5),
    Reenvios     int           NOT NULL CONSTRAINT DF_CodigoVerificacao_Reenvios DEFAULT 0
        CONSTRAINT CK_CodigoVerificacao_Reenvios CHECK (Reenvios BETWEEN 0 AND 3),
    UsadoEm      datetime2     NULL
);
GO

CREATE INDEX IX_CodigoVerificacao_UsuarioId_Finalidade ON dbo.CodigoVerificacao (UsuarioId, Finalidade);
CREATE UNIQUE INDEX UX_CodigoVerificacao_DesafioHash ON dbo.CodigoVerificacao (DesafioHash)
    WHERE DesafioHash IS NOT NULL;
GO

-- =============================================================================
-- SkyCrew - 0002: procedures e triggers das regras críticas (ADR-0004)
--
-- Erros de regra de negócio usam THROW com um número que carrega o código
-- HTTP: 50400 = 400 (dado inválido), 50404 = 404 (não existe), 50409 = 409
-- (regra impediu). A API (Data/ErrosSql.cs) transforma o número na resposta
-- e repassa a mensagem, que é sempre curta e sem detalhe interno.
--
-- Todas as procedures usam SET XACT_ABORT ON: qualquer erro desfaz a
-- transação inteira.
-- =============================================================================

USE SkyCrew;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- -----------------------------------------------------------------------------
-- usp_CadastrarVoo - RN-02 e RN-03
-- Cria o voo com status Programado. Recusa se a rota ou a aeronave não
-- existirem (ou estiverem inativas), se a aeronave já estiver em outro voo
-- num horário que se cruza, ou se o mesmo número já existir no mesmo horário.
-- A trava (UPDLOCK, HOLDLOCK) impede que dois cadastros ao mesmo tempo
-- coloquem a mesma aeronave em dois voos.
-- -----------------------------------------------------------------------------
CREATE OR ALTER PROCEDURE dbo.usp_CadastrarVoo
    @Numero          nvarchar(10),
    @RotaId          int,
    @AeronaveId      int,
    @HorarioPartida  datetime2,
    @HorarioChegada  datetime2,
    @VooId           int OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @HorarioChegada <= @HorarioPartida
        THROW 50400, N'O horário de chegada precisa ser depois do horário de partida.', 1;

    BEGIN TRANSACTION;

    IF NOT EXISTS (SELECT 1 FROM dbo.Rota WHERE Id = @RotaId AND Ativo = 1)
        THROW 50400, N'Rota não encontrada.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.Aeronave WHERE Id = @AeronaveId AND Ativo = 1)
        THROW 50400, N'Aeronave não encontrada.', 1;

    IF EXISTS (
        SELECT 1 FROM dbo.Voo WITH (UPDLOCK, HOLDLOCK)
        WHERE AeronaveId = @AeronaveId
          AND Status <> N'Cancelado'
          AND HorarioPartida < @HorarioChegada
          AND HorarioChegada > @HorarioPartida)
        THROW 50409, N'A aeronave já está em outro voo nesse horário.', 1;

    IF EXISTS (
        SELECT 1 FROM dbo.Voo WITH (UPDLOCK, HOLDLOCK)
        WHERE Numero = @Numero AND HorarioPartida = @HorarioPartida)
        THROW 50409, N'Já existe um voo com esse número nesse horário.', 1;

    INSERT INTO dbo.Voo (Numero, RotaId, AeronaveId, HorarioPartida, HorarioChegada, Status)
    VALUES (@Numero, @RotaId, @AeronaveId, @HorarioPartida, @HorarioChegada, N'Programado');

    SET @VooId = CAST(SCOPE_IDENTITY() AS int);

    COMMIT TRANSACTION;
END;
GO

-- -----------------------------------------------------------------------------
-- usp_AlterarVoo - RN-02 e RN-03 na edição (PUT /voos/{id})
-- Mesmas conferências do cadastro, sem contar o próprio voo. Voo Concluído
-- ou Cancelado não muda mais.
-- -----------------------------------------------------------------------------
CREATE OR ALTER PROCEDURE dbo.usp_AlterarVoo
    @VooId           int,
    @Numero          nvarchar(10),
    @RotaId          int,
    @AeronaveId      int,
    @HorarioPartida  datetime2,
    @HorarioChegada  datetime2
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @HorarioChegada <= @HorarioPartida
        THROW 50400, N'O horário de chegada precisa ser depois do horário de partida.', 1;

    BEGIN TRANSACTION;

    DECLARE @StatusAtual nvarchar(12);

    SELECT @StatusAtual = Status FROM dbo.Voo WITH (UPDLOCK) WHERE Id = @VooId;

    IF @StatusAtual IS NULL
        THROW 50404, N'Voo não encontrado.', 1;

    IF @StatusAtual IN (N'Concluído', N'Cancelado')
        THROW 50409, N'Voo concluído ou cancelado não pode ser alterado.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.Rota WHERE Id = @RotaId AND Ativo = 1)
        THROW 50400, N'Rota não encontrada.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.Aeronave WHERE Id = @AeronaveId AND Ativo = 1)
        THROW 50400, N'Aeronave não encontrada.', 1;

    IF EXISTS (
        SELECT 1 FROM dbo.Voo WITH (UPDLOCK, HOLDLOCK)
        WHERE AeronaveId = @AeronaveId
          AND Id <> @VooId
          AND Status <> N'Cancelado'
          AND HorarioPartida < @HorarioChegada
          AND HorarioChegada > @HorarioPartida)
        THROW 50409, N'A aeronave já está em outro voo nesse horário.', 1;

    IF EXISTS (
        SELECT 1 FROM dbo.Voo WITH (UPDLOCK, HOLDLOCK)
        WHERE Numero = @Numero AND HorarioPartida = @HorarioPartida AND Id <> @VooId)
        THROW 50409, N'Já existe um voo com esse número nesse horário.', 1;

    UPDATE dbo.Voo
    SET Numero = @Numero,
        RotaId = @RotaId,
        AeronaveId = @AeronaveId,
        HorarioPartida = @HorarioPartida,
        HorarioChegada = @HorarioChegada
    WHERE Id = @VooId;

    COMMIT TRANSACTION;
END;
GO

-- -----------------------------------------------------------------------------
-- usp_AtualizarStatusVoo - RN-01
-- Caminhos permitidos:
--   Programado -> Embarque, Atrasado ou Cancelado
--   Embarque   -> Concluído ou Atrasado
--   Atrasado   -> Embarque ou Cancelado
-- Concluído e Cancelado são finais. Virar Cancelado dispara o
-- tr_Voo_CancelarReservas (RN-09).
-- -----------------------------------------------------------------------------
CREATE OR ALTER PROCEDURE dbo.usp_AtualizarStatusVoo
    @VooId       int,
    @NovoStatus  nvarchar(12)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @NovoStatus IS NULL OR @NovoStatus NOT IN (N'Programado', N'Embarque', N'Atrasado', N'Cancelado', N'Concluído')
        THROW 50400, N'Status do voo inválido.', 1;

    BEGIN TRANSACTION;

    DECLARE @StatusAtual nvarchar(12);

    SELECT @StatusAtual = Status FROM dbo.Voo WITH (UPDLOCK) WHERE Id = @VooId;

    IF @StatusAtual IS NULL
        THROW 50404, N'Voo não encontrado.', 1;

    IF NOT (
           (@StatusAtual = N'Programado' AND @NovoStatus IN (N'Embarque', N'Atrasado', N'Cancelado'))
        OR (@StatusAtual = N'Embarque'   AND @NovoStatus IN (N'Concluído', N'Atrasado'))
        OR (@StatusAtual = N'Atrasado'   AND @NovoStatus IN (N'Embarque', N'Cancelado')))
        THROW 50409, N'Mudança de status não permitida.', 1;

    UPDATE dbo.Voo SET Status = @NovoStatus WHERE Id = @VooId;

    COMMIT TRANSACTION;
END;
GO

-- -----------------------------------------------------------------------------
-- usp_CriarReserva - RN-04, RN-05, RN-06 e RN-07
-- Confere o voo (aberto e com partida no futuro), a reserva repetida e a
-- lotação, e grava a reserva com o preço base da rota naquele momento.
-- A trava UPDLOCK na linha do voo faz as reservas do mesmo voo esperarem uma
-- pela outra: duas pessoas nunca ficam com o último lugar (ADR-0004).
-- -----------------------------------------------------------------------------
CREATE OR ALTER PROCEDURE dbo.usp_CriarReserva
    @PassageiroId    int,
    @VooId           int,
    @FormaPagamento  nvarchar(20),
    @ReservaId       int OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @FormaPagamento IS NULL OR @FormaPagamento NOT IN (N'Pix', N'Cartão de crédito', N'Cartão de débito')
        THROW 50400, N'Forma de pagamento inválida.', 1;

    BEGIN TRANSACTION;

    IF NOT EXISTS (
        SELECT 1
        FROM dbo.Passageiro p
        JOIN dbo.Usuario u ON u.Id = p.UsuarioId
        WHERE p.Id = @PassageiroId AND p.Ativo = 1 AND u.Status = N'Ativo')
        THROW 50404, N'Passageiro não encontrado.', 1;

    DECLARE @StatusVoo nvarchar(12), @Partida datetime2, @Capacidade int, @Preco decimal(10,2), @Ocupados int;

    SELECT @StatusVoo = v.Status,
           @Partida = v.HorarioPartida,
           @Capacidade = a.Capacidade,
           @Preco = r.PrecoBase
    FROM dbo.Voo v WITH (UPDLOCK)
    JOIN dbo.Aeronave a ON a.Id = v.AeronaveId
    JOIN dbo.Rota r ON r.Id = v.RotaId
    WHERE v.Id = @VooId;

    IF @StatusVoo IS NULL
        THROW 50404, N'Voo não encontrado.', 1;

    -- RN-04
    IF @StatusVoo NOT IN (N'Programado', N'Atrasado') OR @Partida <= SYSUTCDATETIME()
        THROW 50409, N'Voo fechado para reservas.', 1;

    -- RN-06
    IF EXISTS (
        SELECT 1 FROM dbo.Reserva WITH (UPDLOCK, HOLDLOCK)
        WHERE PassageiroId = @PassageiroId AND VooId = @VooId AND Status = N'Confirmada')
        THROW 50409, N'O passageiro já tem uma reserva neste voo.', 1;

    -- RN-05
    SELECT @Ocupados = COUNT(*)
    FROM dbo.Reserva WITH (UPDLOCK, HOLDLOCK)
    WHERE VooId = @VooId AND Status = N'Confirmada';

    IF @Ocupados >= @Capacidade
        THROW 50409, N'Voo lotado.', 1;

    -- RN-07: o valor fica gravado na reserva
    INSERT INTO dbo.Reserva (PassageiroId, VooId, Valor, FormaPagamento, Status)
    VALUES (@PassageiroId, @VooId, @Preco, @FormaPagamento, N'Confirmada');

    SET @ReservaId = CAST(SCOPE_IDENTITY() AS int);

    COMMIT TRANSACTION;
END;
GO

-- -----------------------------------------------------------------------------
-- usp_FazerCheckin - RN-10, RN-11 e RN-12 (item 11 - se der tempo)
-- O código de embarque é sorteado pela API (gerador aleatório seguro) e
-- passado aqui; o índice único UX_Reserva_CodigoEmbarque garante que não se
-- repete.
-- -----------------------------------------------------------------------------
CREATE OR ALTER PROCEDURE dbo.usp_FazerCheckin
    @ReservaId       int,
    @CodigoEmbarque  nvarchar(12)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @StatusReserva nvarchar(10), @CheckinEm datetime2, @StatusVoo nvarchar(12), @Partida datetime2;

    SELECT @StatusReserva = r.Status,
           @CheckinEm = r.CheckinEm,
           @StatusVoo = v.Status,
           @Partida = v.HorarioPartida
    FROM dbo.Reserva r WITH (UPDLOCK)
    JOIN dbo.Voo v ON v.Id = r.VooId
    WHERE r.Id = @ReservaId;

    IF @StatusReserva IS NULL
        THROW 50404, N'Reserva não encontrada.', 1;

    -- RN-11
    IF @StatusReserva <> N'Confirmada' OR @StatusVoo IN (N'Cancelado', N'Concluído')
        THROW 50409, N'Check-in não permitido para esta reserva.', 1;

    IF @CheckinEm IS NOT NULL
        THROW 50409, N'O check-in desta reserva já foi feito.', 1;

    -- RN-10: abre 48 h e fecha 1 h antes da partida
    IF SYSUTCDATETIME() < DATEADD(HOUR, -48, @Partida) OR SYSUTCDATETIME() > DATEADD(HOUR, -1, @Partida)
        THROW 50409, N'O check-in abre 48 horas e fecha 1 hora antes da partida.', 1;

    UPDATE dbo.Reserva
    SET CheckinEm = SYSUTCDATETIME(),
        CodigoEmbarque = @CodigoEmbarque
    WHERE Id = @ReservaId;

    COMMIT TRANSACTION;
END;
GO

-- -----------------------------------------------------------------------------
-- usp_ObterDashboard - RN-17 (parte obrigatória do item 15)
-- Períodos em UTC: início incluído, fim não incluído. A API calcula os
-- limites a partir das datas de Brasília. Gastos e resultado (item 19)
-- ficam para quando o cadastro de despesas existir.
-- -----------------------------------------------------------------------------
CREATE OR ALTER PROCEDURE dbo.usp_ObterDashboard
    @Inicio                     datetime2,
    @Fim                        datetime2,
    @InicioHoje                 datetime2,
    @FimHoje                    datetime2,
    @VoosDoDia                  int OUTPUT,
    @VoosAtrasadosOuCancelados  int OUTPUT,
    @PassageirosCadastrados     int OUTPUT,
    @Vendas                     int OUTPUT,
    @Receitas                   decimal(14,2) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT @VoosDoDia = COUNT(*)
    FROM dbo.Voo
    WHERE HorarioPartida >= @InicioHoje AND HorarioPartida < @FimHoje;

    SELECT @VoosAtrasadosOuCancelados = COUNT(*)
    FROM dbo.Voo
    WHERE HorarioPartida >= @Inicio AND HorarioPartida < @Fim
      AND Status IN (N'Atrasado', N'Cancelado');

    SELECT @PassageirosCadastrados = COUNT(*)
    FROM dbo.Passageiro p
    JOIN dbo.Usuario u ON u.Id = p.UsuarioId
    WHERE p.Ativo = 1 AND u.Status = N'Ativo';

    SELECT @Vendas = COUNT(*),
           @Receitas = ISNULL(SUM(Valor), 0)
    FROM dbo.Reserva
    WHERE CriadaEm >= @Inicio AND CriadaEm < @Fim
      AND Status = N'Confirmada';
END;
GO

-- -----------------------------------------------------------------------------
-- tr_Voo_CancelarReservas - RN-09
-- Quando um voo vira Cancelado, todas as reservas Confirmada dele viram
-- Cancelada. O tr_Reserva_Auditoria registra cada uma com UsuarioId nulo
-- (a mudança veio do banco, não de uma pessoa).
-- -----------------------------------------------------------------------------
CREATE OR ALTER TRIGGER dbo.tr_Voo_CancelarReservas
ON dbo.Voo
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT UPDATE(Status)
        RETURN;

    UPDATE r
    SET r.Status = N'Cancelada',
        r.CanceladaEm = SYSUTCDATETIME()
    FROM dbo.Reserva r
    JOIN inserted i ON i.Id = r.VooId
    JOIN deleted d ON d.Id = i.Id
    WHERE i.Status = N'Cancelado'
      AND d.Status <> N'Cancelado'
      AND r.Status = N'Confirmada';
END;
GO

-- -----------------------------------------------------------------------------
-- tr_Reserva_Auditoria - auditoria das reservas (ADR-0004)
-- Grava em ReservaLog quando a reserva é criada, cancelada ou faz check-in.
-- Quem fez a mudança vem do SESSION_CONTEXT(N'UsuarioId'), gravado pela API
-- a cada conexão aberta (Data/SessionContextInterceptor.cs). Se a mudança
-- veio de outro trigger (TRIGGER_NESTLEVEL() > 1, ex: RN-09), o UsuarioId
-- fica nulo (decisão 4 do docs/07).
-- -----------------------------------------------------------------------------
CREATE OR ALTER TRIGGER dbo.tr_Reserva_Auditoria
ON dbo.Reserva
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @UsuarioId int =
        CASE WHEN TRIGGER_NESTLEVEL() > 1 THEN NULL
             ELSE TRY_CAST(SESSION_CONTEXT(N'UsuarioId') AS int) END;

    -- Criada
    INSERT INTO dbo.ReservaLog (ReservaId, Acao, StatusAnterior, StatusNovo, UsuarioId)
    SELECT i.Id, N'Criada', NULL, i.Status, @UsuarioId
    FROM inserted i
    WHERE NOT EXISTS (SELECT 1 FROM deleted);

    -- Cancelada
    INSERT INTO dbo.ReservaLog (ReservaId, Acao, StatusAnterior, StatusNovo, UsuarioId)
    SELECT i.Id, N'Cancelada', d.Status, i.Status, @UsuarioId
    FROM inserted i
    JOIN deleted d ON d.Id = i.Id
    WHERE d.Status = N'Confirmada' AND i.Status = N'Cancelada';

    -- Check-in
    INSERT INTO dbo.ReservaLog (ReservaId, Acao, StatusAnterior, StatusNovo, UsuarioId)
    SELECT i.Id, N'Checkin', d.Status, i.Status, @UsuarioId
    FROM inserted i
    JOIN deleted d ON d.Id = i.Id
    WHERE d.CheckinEm IS NULL AND i.CheckinEm IS NOT NULL;
END;
GO
