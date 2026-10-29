using Microsoft.AspNetCore.Diagnostics;
using SkyCrew.Api.Entities;

namespace SkyCrew.Api.Comum;

/// <summary>
/// Transforma qualquer erro em { "mensagem": "..." } (contrato, "Formato de erros").
/// Erro inesperado vira 500 genérico; o detalhe fica só no log do servidor.
/// </summary>
public static class TratamentoErros
{
    public static void UsarTratamentoDeErros(this WebApplication app)
    {
        app.UseExceptionHandler(erro => erro.Run(async contexto =>
        {
            var excecao = contexto.Features.Get<IExceptionHandlerFeature>()?.Error;

            if (excecao is ErroApi erroApi)
            {
                contexto.Response.StatusCode = erroApi.Status;
                await contexto.Response.WriteAsJsonAsync(new Mensagem(erroApi.Message));
                return;
            }

            // Entidade recusou o dado no construtor ou num método (ex: "A origem e o
            // destino precisam ser cidades diferentes."). É culpa do dado enviado: 400.
            // Fica antes de qualquer "ArgumentException" genérico, que é bug e vira 500.
            if (excecao is DadoInvalidoException dadoInvalido)
            {
                contexto.Response.StatusCode = StatusCodes.Status400BadRequest;
                await contexto.Response.WriteAsJsonAsync(new Mensagem(dadoInvalido.Message));
                return;
            }

            if (excecao is BadHttpRequestException)
            {
                contexto.Response.StatusCode = StatusCodes.Status400BadRequest;
                await contexto.Response.WriteAsJsonAsync(new Mensagem("Dados inválidos."));
                return;
            }

            var logger = contexto.RequestServices.GetRequiredService<ILoggerFactory>().CreateLogger("SkyCrew.Erros");
            logger.LogError(excecao, "Erro inesperado em {Metodo} {Caminho}", contexto.Request.Method, contexto.Request.Path);

            contexto.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await contexto.Response.WriteAsJsonAsync(new Mensagem("Erro interno. Tente novamente mais tarde."));
        }));

        // Respostas sem corpo (ex: rota que não existe, JSON quebrado) também
        // recebem a mensagem genérica.
        app.UseStatusCodePages(async contexto =>
        {
            var resposta = contexto.HttpContext.Response;
            var texto = resposta.StatusCode switch
            {
                400 => "Dados inválidos.",
                401 => "Faça login para continuar.",
                403 => "Você não tem permissão para esta ação.",
                404 => "Recurso não encontrado.",
                405 => "Método não permitido.",
                415 => "Envie os dados em JSON.",
                429 => "Muitas tentativas. Tente novamente mais tarde.",
                _ => "Erro interno. Tente novamente mais tarde."
            };
            await resposta.WriteAsJsonAsync(new Mensagem(texto));
        });
    }
}
