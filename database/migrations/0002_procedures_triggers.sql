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
