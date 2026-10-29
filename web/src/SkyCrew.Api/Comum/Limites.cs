using System.Threading.RateLimiting;

namespace SkyCrew.Api.Comum;

/// <summary>
/// Limite de pedidos nas rotas de autenticação: 20 por minuto por endereço IP.
/// Soma-se ao bloqueio por tentativas da RN-15 (que é por conta).
/// </summary>
public static class Limites
{
    public const string Auth = "auth";

    public static IServiceCollection AdicionarLimites(this IServiceCollection services)
        => services.AddRateLimiter(opcoes =>
        {
            opcoes.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            opcoes.OnRejected = (contexto, ct) => new ValueTask(
                contexto.HttpContext.Response.WriteAsJsonAsync(new Mensagem("Muitas tentativas. Tente novamente mais tarde."), ct));

            opcoes.AddPolicy(Auth, http => RateLimitPartition.GetFixedWindowLimiter(
                http.Connection.RemoteIpAddress?.ToString() ?? "desconhecido",
                _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = 20,
                    Window = TimeSpan.FromMinutes(1),
                    QueueLimit = 0
                }));
        });
}
