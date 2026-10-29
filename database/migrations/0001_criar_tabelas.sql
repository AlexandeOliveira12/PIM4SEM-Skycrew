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
