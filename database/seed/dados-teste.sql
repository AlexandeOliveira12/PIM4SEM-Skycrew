-- DADOS FICTÍCIOS: nenhum dado pertence a pessoa ou empresa real
-- =============================================================================
-- SkyCrew - carga de dados de teste (só para desenvolvimento e testes)
--
-- Regras (CLAUDE.md, "Dados fictícios", e docs/10-seguranca.md, seção 1):
--   nomes com "Teste", e-mails só em .example, CPFs de teste em sequência
--   (00000000001, 00000000002...), prefixos PR-SK + números, voos SKY-NNNN,
--   valores fictícios.
--
-- Senha de todas as contas: a senha fictícia de teste do docs/10-seguranca.md.
-- Cada conta tem um hash diferente (salt aleatório), gerado uma vez com o
-- PasswordHasher do ASP.NET Core, 210.000 repetições (ADR-0002).
--
-- Os horários dos voos são relativos ao momento em que o script roda, para
-- os testes de reserva, cancelamento (RN-08) e lotação (RN-05) sempre terem
-- voos no futuro. Rodar só uma vez, num banco vazio, depois do 0001 e 0002.
-- =============================================================================

USE SkyCrew;
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

IF EXISTS (SELECT 1 FROM dbo.Usuario)
BEGIN
    PRINT N'O banco já tem dados. Carga de teste não executada.';
    RETURN;
END;

BEGIN TRANSACTION;

-- -----------------------------------------------------------------------------
-- Usuários (1 a 6 = funcionários, 7 a 10 = passageiros)
-- -----------------------------------------------------------------------------
SET IDENTITY_INSERT dbo.Usuario ON;
INSERT INTO dbo.Usuario (Id, Email, SenhaHash, Perfil, Status) VALUES
 (1, N'admin.teste@skycrew.example',          N'AQAAAAIAAzRQAAAAEEzOk4+nasrjeGD+QPkO5glJSHRv5A2/2Co63mXsqThD+bCOED7W4Jv/NWveZednpQ==', N'Administrador',  N'Ativo'),
 (2, N'atendente.teste@skycrew.example',      N'AQAAAAIAAzRQAAAAEGME8/CcaICGVh00C0AXslWrgaNqb+uPFSUSIT7cdC0I/oOCHf1FPNdj7FqXT66eDA==', N'Atendente',      N'Ativo'),
 (3, N'operacoes.teste@skycrew.example',      N'AQAAAAIAAzRQAAAAEAclUBQPXi4NSlwtu1ngwynq9KmJK12ajOgjy7cuOWSUnMivmI/j4YH/PaSpEMur+g==', N'Operações',      N'Ativo'),
 (4, N'administrativo.teste@skycrew.example', N'AQAAAAIAAzRQAAAAEOSOu5gWrw8oq/cqPH+su/HDnP6H9YvyxJJV9m/3aFUrRNPrhBe8QwZ4gFvV9fTRtQ==', N'Administrativo', N'Ativo'),
 (5, N'financeiro.teste@skycrew.example',     N'AQAAAAIAAzRQAAAAEOqhfV3MQi6boLu+HF/q+i/nZUxH5KLQjLy0Wgvu98BOMsgglA6IoeNdqldcD/4PMg==', N'Financeiro',     N'Ativo'),
 (6, N'diretoria.teste@skycrew.example',      N'AQAAAAIAAzRQAAAAEJ+hgBPw7WH/o1zXtYj9Ny60FMRKv5NsmHlghL61o48JWWgLwX9TuNdspNPO/So2ww==', N'Diretoria',      N'Ativo'),
 (7, N'ana.teste@skycrew.example',            N'AQAAAAIAAzRQAAAAECQP0l4jWqlleSdTvx4UQRRmhqpCZyTp8/G7fCyNRzdA0g17r+Lt5H/KD2EMblfsMA==', N'Passageiro',     N'Ativo'),
 (8, N'passageiro.teste@skycrew.example',     N'AQAAAAIAAzRQAAAAEO4J0SXpVgt20CEyjQiROkmawAbbmtRH12s+dkteJ6d6iFG8sNTH0kIdURnTux1YSA==', N'Passageiro',     N'Ativo'),
 (9, N'pedro.teste@skycrew.example',          N'AQAAAAIAAzRQAAAAEL/P5bdyJPPZPIgXJgMDXuD9JR2vbNWNU/gAO9UBcvW765FeFrt+irHX1nlmyDcKOg==', N'Passageiro',     N'Ativo'),
 (10, N'carla.teste@skycrew.example',         N'AQAAAAIAAzRQAAAAELrP37/C24iSODSARLxXeQ659oCUfByXIUnJbXqqc3YoCNY0GSX8XwMPfJoqX9eDaA==', N'Passageiro',     N'Pendente');
