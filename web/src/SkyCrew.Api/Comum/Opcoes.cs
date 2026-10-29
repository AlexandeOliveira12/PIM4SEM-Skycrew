namespace SkyCrew.Api.Comum;

// Configurações lidas de variáveis de ambiente (ADR-0005). Nenhum valor
// secreto fica no código nem no appsettings.json. Ex: Jwt__Chave, Mfa__ChaveHmac.

public sealed class JwtOpcoes
{
    public const string Secao = "Jwt";
    public string Emissor { get; set; } = "SkyCrew.Api";
    public string Publico { get; set; } = "SkyCrew";
    /// <summary>Chave de assinatura do JWT (HMAC-SHA256), pelo menos 32 caracteres. Só por variável de ambiente.</summary>
    public string Chave { get; set; } = "";
}

public sealed class MfaOpcoes
{
    public const string Secao = "Mfa";
    /// <summary>Chave do HMAC-SHA256 dos códigos (ADR-0003), pelo menos 32 caracteres. Só por variável de ambiente.</summary>
    public string ChaveHmac { get; set; } = "";
}

public sealed class EmailOpcoes
{
    public const string Secao = "Email";
    /// <summary>Caixa de e-mail falsa local (Mailpit ou smtp4dev, ADR-0003).</summary>
    public string Host { get; set; } = "localhost";
    public int Porta { get; set; } = 1025;
    public string Remetente { get; set; } = "nao-responda@skycrew.example";
}

public sealed class CorsOpcoes
{
    public const string Secao = "Cors";
    /// <summary>Única origem aceita com credenciais (ADR-0001, item 3).</summary>
    public string OrigemWeb { get; set; } = "https://localhost:5002";
}
