using Microsoft.EntityFrameworkCore;
using SkyCrew.Api.Data;
using SkyCrew.Api.Entities;

namespace SkyCrew.Api.Repositories;

/// <summary>Refresh tokens e códigos do segundo fator (ADR-0003).</summary>
public interface ISessaoRepository
{
    void AdicionarToken(RefreshToken token);
    Task<RefreshToken?> ObterTokenPorHashAsync(byte[] hash);
    /// <summary>Cancela todos os refresh tokens ainda ativos do usuário.</summary>
    Task RevogarTodosAsync(int usuarioId, DateTime agoraUtc);

    void AdicionarCodigo(CodigoVerificacao codigo);
    Task<CodigoVerificacao?> ObterCodigoPorDesafioAsync(byte[] desafioHash);
    /// <summary>Código mais recente ainda não usado do usuário para a finalidade.</summary>
    Task<CodigoVerificacao?> ObterUltimoCodigoAsync(int usuarioId, string finalidade);
    /// <summary>Faz vencer os códigos abertos (quando um novo é criado).</summary>
    Task InvalidarCodigosAsync(int usuarioId, string finalidade, DateTime agoraUtc);

    Task SalvarAsync();
}

public sealed class SessaoRepository(AppDbContext db) : ISessaoRepository
{
    public void AdicionarToken(RefreshToken token) => db.RefreshTokens.Add(token);

    public Task<RefreshToken?> ObterTokenPorHashAsync(byte[] hash)
        => db.RefreshTokens
            .Include(t => t.Usuario).ThenInclude(u => u.Passageiro)
            .Include(t => t.Usuario).ThenInclude(u => u.Funcionario)
            .FirstOrDefaultAsync(t => t.TokenHash == hash);

    public Task RevogarTodosAsync(int usuarioId, DateTime agoraUtc)
        => db.RefreshTokens
            .Where(t => t.UsuarioId == usuarioId && t.RevogadoEm == null)
            .ExecuteUpdateAsync(s => s.SetProperty(t => t.RevogadoEm, agoraUtc));

    public void AdicionarCodigo(CodigoVerificacao codigo) => db.CodigosVerificacao.Add(codigo);

    public Task<CodigoVerificacao?> ObterCodigoPorDesafioAsync(byte[] desafioHash)
        => db.CodigosVerificacao
            .Include(c => c.Usuario).ThenInclude(u => u.Passageiro)
            .Include(c => c.Usuario).ThenInclude(u => u.Funcionario)
            .FirstOrDefaultAsync(c => c.DesafioHash == desafioHash);

    public Task<CodigoVerificacao?> ObterUltimoCodigoAsync(int usuarioId, string finalidade)
        => db.CodigosVerificacao
            .Where(c => c.UsuarioId == usuarioId && c.Finalidade == finalidade && c.UsadoEm == null)
            .OrderByDescending(c => c.Id)
            .FirstOrDefaultAsync();

    public Task InvalidarCodigosAsync(int usuarioId, string finalidade, DateTime agoraUtc)
        => db.CodigosVerificacao
            .Where(c => c.UsuarioId == usuarioId && c.Finalidade == finalidade && c.UsadoEm == null && c.ExpiraEm > agoraUtc)
            .ExecuteUpdateAsync(s => s.SetProperty(c => c.ExpiraEm, agoraUtc));

    public Task SalvarAsync() => db.SaveChangesAsync();
}
