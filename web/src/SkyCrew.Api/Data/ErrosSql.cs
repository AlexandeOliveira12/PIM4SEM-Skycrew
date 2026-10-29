using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SkyCrew.Api.Comum;

namespace SkyCrew.Api.Data;

/// <summary>
/// Traduz erros do SQL Server em ErroApi, sem expor o texto do banco.
///   - THROW 50400 / 50404 / 50409 das procedures: o número menos 50000 é o
///     código HTTP, e a mensagem (escrita para o usuário) é repassada.
///   - 2601 / 2627 (valor repetido em índice único): 409 com a mensagem dada.
/// Qualquer outro erro continua como está e vira 500 genérico.
/// </summary>
public static class ErrosSql
{
    public static async Task<T> Executar<T>(Func<Task<T>> acao, string? mensagemRepetido = null)
    {
        try
        {
            return await acao();
        }
        catch (Exception ex) when (Traduzir(ex, mensagemRepetido) is { } erro)
        {
            throw erro;
        }
    }

    public static async Task Executar(Func<Task> acao, string? mensagemRepetido = null)
        => await Executar(async () => { await acao(); return true; }, mensagemRepetido);

    internal static ErroApi? Traduzir(Exception ex, string? mensagemRepetido)
    {
        var sql = ex as SqlException ?? (ex as DbUpdateException)?.InnerException as SqlException;
        if (sql is null) return null;

        if (sql.Number is 50400 or 50404 or 50409)
            return new ErroApi(sql.Number - 50000, sql.Message);

        if (sql.Number is 2601 or 2627 && mensagemRepetido is not null)
            return ErroApi.Conflito(mensagemRepetido);

        return null;
    }
}
