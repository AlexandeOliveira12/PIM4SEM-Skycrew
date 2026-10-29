using System.ComponentModel.DataAnnotations;

namespace SkyCrew.Api.Comum;

/// <summary>
/// Confere as anotações ([Required], [StringLength]...) do corpo da requisição
/// antes de chamar o endpoint. Responde 400 com a primeira mensagem.
/// Uso: .Validar&lt;AeronaveRequest&gt;()
/// </summary>
/// <remarks>
/// <para>
/// Por que os *Request têm propriedades anuláveis (string?, int?): se fossem
/// "int", um campo que não veio no JSON chegaria como 0 e o [Required] não
/// perceberia a falta. Com "int?", ele chega null e o [Required] responde 400.
/// </para>
/// <para>
/// Consequência: depois deste filtro, o código usa "dados.Campo!" (Aula 2,
/// seção 3.3). O "!" não confere nada; só avisa o compilador de que este
/// filtro já garantiu o valor. Por isso o "!" só aparece em rotas com
/// .Validar&lt;T&gt;() e em campos com [Required]. Nos cadastros, ele fica
/// concentrado nos mapeadores (Contratos/Mapeadores.cs).
/// </para>
/// </remarks>
public sealed class FiltroValidacao<T> : IEndpointFilter where T : class
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext contexto, EndpointFilterDelegate proximo)
    {
        var corpo = contexto.Arguments.OfType<T>().FirstOrDefault();
        if (corpo is null)
            return Results.BadRequest(new Mensagem("Dados inválidos."));

        var erros = new List<ValidationResult>();
        if (!Validator.TryValidateObject(corpo, new ValidationContext(corpo), erros, validateAllProperties: true))
            return Results.BadRequest(new Mensagem(erros[0].ErrorMessage ?? "Dados inválidos."));

        return await proximo(contexto);
    }
}

public static class ValidacaoExtensions
{
    public static RouteHandlerBuilder Validar<T>(this RouteHandlerBuilder rota) where T : class
        => rota.AddEndpointFilter<FiltroValidacao<T>>();
}

/// <summary>Confere se o texto é um dos valores fixos do contrato.</summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class UmDosValoresAttribute(params string[] valores) : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is null) return ValidationResult.Success; // [Required] cuida do vazio
        return value is string texto && valores.Contains(texto, StringComparer.Ordinal)
            ? ValidationResult.Success
            : new ValidationResult(ErrorMessage ?? "Valor inválido.");
    }
}

/// <summary>Regras de formato usadas em mais de um lugar.</summary>
public static class Regras
{
    public const int SenhaMinimo = 14;   // ADR-0002, "Regra de senha"
    public const int SenhaMaximo = 64;
    public const string MensagemSenha = "A senha precisa ter de 14 a 64 caracteres.";

    /// <summary>Tira pontos, traço e espaços do CPF. Devolve nulo se não sobrarem 11 números (RN-13).</summary>
    public static string? NormalizarCpf(string? cpf)
    {
        if (string.IsNullOrWhiteSpace(cpf)) return null;
        var numeros = new string(cpf.Where(c => c is not ('.' or '-' or ' ')).ToArray());
        return numeros.Length == 11 && numeros.All(char.IsAsciiDigit) ? numeros : null;
    }

    public static string NormalizarEmail(string email) => email.Trim().ToLowerInvariant();

    public static bool SenhaValida(string? senha)
        => senha is not null && senha.Length is >= SenhaMinimo and <= SenhaMaximo;
}
