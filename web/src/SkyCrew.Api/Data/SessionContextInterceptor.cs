using System.Data;
using System.Data.Common;
using Microsoft.EntityFrameworkCore.Diagnostics;
using SkyCrew.Api.Comum;

namespace SkyCrew.Api.Data;

/// <summary>
/// Grava o Id do usuário logado no SESSION_CONTEXT do SQL Server toda vez que
/// uma conexão é aberta. O trigger tr_Reserva_Auditoria lê esse valor para
/// saber quem mudou a reserva (ADR-0004, docs/07 decisão 4).
///
/// Por que no evento de conexão aberta: o EF Core abre e fecha a conexão a
/// cada operação, e o SQL Server limpa o SESSION_CONTEXT quando a conexão
/// volta para o pool. Gravar antes do SaveChanges poderia cair em outra conexão.
/// </summary>
public sealed class SessionContextInterceptor(IHttpContextAccessor acessoHttp) : DbConnectionInterceptor
{
    private const string Comando = "EXEC sys.sp_set_session_context @key = N'UsuarioId', @value = @UsuarioId;";

    public override void ConnectionOpened(DbConnection conexao, ConnectionEndEventData dados)
    {
        using var comando = MontarComando(conexao);
        comando?.ExecuteNonQuery();
    }

    public override async Task ConnectionOpenedAsync(DbConnection conexao, ConnectionEndEventData dados, CancellationToken ct = default)
    {
        await using var comando = MontarComando(conexao);
        if (comando is not null)
            await comando.ExecuteNonQueryAsync(ct);
    }

    private DbCommand? MontarComando(DbConnection conexao)
    {
        var usuario = acessoHttp.HttpContext?.User;
        if (usuario?.Identity?.IsAuthenticated != true)
            return null;
        if (!int.TryParse(usuario.FindFirst(UsuarioLogado.ClaimId)?.Value, out var usuarioId))
            return null;

        var comando = conexao.CreateCommand();
        comando.CommandText = Comando;
        var parametro = comando.CreateParameter();
        parametro.ParameterName = "@UsuarioId";
        parametro.DbType = DbType.Int32;
        parametro.Value = usuarioId;
        comando.Parameters.Add(parametro);
        return comando;
    }
}
