using SkyCrew.Api.Comum;
using SkyCrew.Api.Contratos;
using SkyCrew.Api.Repositories;

namespace SkyCrew.Api.Services;

/// <summary>
/// Reservas (itens 9 e 10). Criar fica na usp_CriarReserva (RN-04 a RN-07,
/// com trava de lotação); cancelar segue a RN-08, que está na entidade
/// <see cref="Entities.Reserva"/> (método Cancelar).
/// </summary>
/// <remarks>
/// Passageiro só enxerga as próprias reservas. Reserva de outra pessoa
/// responde 404 (e não 403), para não revelar que ela existe (contrato, rotas "/minhas").
/// </remarks>
public sealed class ReservaService(IReservaRepository reservas, IPassageiroRepository passageiros, TimeProvider relogio)
{
    /// <summary>GET /reservas/minhas (app).</summary>
    public async Task<Paginado<ReservaDto>> ListarMinhasAsync(int usuarioId, string? status, Paginacao paginacao)
    {
        var passageiroId = await PassageiroIdDoUsuario(usuarioId);
        return await ListarAsync(new FiltroReservas(VooId: null, PassageiroId: passageiroId, Status: status), paginacao);
    }

    /// <summary>GET /reservas (Web, funcionários).</summary>
    public Task<Paginado<ReservaDto>> ListarAsync(FiltroReservas filtro, Paginacao paginacao)
    {
        if (!string.IsNullOrWhiteSpace(filtro.Status) && !StatusReserva.Todos.Contains(filtro.Status))
            throw ErroApi.Invalido("Status da reserva inválido.");

        return reservas.ListarAsync(filtro, paginacao);
    }

    public async Task<ReservaDto> ObterAsync(int id, int usuarioId, string perfil)
    {
        var reserva = await reservas.ObterDtoAsync(id) ?? throw NaoEncontrada();
        await ConferirDonoAsync(reserva.PassageiroId, usuarioId, perfil);
        return reserva;
    }

    /// <summary>
    /// POST /reservas. O passageiro reserva para si mesmo (o passageiroId
    /// enviado é ignorado); o atendente informa para quem é a reserva.
    /// </summary>
    public async Task<ReservaDto> CriarAsync(ReservaRequest dados, int usuarioId, string perfil)
    {
        var passageiroId = perfil == Perfis.Passageiro
            ? await PassageiroIdDoUsuario(usuarioId)
            : dados.PassageiroId ?? throw ErroApi.Invalido("Informe o passageiro.");

        // "!" seguro: [Required] em VooId e FormaPagamento, conferido pelo FiltroValidacao.
        var id = await reservas.CriarAsync(passageiroId, dados.VooId!.Value, dados.FormaPagamento!);
        return await reservas.ObterDtoAsync(id) ?? throw NaoEncontrada();
    }

    /// <summary>POST /reservas/{id}/cancelar (RN-08).</summary>
    public async Task<ReservaDto> CancelarAsync(int id, int usuarioId, string perfil)
    {
        var reserva = await reservas.ObterParaCancelarAsync(id) ?? throw NaoEncontrada();
        await ConferirDonoAsync(reserva.PassageiroId, usuarioId, perfil);

        // A entidade aplica a RN-08. Se recusar, devolve o motivo e nada muda (409).
        if (reserva.Cancelar(perfil, relogio.GetUtcNow().UtcDateTime) is { } motivo)
            throw ErroApi.Conflito(motivo);

        await reservas.SalvarAsync();   // o trigger tr_Reserva_Auditoria grava quem cancelou
        return await reservas.ObterDtoAsync(id) ?? throw NaoEncontrada();
    }

    /// <summary>Passageiro mexendo em reserva de outro: responde como se ela não existisse.</summary>
    private async Task ConferirDonoAsync(int passageiroIdDaReserva, int usuarioId, string perfil)
    {
        if (perfil == Perfis.Passageiro && passageiroIdDaReserva != await PassageiroIdDoUsuario(usuarioId))
            throw NaoEncontrada();
    }

    private async Task<int> PassageiroIdDoUsuario(int usuarioId)
        => await passageiros.ObterIdPorUsuarioAsync(usuarioId) ?? throw ErroApi.NaoEncontrado("Passageiro não encontrado.");

    private static ErroApi NaoEncontrada() => ErroApi.NaoEncontrado("Reserva não encontrada.");
}
