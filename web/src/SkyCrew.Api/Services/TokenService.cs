using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using SkyCrew.Api.Comum;

namespace SkyCrew.Api.Services;

/// <summary>Cria o access_token: JWT de 15 minutos com sub, perfil, exp e jti (ADR-0003).</summary>
public sealed class TokenService(IOptions<JwtOpcoes> opcoes)
{
    public static readonly TimeSpan Validade = TimeSpan.FromMinutes(15);

    private readonly JsonWebTokenHandler gerador = new();

    /// <summary>
    /// Cria o JWT. Recebe só o Id e o perfil (e não o usuário inteiro) porque
    /// o token carrega apenas esses dois dados: o menor contrato que basta
    /// (Aula 2.5, seção 8.1).
    /// </summary>
    public (string Token, DateTimeOffset Expira) CriarAccessToken(int usuarioId, string perfil, DateTimeOffset agora)
    {
        var expira = agora + Validade;
        var descricao = new SecurityTokenDescriptor
        {
            Issuer = opcoes.Value.Emissor,
            Audience = opcoes.Value.Publico,
            IssuedAt = agora.UtcDateTime,
            NotBefore = agora.UtcDateTime,
            Expires = expira.UtcDateTime,
            Claims = new Dictionary<string, object>
            {
                [UsuarioLogado.ClaimId] = usuarioId.ToString(),
                [UsuarioLogado.ClaimPerfil] = perfil,
                [JwtRegisteredClaimNames.Jti] = Guid.NewGuid().ToString("N")
            },
            SigningCredentials = new SigningCredentials(Chave(opcoes.Value), SecurityAlgorithms.HmacSha256)
        };
        return (gerador.CreateToken(descricao), expira);
    }

    public static SymmetricSecurityKey Chave(JwtOpcoes jwt) => new(Encoding.UTF8.GetBytes(jwt.Chave));
}
