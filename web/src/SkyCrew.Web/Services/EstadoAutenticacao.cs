using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;
using SkyCrew.Web.Models;

namespace SkyCrew.Web.Services;

/// <summary>
/// Diz ao Blazor quem está logado, para mostrar o menu e proteger as telas.
///
/// Os tokens ficam em cookies HttpOnly que o JavaScript não lê (ADR-0002).
/// Por isso o Web guarda só o { id, nome, perfil } recebido no login, no
/// localStorage do navegador, para a sessão continuar depois de recarregar
/// a página. Não é segredo: a API confere o cookie em toda chamada. Se o
/// cookie venceu, a primeira chamada recebe 401, a renovação falha e o
/// ApiCredenciaisHandler chama SairLocalAsync, que volta para o login.
/// </summary>
public sealed class EstadoAutenticacao(IJSRuntime js) : AuthenticationStateProvider
{
    private const string Chave = "skycrew.usuario";
    private static readonly AuthenticationState Anonimo = new(new ClaimsPrincipal(new ClaimsIdentity()));

    private UsuarioResumo? usuario;
    private bool carregado;

    /// <summary>Quem está logado, ou null.</summary>
    public UsuarioResumo? Usuario => usuario;

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        if (!carregado)
        {
            usuario = await LerAsync();
            carregado = true;
        }
        return Montar(usuario);
    }

    /// <summary>Chamado depois do MFA, com a resposta da API.</summary>
    public async Task EntrarAsync(UsuarioResumo novo)
    {
        usuario = novo;
        carregado = true;
        await GravarAsync(JsonSerializer.Serialize(novo));
        NotifyAuthenticationStateChanged(Task.FromResult(Montar(novo)));
    }

    /// <summary>Esquece o usuário no navegador (os cookies são apagados pela API no logout).</summary>
    public async Task SairLocalAsync()
    {
        usuario = null;
        carregado = true;
        await GravarAsync(null);
        NotifyAuthenticationStateChanged(Task.FromResult(Anonimo));
    }

    private static AuthenticationState Montar(UsuarioResumo? u)
    {
        if (u is null)
            return Anonimo;

        var identidade = new ClaimsIdentity(
            [
                new Claim(ClaimTypes.NameIdentifier, u.Id.ToString()),
                new Claim(ClaimTypes.Name, u.Nome),
                new Claim(ClaimTypes.Role, u.Perfil)
            ],
            authenticationType: "SkyCrew",
            nameType: ClaimTypes.Name,
            roleType: ClaimTypes.Role);
        return new AuthenticationState(new ClaimsPrincipal(identidade));
    }

    private async Task<UsuarioResumo?> LerAsync()
    {
        try
        {
            var json = await js.InvokeAsync<string?>("localStorage.getItem", Chave);
            return string.IsNullOrEmpty(json) ? null : JsonSerializer.Deserialize<UsuarioResumo>(json);
        }
        catch (Exception)
        {
            // localStorage bloqueado ou valor estragado: trata como deslogado.
            return null;
        }
    }

    private async Task GravarAsync(string? json)
    {
        try
        {
            if (json is null)
                await js.InvokeVoidAsync("localStorage.removeItem", Chave);
            else
                await js.InvokeVoidAsync("localStorage.setItem", Chave, json);
        }
        catch (Exception)
        {
            // Sem localStorage a sessão só não sobrevive a recarregar a página.
        }
    }
}
