namespace SkyCrew.Api.Entities;

/// <summary>
/// Erro lançado por uma entidade quando alguém tenta deixá-la num estado
/// inválido (ex: aeronave com capacidade 0).
/// </summary>
/// <remarks>
/// <para>
/// Padrão da Aula 1 (PANET), seção 4 "Construtor com validação": o objeto
/// recusa dados ruins lançando <see cref="ArgumentException"/> com o nome do
/// parâmetro (<c>nameof</c>). Assim, se a entidade existe, os dados dela são válidos.
/// </para>
/// <para>
/// Esta classe herda de <see cref="ArgumentException"/> por dois motivos:
/// (1) o <c>TratamentoErros</c> consegue separar este erro, que é culpa do
/// dado enviado (responde 400), de um <see cref="ArgumentException"/> comum,
/// que é bug no código (responde 500); (2) a propriedade <see cref="Message"/>
/// devolve só o texto para o usuário. A original acrescenta
/// " (Parameter 'nome')" no fim, o que não pode ir para a tela.
/// </para>
/// </remarks>
public sealed class DadoInvalidoException : ArgumentException
{
    private readonly string mensagemParaUsuario;

    public DadoInvalidoException(string mensagem, string nomeDoParametro)
        : base(mensagem, nomeDoParametro)   // ": base(...)" chama o construtor do ArgumentException
    {
        mensagemParaUsuario = mensagem;
    }

    /// <summary>Texto que vai para o usuário, sem o nome do parâmetro.</summary>
    public override string Message => mensagemParaUsuario;
}

/// <summary>
/// Conferências repetidas nos construtores e métodos das entidades.
/// Classe estática porque só tem operações sem estado (Aula 1, seção 2.1).
/// </summary>
internal static class Validar
{
    /// <summary>
    /// Texto obrigatório com tamanho máximo. Devolve o texto sem espaços nas
    /// pontas, já pronto para guardar.
    /// </summary>
    /// <example><c>Nome = Validar.Texto(nome, 150, nameof(nome), "Informe o nome.");</c></example>
    public static string Texto(string? valor, int tamanhoMaximo, string nomeDoParametro, string mensagemSeVazio)
    {
        if (string.IsNullOrWhiteSpace(valor))
            throw new DadoInvalidoException(mensagemSeVazio, nomeDoParametro);

        var limpo = valor.Trim();
        if (limpo.Length > tamanhoMaximo)
            throw new DadoInvalidoException($"O campo pode ter até {tamanhoMaximo} caracteres.", nomeDoParametro);

        return limpo;
    }

    /// <summary>
    /// Texto opcional: vazio vira <c>null</c> (assim o banco não guarda "").
    /// </summary>
    public static string? TextoOpcional(string? valor, int tamanhoMaximo, string nomeDoParametro)
    {
        if (string.IsNullOrWhiteSpace(valor))
            return null;

        return Texto(valor, tamanhoMaximo, nomeDoParametro, mensagemSeVazio: "");
    }

    /// <summary>Confere se o texto é um dos valores fixos (ex: um dos 7 perfis).</summary>
    public static string UmDosValores(string valor, IReadOnlyCollection<string> permitidos, string nomeDoParametro, string mensagem)
    {
        if (!permitidos.Contains(valor))
            throw new DadoInvalidoException(mensagem, nomeDoParametro);

        return valor;
    }
}
