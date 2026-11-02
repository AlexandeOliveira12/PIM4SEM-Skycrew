using SkyCrew.Web.Models;

namespace SkyCrew.Web.Services;

/// <summary>Cliente do GET /api/v1/dashboard (item 15). Sem datas, a API usa o mês atual.</summary>
public sealed class DashboardApi(HttpClient http)
{
    public async Task<DashboardDto> ObterAsync()
    {
        using var resposta = await http.GetAsync("api/v1/dashboard");
        return await resposta.LerAsync<DashboardDto>();
    }
}
