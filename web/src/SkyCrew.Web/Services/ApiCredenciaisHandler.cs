using System.Net;
using Microsoft.AspNetCore.Components.WebAssembly.Http;

namespace SkyCrew.Web.Services;

/// <summary>
/// Passa por toda chamada do Web para a API e faz duas coisas:
///
/// 1. Manda os cookies (BrowserRequestCredentials.Include). Sem isso o
///    navegador não envia o access_token para outra porta (5002 -> 5001).
/// 2. Recebeu 401? Chama POST /auth/refresh UMA vez só e repete a chamada
///    (ADR-0003). Se várias chamadas recebem 401 juntas, só a primeira
///    renova; as outras esperam a trava e aproveitam a renovação. Se a
///    renovação falha, a sessão acabou: esquece o usuário e o Blazor volta
///    para o login.
///
/// As rotas /auth/* não passam pela renovação: lá o 401 é resposta normal
/// (senha ou código errado).
/// </summary>
public sealed class ApiCredenciaisHandler(EstadoAutenticacao estado) : DelegatingHandler
{
    private const string RotaRefresh = "/api/v1/auth/refresh";

    private readonly SemaphoreSlim trava = new(1, 1);
    private int renovacoes;   // muda a cada renovação que deu certo

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage pedido, CancellationToken ct)
    {
        pedido.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);

        if (EhRotaDeAuth(pedido))
            return await base.SendAsync(pedido, ct);

        // Guarda o corpo antes de enviar: um pedido já enviado não pode ser reenviado.
        var corpo = pedido.Content is null ? null : await pedido.Content.ReadAsByteArrayAsync(ct);
        var renovacoesAntes = Volatile.Read(ref renovacoes);

        var resposta = await base.SendAsync(pedido, ct);
        if (resposta.StatusCode != HttpStatusCode.Unauthorized)
            return resposta;

        if (!await RenovarAsync(pedido.RequestUri!, renovacoesAntes, ct))
        {
            await estado.SairLocalAsync();
            return resposta;
        }

        resposta.Dispose();
        return await base.SendAsync(Copiar(pedido, corpo), ct);
    }

    private async Task<bool> RenovarAsync(Uri endereco, int renovacoesAntes, CancellationToken ct)
    {
        await trava.WaitAsync(ct);
        try
        {
            // Outra chamada renovou enquanto esta esperava: só repetir.
            if (Volatile.Read(ref renovacoes) != renovacoesAntes)
                return true;

            using var refresh = new HttpRequestMessage(HttpMethod.Post, new Uri(endereco, RotaRefresh));
            refresh.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);
            using var resposta = await base.SendAsync(refresh, ct);
            if (!resposta.IsSuccessStatusCode)
                return false;

            Interlocked.Increment(ref renovacoes);
            return true;
        }
        catch (HttpRequestException)
        {
            return false;
        }
        finally
        {
            trava.Release();
        }
    }

    private static bool EhRotaDeAuth(HttpRequestMessage pedido)
        => pedido.RequestUri?.AbsolutePath.StartsWith("/api/v1/auth/", StringComparison.OrdinalIgnoreCase) == true;

    private static HttpRequestMessage Copiar(HttpRequestMessage original, byte[]? corpo)
    {
        var copia = new HttpRequestMessage(original.Method, original.RequestUri);
        foreach (var cabecalho in original.Headers)
            copia.Headers.TryAddWithoutValidation(cabecalho.Key, cabecalho.Value);

        if (corpo is not null)
        {
            copia.Content = new ByteArrayContent(corpo);
            foreach (var cabecalho in original.Content!.Headers)
                copia.Content.Headers.TryAddWithoutValidation(cabecalho.Key, cabecalho.Value);
        }

        copia.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);
        return copia;
    }
}
