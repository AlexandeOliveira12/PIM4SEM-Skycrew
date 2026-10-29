using SkyCrew.Api.Comum;
using SkyCrew.Api.Contratos;
using SkyCrew.Api.Repositories;

namespace SkyCrew.Api.Services;

/// <summary>
/// Voos. As regras RN-01 a RN-03 e RN-09 ficam no banco (procedures e
/// trigger, ADR-0004); aqui só o formato e as respostas. Erro das procedures
/// (ex: aeronave ocupada no horário) chega como ErroApi pelo ErrosSql.
/// </summary>
public sealed class VooService(IVooRepository voos)
{
    public Task<Paginado<VooResumoDto>> ListarAsync(FiltroVoos filtro, Paginacao paginacao)
    {
        if (!string.IsNullOrWhiteSpace(filtro.Status) && !StatusVoo.Todos.Contains(filtro.Status))
            throw ErroApi.Invalido("Status do voo inválido.");
        return voos.ListarAsync(filtro, paginacao);
    }

    public async Task<VooDetalheDto> ObterAsync(int id)
        => await voos.ObterDetalheAsync(id) ?? throw ErroApi.NaoEncontrado("Voo não encontrado.");

    /// <summary>GET /voos/{id}/status: a resposta curta que o app consulta ao puxar a tela para baixo (item 22).</summary>
    public async Task<VooStatusDto> ObterStatusAsync(int id)
    {
        var voo = await ObterAsync(id);
        return new VooStatusDto(voo.Status, voo.Partida, voo.Chegada);
    }

    public async Task<VooDetalheDto> CriarAsync(VooRequest dados)
    {
        // ParaDados (Contratos/Mapeadores.cs) limpa o número e tira os anuláveis.
        var id = await voos.CadastrarAsync(dados.ParaDados());
        return await ObterAsync(id);
    }

    public async Task<VooDetalheDto> AlterarAsync(int id, VooRequest dados)
    {
        await voos.AlterarAsync(id, dados.ParaDados());
        return await ObterAsync(id);
    }

    public async Task<VooDetalheDto> AtualizarStatusAsync(int id, string status)
    {
        await voos.AtualizarStatusAsync(id, status);
        return await ObterAsync(id);
    }
}
