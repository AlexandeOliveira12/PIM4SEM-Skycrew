using System.Security.Claims;
using SkyCrew.Api.Comum;
using SkyCrew.Api.Contratos;
using SkyCrew.Api.Services;
using static SkyCrew.Api.Comum.Perfis;

namespace SkyCrew.Api.Endpoints;

/// <summary>
/// Aeronaves, rotas, destinos, passageiros, funcionários e usuários.
/// Quem pode cada rota: coluna "Quem" do docs/api-contract.md (RN-16).
/// Listas mostram só os ativos, a não ser com ?ativo=false.
/// </summary>
public static class CadastrosEndpoints
{
    public static void MapCadastrosEndpoints(this RouteGroupBuilder api)
    {
        MapAeronaves(api.MapGroup("/aeronaves").WithTags("Aeronaves"));
        MapRotas(api.MapGroup("/rotas").WithTags("Rotas"));
        MapDestinos(api.MapGroup("/destinos").WithTags("Destinos"));
        MapPassageiros(api.MapGroup("/passageiros").WithTags("Passageiros"));
        MapFuncionarios(api.MapGroup("/funcionarios").WithTags("Funcionários"));

        api.MapPatch("/usuarios/{id:int}/status", async (int id, StatusContaRequest dados, UsuarioService servico, ClaimsPrincipal usuario) =>
        {
            await servico.AlterarStatusAsync(id, dados.Status!, usuario.Id());
            return Results.NoContent();
        }).Validar<StatusContaRequest>().Perfis(Administrador).WithTags("Usuários");
    }

    private static void MapAeronaves(RouteGroupBuilder g)
    {
        g.MapGet("/", async (bool? ativo, AeronaveService s) => Results.Ok(await s.ListarAsync(ativo ?? true)))
            .Perfis(Atendente, Operacoes, Administrativo, Diretoria, Administrador);

        g.MapGet("/{id:int}", async (int id, AeronaveService s) => Results.Ok(await s.ObterAsync(id)))
            .Perfis(Atendente, Operacoes, Administrativo, Diretoria, Administrador);

        g.MapPost("/", async (AeronaveRequest dados, AeronaveService s) =>
        {
            var criada = await s.CriarAsync(dados);
            return Results.Created($"/api/v1/aeronaves/{criada.Id}", criada);
        }).Validar<AeronaveRequest>().Perfis(Operacoes, Administrador);

        g.MapPut("/{id:int}", async (int id, AeronaveRequest dados, AeronaveService s) => Results.Ok(await s.AlterarAsync(id, dados)))
            .Validar<AeronaveRequest>().Perfis(Operacoes, Administrador);

        g.MapPatch("/{id:int}/ativo", async (int id, AtivoRequest dados, AeronaveService s) =>
        {
            await s.AlterarAtivoAsync(id, dados.Ativo!.Value);
            return Results.NoContent();
        }).Validar<AtivoRequest>().Perfis(Operacoes, Administrador);
    }

    private static void MapRotas(RouteGroupBuilder g)
    {
        // "Todos" = qualquer usuário logado (a política padrão já exige login)
        g.MapGet("/", async (bool? ativo, RotaService s) => Results.Ok(await s.ListarAsync(ativo ?? true)));

        g.MapGet("/{id:int}", async (int id, RotaService s) => Results.Ok(await s.ObterAsync(id)));

        g.MapPost("/", async (RotaRequest dados, RotaService s) =>
        {
            var criada = await s.CriarAsync(dados);
            return Results.Created($"/api/v1/rotas/{criada.Id}", criada);
        }).Validar<RotaRequest>().Perfis(Operacoes, Administrador);

        g.MapPut("/{id:int}", async (int id, RotaRequest dados, RotaService s) => Results.Ok(await s.AlterarAsync(id, dados)))
            .Validar<RotaRequest>().Perfis(Operacoes, Administrador);

        g.MapPatch("/{id:int}/ativo", async (int id, AtivoRequest dados, RotaService s) =>
        {
            await s.AlterarAtivoAsync(id, dados.Ativo!.Value);
            return Results.NoContent();
        }).Validar<AtivoRequest>().Perfis(Operacoes, Administrador);
    }

    private static void MapDestinos(RouteGroupBuilder g)
    {
        g.MapGet("/", async (bool? ativo, DestinoService s) => Results.Ok(await s.ListarAsync(ativo ?? true)));
        g.MapGet("/{id:int}", async (int id, DestinoService s) => Results.Ok(await s.ObterAsync(id)));
        // Se der tempo (item 17): POST, PUT e PATCH .../ativo.
    }

    private static void MapPassageiros(RouteGroupBuilder g)
    {
        g.MapGet("/me", async (PassageiroService s, ClaimsPrincipal usuario) => Results.Ok(await s.ObterMeuAsync(usuario.Id())))
            .Perfis(Passageiro);

        g.MapPut("/me", async (MeuCadastroRequest dados, PassageiroService s, ClaimsPrincipal usuario)
                => Results.Ok(await s.AlterarMeuAsync(usuario.Id(), dados)))
            .Validar<MeuCadastroRequest>().Perfis(Passageiro);

        g.MapGet("/", async (string? cpf, string? nome, bool? ativo, PassageiroService s)
                => Results.Ok(await s.ListarAsync(cpf, nome, ativo ?? true)))
            .Perfis(Atendente, Administrativo, Administrador);

        g.MapGet("/{id:int}", async (int id, PassageiroService s) => Results.Ok(await s.ObterAsync(id)))
            .Perfis(Atendente, Administrativo, Administrador);

        // Se der tempo (item 13): POST, PUT /{id} e PATCH /{id}/ativo.
    }

    private static void MapFuncionarios(RouteGroupBuilder g)
    {
        g.MapGet("/", async (string? cargo, bool? ativo, FuncionarioService s) => Results.Ok(await s.ListarAsync(cargo, ativo ?? true)))
            .Perfis(Administrativo, Diretoria, Administrador);

        g.MapGet("/{id:int}", async (int id, FuncionarioService s) => Results.Ok(await s.ObterAsync(id)))
            .Perfis(Administrativo, Diretoria, Administrador);

        g.MapPost("/", async (FuncionarioRequest dados, FuncionarioService s, ClaimsPrincipal usuario) =>
        {
            var criado = await s.CriarAsync(dados, usuario.Perfil());
            return Results.Created($"/api/v1/funcionarios/{criado.Id}", criado);
        }).Validar<FuncionarioRequest>().Perfis(Administrativo, Administrador);

        g.MapPut("/{id:int}", async (int id, FuncionarioAlterarRequest dados, FuncionarioService s, ClaimsPrincipal usuario)
                => Results.Ok(await s.AlterarAsync(id, dados, usuario.Perfil(), usuario.Id())))
            .Validar<FuncionarioAlterarRequest>().Perfis(Administrativo, Administrador);

        g.MapPatch("/{id:int}/ativo", async (int id, AtivoRequest dados, FuncionarioService s, ClaimsPrincipal usuario) =>
        {
            await s.AlterarAtivoAsync(id, dados.Ativo!.Value, usuario.Perfil(), usuario.Id());
            return Results.NoContent();
        }).Validar<AtivoRequest>().Perfis(Administrativo, Administrador);
    }
}
