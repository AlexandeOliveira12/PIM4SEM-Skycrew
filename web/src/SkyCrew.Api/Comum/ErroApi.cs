namespace SkyCrew.Api.Comum;

/// <summary>
/// Erro esperado (regra de negócio, dado inválido, não encontrado).
/// O tratador de erros transforma em { "mensagem": "..." } com o código HTTP.
/// A mensagem vai para o cliente, então nunca pode ter detalhe interno.
/// </summary>
public sealed class ErroApi(int status, string mensagem) : Exception(mensagem)
{
    public int Status { get; } = status;

    public static ErroApi Invalido(string mensagem) => new(StatusCodes.Status400BadRequest, mensagem);
    public static ErroApi NaoAutorizado(string mensagem = "Credenciais inválidas.") => new(StatusCodes.Status401Unauthorized, mensagem);
    public static ErroApi NaoEncontrado(string mensagem) => new(StatusCodes.Status404NotFound, mensagem);
    public static ErroApi Conflito(string mensagem) => new(StatusCodes.Status409Conflict, mensagem);
    public static ErroApi MuitasTentativas() => new(StatusCodes.Status429TooManyRequests, "Muitas tentativas. Tente novamente mais tarde.");
}

/// <summary>Corpo padrão de erro do contrato: { "mensagem": "..." }.</summary>
public sealed record Mensagem(string mensagem);
