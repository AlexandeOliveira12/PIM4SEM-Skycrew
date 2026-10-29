using Microsoft.EntityFrameworkCore;
using SkyCrew.Api.Contratos;
using SkyCrew.Api.Data;
using SkyCrew.Api.Entities;

namespace SkyCrew.Api.Repositories;

// Repositórios de passageiros e funcionários. Mesmas regras explicadas no topo
// de CadastrosRepositories.cs (projeção, AsNoTracking, IReadOnlyList).

public interface IPassageiroRepository
{
    Task<PassageiroDto?> ObterDtoAsync(int id);

    /// <summary>O passageiro do usuário logado, com o usuário junto, para mostrar ou alterar o próprio cadastro.</summary>
    Task<Passageiro?> ObterPorUsuarioIdAsync(int usuarioId);

    /// <summary>Só o Id do passageiro do usuário logado (as reservas precisam só dele).</summary>
    Task<int?> ObterIdPorUsuarioAsync(int usuarioId);

    Task<bool> CpfExisteAsync(string cpf);

    /// <summary>Busca por CPF exato e/ou parte do nome (ou do nome social). No máximo 200 resultados.</summary>
    Task<IReadOnlyList<PassageiroDto>> ListarAsync(string? cpf, string? nome, bool ativo);

    Task SalvarAsync();
}

public sealed class PassageiroRepository(AppDbContext db) : IPassageiroRepository
{
    /// <summary>
    /// Limite da busca de passageiros. O contrato não pagina esta lista; o limite
    /// evita trazer a tabela inteira se a busca vier vazia (Aula 4, seção 2.1).
    /// </summary>
    private const int MaximoResultados = 200;

    public Task<PassageiroDto?> ObterDtoAsync(int id)
        => db.Passageiros.AsNoTracking()
            .Where(p => p.Id == id)
            .Select(PassageiroMapper.Projecao)
            .FirstOrDefaultAsync();

    public Task<Passageiro?> ObterPorUsuarioIdAsync(int usuarioId)
        => db.Passageiros.Include(p => p.Usuario).FirstOrDefaultAsync(p => p.UsuarioId == usuarioId);

    // "(int?)p.Id": sem o cast, FirstOrDefault devolveria 0 quando não acha,
    // e 0 poderia ser confundido com um Id. Com int?, "não achou" vira null.
    public Task<int?> ObterIdPorUsuarioAsync(int usuarioId)
        => db.Passageiros.AsNoTracking()
            .Where(p => p.UsuarioId == usuarioId)
            .Select(p => (int?)p.Id)
            .FirstOrDefaultAsync();

    // Any vira EXISTS no SQL: para no primeiro que achar (Aula 4, seção 2.4).
    public Task<bool> CpfExisteAsync(string cpf) => db.Passageiros.AnyAsync(p => p.Cpf == cpf);

    public async Task<IReadOnlyList<PassageiroDto>> ListarAsync(string? cpf, string? nome, bool ativo)
    {
        // Filtros opcionais: a consulta vai sendo montada e só roda no ToListAsync,
        // num SQL só (Aula 4, seção 1).
        IQueryable<Passageiro> consulta = db.Passageiros.AsNoTracking().Where(p => p.Ativo == ativo);

        if (cpf is not null)
            consulta = consulta.Where(p => p.Cpf == cpf);

        if (!string.IsNullOrWhiteSpace(nome))
            consulta = consulta.Where(p => p.Nome.Contains(nome) || (p.NomeSocial != null && p.NomeSocial.Contains(nome)));

        return await consulta
            .OrderBy(p => p.Nome)
            .Take(MaximoResultados)
            .Select(PassageiroMapper.Projecao)
            .ToListAsync();
    }

    public Task SalvarAsync() => db.SaveChangesAsync();
}

public interface IFuncionarioRepository
{
    Task<FuncionarioDto?> ObterDtoAsync(int id);

    /// <summary>A entidade com o usuário, para alterar (dados, perfil, ativo).</summary>
    Task<Funcionario?> ObterParaAlterarAsync(int id);

    Task<IReadOnlyList<FuncionarioDto>> ListarAsync(string? cargo, bool ativo);

    /// <param name="exceto">Id do próprio funcionário, para a alteração não acusar a matrícula dele mesmo.</param>
    Task<bool> MatriculaExisteAsync(string matricula, int? exceto = null);

    /// <summary>Adiciona o funcionário. O usuário ligado a ele é gravado junto.</summary>
    void Adicionar(Funcionario funcionario);

    Task SalvarAsync();
}

public sealed class FuncionarioRepository(AppDbContext db) : IFuncionarioRepository
{
    public Task<FuncionarioDto?> ObterDtoAsync(int id)
        => db.Funcionarios.AsNoTracking()
            .Where(f => f.Id == id)
            .Select(FuncionarioMapper.Projecao)
            .FirstOrDefaultAsync();

    public Task<Funcionario?> ObterParaAlterarAsync(int id)
        => db.Funcionarios.Include(f => f.Usuario).FirstOrDefaultAsync(f => f.Id == id);

    public async Task<IReadOnlyList<FuncionarioDto>> ListarAsync(string? cargo, bool ativo)
    {
        IQueryable<Funcionario> consulta = db.Funcionarios.AsNoTracking().Where(f => f.Ativo == ativo);

        if (!string.IsNullOrWhiteSpace(cargo))
            consulta = consulta.Where(f => f.Cargo == cargo);

        return await consulta
            .OrderBy(f => f.Nome)
            .Select(FuncionarioMapper.Projecao)
            .ToListAsync();
    }

    public Task<bool> MatriculaExisteAsync(string matricula, int? exceto = null)
        => db.Funcionarios.AnyAsync(f => f.Matricula == matricula && (exceto == null || f.Id != exceto));

    public void Adicionar(Funcionario funcionario) => db.Funcionarios.Add(funcionario);

    public Task SalvarAsync()
        => ErrosSql.Executar(() => db.SaveChangesAsync(), "E-mail ou matrícula já cadastrados.");
}
