using System.Security.Claims;

namespace SkyCrew.Api.Comum;

/// <summary>Lê o usuário do token (claims "sub" e "perfil", ADR-0003).</summary>
public static class UsuarioLogado
{
    public const string ClaimId = "sub";
    public const string ClaimPerfil = "perfil";

    public static int Id(this ClaimsPrincipal usuario)
        => int.TryParse(usuario.FindFirstValue(ClaimId), out var id)
            ? id
            : throw ErroApi.NaoAutorizado("Faça login para continuar.");

    public static string Perfil(this ClaimsPrincipal usuario)
        => usuario.FindFirstValue(ClaimPerfil) ?? throw ErroApi.NaoAutorizado("Faça login para continuar.");

    /// <summary>Exige um dos perfis (RN-16). Sem login = 401; outro perfil = 403.</summary>
    public static TBuilder Perfis<TBuilder>(this TBuilder rota, params string[] perfis) where TBuilder : IEndpointConventionBuilder
        => rota.RequireAuthorization(politica => politica.RequireRole(perfis));
}