SET IDENTITY_INSERT dbo.Usuario OFF;

-- Funcionários (matrículas fictícias)
SET IDENTITY_INSERT dbo.Funcionario ON;
INSERT INTO dbo.Funcionario (Id, UsuarioId, Nome, Cargo, Matricula) VALUES
 (1, 1, N'Carlos Teste Lima',     N'Analista de TI',             N'T0001'),
 (2, 2, N'Bruna Teste Rocha',     N'Atendente',                  N'T0002'),
 (3, 3, N'Diego Teste Alves',     N'Coordenador de Operações',   N'T0003'),
 (4, 4, N'Elisa Teste Prado',     N'Assistente Administrativo',  N'T0004'),
 (5, 5, N'Fabio Teste Nunes',     N'Analista Financeiro',        N'T0005'),
 (6, 6, N'Gabriela Teste Dias',   N'Diretora de Operações',      N'T0006');
SET IDENTITY_INSERT dbo.Funcionario OFF;

-- Passageiros (CPFs de teste em sequência). A Carla (usuário 10) está
-- Pendente, para testar a confirmação do cadastro (pedir o código em
-- POST /auth/codigo/reenviar e confirmar em POST /auth/cadastro/confirmar).
SET IDENTITY_INSERT dbo.Passageiro ON;
INSERT INTO dbo.Passageiro (Id, UsuarioId, Nome, NomeSocial, Cpf) VALUES
 (1, 7,  N'Ana Teste Souza',           NULL,          '00000000001'),
 (2, 8,  N'Passageiro Teste da Silva', N'Bia Teste',  '00000000002'),  -- RN-20: nome social
 (3, 9,  N'Pedro Teste Martins',       NULL,          '00000000003'),
 (4, 10, N'Carla Teste Ribeiro',       NULL,          '00000000004');
SET IDENTITY_INSERT dbo.Passageiro OFF;

-- -----------------------------------------------------------------------------
-- Aeronaves (prefixos fictícios). PR-SK03 tem só 3 lugares, para testar a
-- lotação (RN-05).
-- -----------------------------------------------------------------------------
SET IDENTITY_INSERT dbo.Aeronave ON;
INSERT INTO dbo.Aeronave (Id, Prefixo, Modelo, Capacidade) VALUES
 (1, N'PR-SK01', N'Modelo Teste 100', 150),
 (2, N'PR-SK02', N'Modelo Teste 200', 180),
 (3, N'PR-SK03', N'Modelo Teste 3',   3);
SET IDENTITY_INSERT dbo.Aeronave OFF;

-- -----------------------------------------------------------------------------
-- Destinos. TextoCultura fica nulo: pela RN-19, o texto cita fatos reais com
-- fonte e é escrito pelo Administrativo (item 17 - se der tempo).
-- -----------------------------------------------------------------------------
SET IDENTITY_INSERT dbo.Destino ON;
INSERT INTO dbo.Destino (Id, Cidade) VALUES
 (1, N'Curitiba'),
 (2, N'Rio de Janeiro'),
 (3, N'Salvador'),
 (4, N'São Paulo');
SET IDENTITY_INSERT dbo.Destino OFF;

