using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SkyCrew.Api.Data;

namespace SkyCrew.Api.Repositories;

public sealed record DadosDashboard(int VoosDoDia, int VoosAtrasadosOuCancelados, int PassageirosCadastrados, int Vendas, decimal Receitas);

public interface IDashboardRepository
{
    /// <summary>usp_ObterDashboard (RN-17). Períodos em UTC, início incluído e fim não.</summary>
    Task<DadosDashboard> ObterAsync(DateTime inicio, DateTime fim, DateTime inicioHoje, DateTime fimHoje);
}

public sealed class DashboardRepository(AppDbContext db) : IDashboardRepository
{
    public async Task<DadosDashboard> ObterAsync(DateTime inicio, DateTime fim, DateTime inicioHoje, DateTime fimHoje)
    {
        var voosDoDia = Saida("@VoosDoDia", SqlDbType.Int);
        var atrasados = Saida("@VoosAtrasadosOuCancelados", SqlDbType.Int);
        var passageiros = Saida("@PassageirosCadastrados", SqlDbType.Int);
        var vendas = Saida("@Vendas", SqlDbType.Int);
        var receitas = new SqlParameter("@Receitas", SqlDbType.Decimal) { Precision = 14, Scale = 2, Direction = ParameterDirection.Output };

        await db.Database.ExecuteSqlRawAsync(
            "EXEC dbo.usp_ObterDashboard @Inicio, @Fim, @InicioHoje, @FimHoje, @VoosDoDia OUTPUT, @VoosAtrasadosOuCancelados OUTPUT, @PassageirosCadastrados OUTPUT, @Vendas OUTPUT, @Receitas OUTPUT",
            VooRepository.Data("@Inicio", inicio),
            VooRepository.Data("@Fim", fim),
            VooRepository.Data("@InicioHoje", inicioHoje),
            VooRepository.Data("@FimHoje", fimHoje),
            voosDoDia, atrasados, passageiros, vendas, receitas);

        return new DadosDashboard((int)voosDoDia.Value, (int)atrasados.Value, (int)passageiros.Value,
            (int)vendas.Value, (decimal)receitas.Value);
    }

    private static SqlParameter Saida(string nome, SqlDbType tipo) => new(nome, tipo) { Direction = ParameterDirection.Output };
}
