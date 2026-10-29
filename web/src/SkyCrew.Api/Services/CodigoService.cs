using System.Buffers.Text;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using SkyCrew.Api.Comum;

namespace SkyCrew.Api.Services;

/// <summary>
/// Gera e confere os códigos do segundo fator e os valores secretos dos
/// cookies (ADR-0003). Sempre com o gerador aleatório seguro do .NET.
/// </summary>
public sealed class CodigoService(IOptions<MfaOpcoes> opcoes)
{
    /// <summary>Letras maiúsculas e números sem 0, O, 1, I e L: 31 símbolos.</summary>
    internal const string Alfabeto = "23456789ABCDEFGHJKMNPQRSTUVWXYZ";
    internal const int TamanhoCodigo = 8;

    private readonly byte[] chave = Encoding.UTF8.GetBytes(opcoes.Value.ChaveHmac);

    /// <summary>Código de 8 caracteres (ex fictício: K7XM4QPR).</summary>
    public static string NovoCodigo() => new(RandomNumberGenerator.GetItems<char>(Alfabeto, TamanhoCodigo));

    /// <summary>HMAC-SHA256 do código. Aceita minúsculas (o usuário pode digitar assim).</summary>
    public byte[] HashCodigo(string codigo)
        => HMACSHA256.HashData(chave, Encoding.UTF8.GetBytes(codigo.Trim().ToUpperInvariant()));

    /// <summary>Compara em tempo constante.</summary>
    public bool Confere(byte[] hashGuardado, string codigoDigitado)
        => CryptographicOperations.FixedTimeEquals(hashGuardado, HashCodigo(codigoDigitado));

    /// <summary>Valor aleatório de 256 bits para os cookies refresh_token e mfa_pendente.</summary>
    public static string NovoSegredo() => Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(32));

    /// <summary>O banco guarda só o SHA-256 do valor do cookie.</summary>
    public static byte[] HashSegredo(string segredo) => SHA256.HashData(Encoding.UTF8.GetBytes(segredo));
}
