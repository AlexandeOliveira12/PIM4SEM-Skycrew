using SkyCrew.Api.Comum;
using SkyCrew.Api.Contratos;
using SkyCrew.Api.Repositories;

namespace SkyCrew.Api.Services;

/// <summary>
/// Dashboard (item 15, RN-17). Datas em dias de Brasília; padrão: mês atual.
/// Operações recebe só a parte de operação e Financeiro só a financeira (RN-16).
/// Gastos e resultado ficam null até o item 19 (despesas) ser feito.
/// </summary>
public sealed class DashboardService(IDashboardRepository dashboard, TimeProvider relogio)
{
    public async Task<DashboardDto> ObterAsync(DateOnly? inicio, DateOnly? fim, string perfil)
    {
        var hoje = HorarioBrasilia.Hoje(relogio.GetUtcNow());
        var primeiroDia = inicio ?? new DateOnly(hoje.Year, hoje.Month, 1);
        var ultimoDia = fim ?? primeiroDia.AddMonths(1).AddDays(-1);

        if (ultimoDia < primeiroDia)
            throw ErroApi.Invalido("A data final precisa ser igual ou depois da data inicial.");
        if (ultimoDia.DayNumber - primeiroDia.DayNumber > 366)
            throw ErroApi.Invalido("O período pode ter no máximo 1 ano.");

        var dados = await dashboard.ObterAsync(
            HorarioBrasilia.InicioDoDiaUtc(primeiroDia),
            HorarioBrasilia.InicioDoDiaUtc(ultimoDia.AddDays(1)),
            HorarioBrasilia.InicioDoDiaUtc(hoje),
            HorarioBrasilia.InicioDoDiaUtc(hoje.AddDays(1)));

        var operacao = perfil == Perfis.Financeiro
            ? null
            : new OperacaoDto(dados.VoosDoDia, null, dados.VoosAtrasadosOuCancelados, dados.PassageirosCadastrados);

        var financeiro = perfil == Perfis.Operacoes
            ? null
            : new FinanceiroDto(dados.Vendas, dados.Receitas, null, null);

        return new DashboardDto(operacao, financeiro);
    }
}
