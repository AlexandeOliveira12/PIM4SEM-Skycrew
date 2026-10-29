-- =============================================================================
-- SkyCrew - 0003: login que a API usa para falar com o banco (SEG-30)
--
-- A API nunca usa o "sa". Este login só lê, grava e executa as procedures.
-- DELETE é negado: no SkyCrew nada é excluído (docs/api-contract.md).
--
-- A senha NÃO fica neste arquivo. Ela vem de uma variável do sqlcmd, que o
-- DevOps preenche a partir do .env (ex: SKYCREW_DB_APP_SENHA):
--   sqlcmd -S localhost -U sa -i 0003_usuario_aplicacao.sql -v SenhaApp="<senha do .env>"
-- =============================================================================

USE SkyCrew;
GO

IF SUSER_ID(N'skycrew_app') IS NULL
    CREATE LOGIN skycrew_app WITH PASSWORD = N'$(SenhaApp)', CHECK_POLICY = ON, DEFAULT_DATABASE = SkyCrew;
GO

IF DATABASE_PRINCIPAL_ID(N'skycrew_app') IS NULL
    CREATE USER skycrew_app FOR LOGIN skycrew_app;
GO

ALTER ROLE db_datareader ADD MEMBER skycrew_app;
ALTER ROLE db_datawriter ADD MEMBER skycrew_app;
GRANT EXECUTE ON SCHEMA::dbo TO skycrew_app;
DENY DELETE ON SCHEMA::dbo TO skycrew_app;
GO
