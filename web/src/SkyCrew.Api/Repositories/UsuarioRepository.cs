using Microsoft.EntityFrameworkCore;
using SkyCrew.Api.Data;
using SkyCrew.Api.Entities;

namespace SkyCrew.Api.Repositories;

public interface IUsuarioRepository
{
    /// <summary>Usuário com o passageiro ou o funcionário ligado a ele.</summary>
    Task<Usuario?> ObterPorEmailAsync(string email);
    Task<Usuario?> ObterPorIdAsync(int id);
    Task<bool> EmailExisteAsync(string email);
    void Adicionar(Usuario usuario);
    Task SalvarAsync(string? mensagemRepetido = null);
}

public sealed class UsuarioRepository(AppDbContext db) : IUsuarioRepository
{
    private IQueryable<Usuario> ComCadastro => db.Usuarios.Include(u => u.Passageiro).Include(u => u.Funcionario);

    public Task<Usuario?> ObterPorEmailAsync(string email) => ComCadastro.FirstOrDefaultAsync(u => u.Email == email);

    public Task<Usuario?> ObterPorIdAsync(int id) => ComCadastro.FirstOrDefaultAsync(u => u.Id == id);

    public Task<bool> EmailExisteAsync(string email) => db.Usuarios.AnyAsync(u => u.Email == email);

    public void Adicionar(Usuario usuario) => db.Usuarios.Add(usuario);

    public Task SalvarAsync(string? mensagemRepetido = null)
        => ErrosSql.Executar(() => db.SaveChangesAsync(), mensagemRepetido);
}
