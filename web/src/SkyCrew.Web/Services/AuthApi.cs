using System.Net.Http.Json;
using SkyCrew.Web.Models;

namespace SkyCrew.Web.Services;

/// <summary>
/// Cliente das rotas /api/v1/auth (docs/api-contract.md, "Autenticação").
/// Os cookies (mfa_pendente, access_token, refresh_token) são gravados e
/// lidos pelo navegador; o Web nunca vê os tokens (ADR-0002).
/// </summary>
public sealed class AuthApi(HttpClient http, EstadoAutenticacao estado)
{
    /// <summary>Passo 1: e-mail e senha. A API manda o código para o e-mail.</summary>
    public async Task LoginAsync(string email, string senha)
    {
        using var resposta = await http.PostAsJsonAsync("api/v1/auth/login", new { email, senha });
        await resposta.GarantirSucessoAsync();
    }

    /// <summary>Passo 2: o código do e-mail. Devolve quem entrou.</summary>
    public async Task<UsuarioResumo> ConfirmarMfaAsync(string codigo)
    {
        using var resposta = await http.PostAsJsonAsync("api/v1/auth/mfa", new { codigo });
        return await resposta.LerAsync<UsuarioResumo>();
    }

    /// <summary>Manda outro código (até 3 reenvios; depois a API responde 429).</summary>
    public async Task ReenviarCodigoAsync()
    {
        // Corpo vazio: no login a API usa o cookie mfa_pendente.
        using var resposta = await http.PostAsJsonAsync("api/v1/auth/codigo/reenviar", new { });
        await resposta.GarantirSucessoAsync();
    }

    /// <summary>Primeiro acesso do funcionário: cria a senha com o código e já entra.</summary>
    public async Task<UsuarioResumo> PrimeiroAcessoAsync(string email, string codigo, string senha)
    {
        using var resposta = await http.PostAsJsonAsync("api/v1/auth/primeiro-acesso", new { email, codigo, senha });
        return await resposta.LerAsync<UsuarioResumo>();
    }

    /// <summary>Novo código para uma conta Pendente (a API não revela se o e-mail existe).</summary>
    public async Task ReenviarCodigoContaPendenteAsync(string email)
    {
        using var resposta = await http.PostAsJsonAsync("api/v1/auth/codigo/reenviar", new { email });
        await resposta.GarantirSucessoAsync();
    }

    /// <summary>Sai: a API apaga os cookies e cancela o refresh token.</summary>
    public async Task SairAsync()
    {
        try
        {
            using var resposta = await http.PostAsync("api/v1/auth/logout", content: null);
        }
        catch (HttpRequestException)
        {
            // API fora do ar: sai pelo menos no navegador.
        }
        finally
        {
            await estado.SairLocalAsync();
        }
    }
}
