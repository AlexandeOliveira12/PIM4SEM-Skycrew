using System.Net;
using System.Net.Http.Json;
using SkyCrew.Web.Models;

namespace SkyCrew.Web.Services;

/// <summary>
/// A API respondeu com erro. A Mensagem é o texto de { "mensagem": "..." },
/// já pensado para mostrar na tela (genérico, sem detalhe interno).
/// </summary>
public sealed class FalhaApi(HttpStatusCode status, string mensagem) : Exception(mensagem)
{
    public HttpStatusCode Status { get; } = status;

    /// <summary>Texto para quando a API está fora do ar ou a rede caiu.</summary>
    public const string SemConexao = "Não foi possível falar com o servidor. Tente de novo em instantes.";
}

public static class RespostaApi
{
    /// <summary>Lança FalhaApi com a mensagem da API quando a resposta não é 2xx.</summary>
    public static async Task GarantirSucessoAsync(this HttpResponseMessage resposta)
    {
        if (resposta.IsSuccessStatusCode)
            return;

        var mensagem = MensagemPadrao(resposta.StatusCode);
        try
        {
            var corpo = await resposta.Content.ReadFromJsonAsync<MensagemErro>();
            if (!string.IsNullOrWhiteSpace(corpo?.Mensagem))
                mensagem = corpo.Mensagem;
        }
        catch (Exception)
        {
            // Corpo vazio ou fora do formato: fica a mensagem padrão.
        }
        throw new FalhaApi(resposta.StatusCode, mensagem);
    }

    /// <summary>Confere o sucesso e lê o JSON da resposta.</summary>
    public static async Task<T> LerAsync<T>(this HttpResponseMessage resposta)
    {
        await resposta.GarantirSucessoAsync();
        return await resposta.Content.ReadFromJsonAsync<T>()
            ?? throw new FalhaApi(resposta.StatusCode, "Resposta vazia do servidor.");
    }

    private static string MensagemPadrao(HttpStatusCode status) => status switch
    {
        HttpStatusCode.Unauthorized => "Faça login para continuar.",
        HttpStatusCode.Forbidden => "Você não tem permissão para esta ação.",
        HttpStatusCode.NotFound => "Não encontrado.",
        HttpStatusCode.TooManyRequests => "Muitas tentativas. Espere um pouco e tente de novo.",
        _ => "Algo deu errado. Tente de novo em instantes."
    };
}
