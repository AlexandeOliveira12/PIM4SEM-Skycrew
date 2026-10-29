using SkyCrew.Api.Comum;
using SkyCrew.Api.Contratos;
using SkyCrew.Api.Services;

namespace SkyCrew.Api.Endpoints;

/// <summary>
/// /api/v1/auth (docs/api-contract.md, "Autenticação"). Os cookies seguem o
/// ADR-0003: todos Secure, HttpOnly e SameSite=Lax. Nunca Authorization: Bearer.
/// </summary>
public static class AuthEndpoints
{
    public const string CookieMfa = "mfa_pendente";
    public const string CookieAccess = "access_token";
    public const string CookieRefresh = "refresh_token";
    private const string CaminhoAuth = "/api/v1/auth";

    public static void MapAuthEndpoints(this RouteGroupBuilder api)
    {
        var auth = api.MapGroup("/auth").WithTags("Autenticação").RequireRateLimiting(Limites.Auth);

        auth.MapPost("/login", async (LoginRequest dados, AuthService servico, HttpContext http) =>
        {
            var desafio = await servico.LoginAsync(dados.Email!, dados.Senha!);
            http.Response.Cookies.Append(CookieMfa, desafio.Valor, Opcoes(CaminhoAuth, desafio.Expira));
            return Results.Ok(new EtapaLogin("mfa"));
        }).Validar<LoginRequest>().AllowAnonymous();

        auth.MapPost("/mfa", async (MfaRequest dados, AuthService servico, HttpContext http) =>
        {
            var login = await servico.ConfirmarMfaAsync(http.Request.Cookies[CookieMfa], dados.Codigo!);
            Apagar(http, CookieMfa, CaminhoAuth);
            GravarSessao(http, login.Sessao);
            return Results.Ok(login.Usuario);
        }).Validar<MfaRequest>().AllowAnonymous();

        auth.MapPost("/codigo/reenviar", async (ReenviarCodigoRequest? dados, AuthService servico, HttpContext http) =>
        {
            var desafio = await servico.ReenviarCodigoAsync(http.Request.Cookies[CookieMfa], dados?.Email);
            if (desafio is not null)
                http.Response.Cookies.Append(CookieMfa, desafio.Valor, Opcoes(CaminhoAuth, desafio.Expira));
            return Results.NoContent();
        }).AllowAnonymous();

        auth.MapPost("/refresh", async (AuthService servico, HttpContext http) =>
        {
            try
            {
                var sessao = await servico.RenovarAsync(http.Request.Cookies[CookieRefresh]);
                GravarSessao(http, sessao);
                return Results.NoContent();
            }
            catch (ErroApi)
            {
                ApagarSessao(http);
                throw;
            }
        }).AllowAnonymous();

        // Funciona mesmo com o access_token vencido: basta o refresh_token.
        auth.MapPost("/logout", async (AuthService servico, HttpContext http) =>
        {
            await servico.SairAsync(http.Request.Cookies[CookieRefresh]);
            ApagarSessao(http);
            Apagar(http, CookieMfa, CaminhoAuth);
            return Results.NoContent();
        }).AllowAnonymous();

        auth.MapPost("/cadastro", async (CadastroRequest dados, AuthService servico) =>
        {
            await servico.CadastrarAsync(dados);
            return Results.Json(
                new Mensagem("Se os dados estiverem corretos, enviamos um código de confirmação para o e-mail informado."),
                statusCode: StatusCodes.Status202Accepted);
        }).Validar<CadastroRequest>().AllowAnonymous();

        auth.MapPost("/cadastro/confirmar", async (ConfirmarCadastroRequest dados, AuthService servico, HttpContext http) =>
        {
            var login = await servico.ConfirmarCadastroAsync(dados.Email!, dados.Codigo!);
            GravarSessao(http, login.Sessao);
            return Results.Ok(login.Usuario);
        }).Validar<ConfirmarCadastroRequest>().AllowAnonymous();

        auth.MapPost("/primeiro-acesso", async (PrimeiroAcessoRequest dados, AuthService servico, HttpContext http) =>
        {
            var login = await servico.PrimeiroAcessoAsync(dados.Email!, dados.Codigo!, dados.Senha!);
            GravarSessao(http, login.Sessao);
            return Results.Ok(login.Usuario);
        }).Validar<PrimeiroAcessoRequest>().AllowAnonymous();

        // Se der tempo (item 23): POST /auth/codigo, PUT /auth/senha, PUT /auth/email.
    }

    private static void GravarSessao(HttpContext http, Sessao sessao)
    {
        http.Response.Cookies.Append(CookieAccess, sessao.AccessToken, Opcoes("/", sessao.AccessExpira));
        http.Response.Cookies.Append(CookieRefresh, sessao.RefreshToken, Opcoes(CaminhoAuth, sessao.RefreshExpira));
    }

    private static void ApagarSessao(HttpContext http)
    {
        Apagar(http, CookieAccess, "/");
        Apagar(http, CookieRefresh, CaminhoAuth);
    }

    private static void Apagar(HttpContext http, string nome, string caminho)
        => http.Response.Cookies.Delete(nome, Opcoes(caminho, null));

    private static CookieOptions Opcoes(string caminho, DateTimeOffset? expira) => new()
    {
        HttpOnly = true,
        Secure = true,
        SameSite = SameSiteMode.Lax,
        Path = caminho,
        Expires = expira,
        IsEssential = true
    };
}
