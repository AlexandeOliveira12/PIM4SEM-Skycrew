using System.Security.Claims;
using SkyCrew.Api.Comum;
using SkyCrew.Api.Contratos;
using SkyCrew.Api.Services;
using static SkyCrew.Api.Comum.Perfis;

namespace SkyCrew.Api.Endpoints;

/// <summary>Voos, reservas e dashboard (docs/api-contract.md).</summary>
public static class OperacaoEndpoints
{
    public static void MapOperacaoEndpoints(this RouteGroupBuilder api)
    {
        MapVoos(api.MapGroup("/voos").WithTags("Voos"));
        MapReservas(api.MapGroup("/reservas").WithTags("Reservas"));

        api.MapGet("/dashboard", async (DateOnly? inicio, DateOnly? fim, DashboardService s, ClaimsPrincipal usuario)
                => Results.Ok(await s.ObterAsync(inicio, fim, usuario.Perfil())))
            .Perfis(Operacoes, Financeiro, Diretoria, Administrador)
            .WithTags("Dashboard");
    }

    private static void MapVoos(RouteGroupBuilder g)
    {
        g.MapGet("/", async (string? origem, string? destino, DateOnly? data, string? status, int? pagina, int? tamanho, VooService s)
            => Results.Ok(await s.ListarAsync(new FiltroVoos(origem, destino, data, status), Paginacao.De(pagina, tamanho))));

        g.MapGet("/{id:int}", async (int id, VooService s) => Results.Ok(await s.ObterAsync(id)));

        g.MapGet("/{id:int}/status", async (int id, VooService s) => Results.Ok(await s.ObterStatusAsync(id)));

        g.MapPost("/", async (VooRequest dados, VooService s) =>
        {
            var criado = await s.CriarAsync(dados);
            return Results.Created($"/api/v1/voos/{criado.Id}", criado);
        }).Validar<VooRequest>().Perfis(Operacoes, Administrador);

        g.MapPut("/{id:int}", async (int id, VooRequest dados, VooService s) => Results.Ok(await s.AlterarAsync(id, dados)))
            .Validar<VooRequest>().Perfis(Operacoes, Administrador);

        g.MapPatch("/{id:int}/status", async (int id, StatusVooRequest dados, VooService s)
                => Results.Ok(await s.AtualizarStatusAsync(id, dados.Status!)))
            .Validar<StatusVooRequest>().Perfis(Operacoes, Administrador);

        // Se der tempo (item 18): /voos/{id}/tripulacao.
    }

    private static void MapReservas(RouteGroupBuilder g)
    {
        g.MapGet("/minhas", async (string? status, int? pagina, int? tamanho, ReservaService s, ClaimsPrincipal usuario)
                => Results.Ok(await s.ListarMinhasAsync(usuario.Id(), status, Paginacao.De(pagina, tamanho))))
            .Perfis(Passageiro);

        g.MapGet("/", async (int? vooId, int? passageiroId, string? status, int? pagina, int? tamanho, ReservaService s)
                => Results.Ok(await s.ListarAsync(new FiltroReservas(vooId, passageiroId, status), Paginacao.De(pagina, tamanho))))
            .Perfis(Atendente, Operacoes, Administrativo, Financeiro, Diretoria, Administrador);

        g.MapGet("/{id:int}", async (int id, ReservaService s, ClaimsPrincipal usuario)
                => Results.Ok(await s.ObterAsync(id, usuario.Id(), usuario.Perfil())))
            .Perfis(Passageiro, Atendente, Operacoes, Administrativo, Financeiro, Diretoria, Administrador);

        g.MapPost("/", async (ReservaRequest dados, ReservaService s, ClaimsPrincipal usuario) =>
        {
            var criada = await s.CriarAsync(dados, usuario.Id(), usuario.Perfil());
            return Results.Created($"/api/v1/reservas/{criada.Id}", criada);
        }).Validar<ReservaRequest>().Perfis(Passageiro, Atendente, Administrador);

        g.MapPost("/{id:int}/cancelar", async (int id, ReservaService s, ClaimsPrincipal usuario)
                => Results.Ok(await s.CancelarAsync(id, usuario.Id(), usuario.Perfil())))
            .Perfis(Passageiro, Atendente, Administrador);

        // Se der tempo (item 11): POST /{id}/checkin e GET /{id}/cartao-embarque
        // (a procedure usp_FazerCheckin já existe no banco).
    }
}