-- Rotas (preços base fictícios)
SET IDENTITY_INSERT dbo.Rota ON;
INSERT INTO dbo.Rota (Id, CidadeOrigem, DestinoId, PrecoBase) VALUES
 (1, N'São Paulo', 1, 299.90),  -- R$ 299,90 (valor fictício)
 (2, N'São Paulo', 2, 349.90),  -- R$ 349,90 (valor fictício)
 (3, N'São Paulo', 3, 589.90),  -- R$ 589,90 (valor fictício)
 (4, N'Curitiba',  4, 299.90);  -- R$ 299,90 (valor fictício)
SET IDENTITY_INSERT dbo.Rota OFF;

-- -----------------------------------------------------------------------------
-- Voos (números fictícios), relativos à hora atual (arredondada)
-- -----------------------------------------------------------------------------
DECLARE @Agora datetime2 = DATEADD(HOUR, DATEDIFF(HOUR, '20000101', SYSUTCDATETIME()), CAST('20000101' AS datetime2));

SET IDENTITY_INSERT dbo.Voo ON;
INSERT INTO dbo.Voo (Id, Numero, RotaId, AeronaveId, HorarioPartida, HorarioChegada, Status) VALUES
 -- daqui a 3 dias: passageiro ainda pode cancelar (RN-08)
 (1, N'SKY-1001', 1, 1, DATEADD(HOUR, 72, @Agora),  DATEADD(MINUTE, 72*60 + 70, @Agora),  N'Programado'),
 -- daqui a 30 h: dentro da janela do check-in (RN-10)
 (2, N'SKY-1002', 2, 2, DATEADD(HOUR, 30, @Agora),  DATEADD(MINUTE, 30*60 + 60, @Agora),  N'Programado'),
 -- daqui a 6 h, atrasado, aeronave de 3 lugares (RN-05)
 (3, N'SKY-1003', 3, 3, DATEADD(HOUR, 6, @Agora),   DATEADD(MINUTE, 6*60 + 150, @Agora),  N'Atrasado'),
 -- ontem, concluído
 (4, N'SKY-1004', 4, 1, DATEADD(HOUR, -24, @Agora), DATEADD(MINUTE, -24*60 + 70, @Agora), N'Concluído'),
 -- daqui a 2 dias, cancelado (RN-09)
 (5, N'SKY-1005', 1, 2, DATEADD(HOUR, 48, @Agora),  DATEADD(MINUTE, 48*60 + 70, @Agora),  N'Cancelado'),
 -- daqui a 10 h: passageiro já não cancela, só o atendente (RN-08)
 (6, N'SKY-1006', 2, 1, DATEADD(HOUR, 10, @Agora),  DATEADD(MINUTE, 10*60 + 60, @Agora),  N'Programado');
SET IDENTITY_INSERT dbo.Voo OFF;

-- -----------------------------------------------------------------------------
-- Reservas (valor = preço base da rota; formas de pagamento fictícias)
-- -----------------------------------------------------------------------------
SET IDENTITY_INSERT dbo.Reserva ON;
INSERT INTO dbo.Reserva (Id, PassageiroId, VooId, Valor, FormaPagamento, Status, CriadaEm, CanceladaEm) VALUES
 (1, 1, 1, 299.90, N'Pix',               N'Confirmada', DATEADD(DAY, -2, @Agora), NULL),
 (2, 1, 6, 349.90, N'Cartão de crédito', N'Confirmada', DATEADD(DAY, -1, @Agora), NULL),
 (3, 2, 2, 349.90, N'Cartão de débito',  N'Confirmada', DATEADD(DAY, -1, @Agora), NULL),
 (4, 1, 3, 589.90, N'Pix',               N'Confirmada', DATEADD(DAY, -3, @Agora), NULL),
 (5, 2, 3, 589.90, N'Pix',               N'Confirmada', DATEADD(DAY, -3, @Agora), NULL),
 (6, 1, 4, 299.90, N'Cartão de crédito', N'Confirmada', DATEADD(DAY, -5, @Agora), NULL),
 (7, 2, 5, 299.90, N'Pix',               N'Cancelada',  DATEADD(DAY, -4, @Agora), DATEADD(DAY, -1, @Agora));
SET IDENTITY_INSERT dbo.Reserva OFF;

COMMIT TRANSACTION;

PRINT N'Carga de teste concluída (dados fictícios).';
GO
