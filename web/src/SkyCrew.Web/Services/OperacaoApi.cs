using System.Net.Http.Json;
using SkyCrew.Web.Models;

namespace SkyCrew.Web.Services;

// Clientes HTTP de voos e reservas (docs/api-contract.md).

public sealed record FiltroVoos(string? Origem, string? Destino, DateOnly? Data, string? Status);

public sealed class VoosApi(HttpClient http)
{
    public async Task<Paginado<VooResumoDto>> ListarAsync(FiltroVoos filtro, int pagina, int tamanho = 20)
    {
        var url = $"api/v1/voos?pagina={pagina}&tamanho={tamanho}"
            + PassageirosApi.Parametro("origem", filtro.Origem)
            + PassageirosApi.Parametro("destino", filtro.Destino)
            + PassageirosApi.Parametro("data", filtro.Data?.ToString("yyyy-MM-dd"))
            + PassageirosApi.Parametro("status", filtro.Status);
        return await (await http.GetAsync(url)).LerAsync<Paginado<VooResumoDto>>();
    }

    public async Task<VooDetalheDto> ObterAsync(int id)
        => await (await http.GetAsync($"api/v1/voos/{id}")).LerAsync<VooDetalheDto>();

    public async Task<VooDetalheDto> CriarAsync(VooFormulario f)
        => await (await http.PostAsJsonAsync("api/v1/voos", Corpo(f))).LerAsync<VooDetalheDto>();

    public async Task<VooDetalheDto> AlterarAsync(int id, VooFormulario f)
        => await (await http.PutAsJsonAsync($"api/v1/voos/{id}", Corpo(f))).LerAsync<VooDetalheDto>();

    /// <summary>RN-01 decide as mudanças permitidas; Cancelado cancela as reservas (RN-09).</summary>
    public async Task<VooDetalheDto> AlterarStatusAsync(int id, string status)
        => await (await http.PatchAsJsonAsync($"api/v1/voos/{id}/status", new { status })).LerAsync<VooDetalheDto>();

    private static object Corpo(VooFormulario f) => new
    {
        numero = f.Numero.Trim().ToUpperInvariant(),
        rotaId = f.RotaId,
        aeronaveId = f.AeronaveId,
        partida = Formatos.ParaUtc(f.Partida!.Value),
        chegada = Formatos.ParaUtc(f.Chegada!.Value)
    };
}

public sealed class ReservasApi(HttpClient http)
{
    public async Task<Paginado<ReservaDto>> ListarAsync(int? vooId, int? passageiroId, string? status, int pagina, int tamanho = 20)
    {
        var url = $"api/v1/reservas?pagina={pagina}&tamanho={tamanho}"
            + PassageirosApi.Parametro("vooId", vooId?.ToString())
            + PassageirosApi.Parametro("passageiroId", passageiroId?.ToString())
            + PassageirosApi.Parametro("status", status);
        return await (await http.GetAsync(url)).LerAsync<Paginado<ReservaDto>>();
    }

    /// <summary>O atendente reserva para o passageiro escolhido (passageiroId no corpo).</summary>
    public async Task<ReservaDto> CriarAsync(ReservaFormulario f)
        => await (await http.PostAsJsonAsync("api/v1/reservas", new
        {
            vooId = f.VooId, passageiroId = f.PassageiroId, formaPagamento = f.FormaPagamento
        })).LerAsync<ReservaDto>();

    /// <summary>RN-08: depois da partida ninguém cancela (409).</summary>
    public async Task<ReservaDto> CancelarAsync(int id)
        => await (await http.PostAsync($"api/v1/reservas/{id}/cancelar", content: null)).LerAsync<ReservaDto>();
}
