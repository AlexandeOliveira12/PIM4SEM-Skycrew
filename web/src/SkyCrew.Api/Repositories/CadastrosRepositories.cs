using Microsoft.EntityFrameworkCore;
using SkyCrew.Api.Contratos;
using SkyCrew.Api.Data;
using SkyCrew.Api.Entities;

namespace SkyCrew.Api.Repositories;

// ============================================================================
// Repositórios dos cadastros simples: aeronaves, destinos e rotas.
//
// Regras seguidas em todos os repositórios (Aulas 2.5 e 4 de PANET):
//   - Leitura para mostrar na tela: AsNoTracking + Select direto para o DTO
//     (projeção). O banco devolve só as colunas usadas e o EF não guarda cópia
//     para rastrear mudanças (Aula 4, seções 3 e 4).
//   - Leitura para alterar ("ObterParaAlterarAsync"): entidade inteira, COM
//     rastreamento, senão o SaveChanges ignora a mudança (Aula 4, seção 4).
//   - A consulta é montada como IQueryable e executada uma vez só, no
//     ToListAsync/FirstOrDefaultAsync, antes de sair do método (Aula 2.5, seção 8.3).
//   - Lista pronta volta como IReadOnlyList<T>: "já está pronta, tem Count,
//     não altere" (Aula 2.5, seção 8.2).
//   - Interface + classe (IAeronaveRepository / AeronaveRepository): o service
//     depende da interface, e o Program.cs escolhe a classe (injeção de
//     dependência, ADR-0001).
// ============================================================================

public interface IAeronaveRepository
{
    /// <summary>Aeronaves ativas (ou inativas), em ordem de prefixo.</summary>
    Task<IReadOnlyList<AeronaveDto>> ListarAsync(bool ativo);

    /// <summary>Uma aeronave pronta para a resposta, ou null se não existe.</summary>
    Task<AeronaveDto?> ObterDtoAsync(int id);

    /// <summary>A entidade com rastreamento, para alterar e depois salvar.</summary>
    Task<Aeronave?> ObterParaAlterarAsync(int id);

    void Adicionar(Aeronave aeronave);

    /// <summary>Grava as mudanças. Prefixo repetido vira 409 "Prefixo já cadastrado.".</summary>
    Task SalvarAsync();
}

// "(AppDbContext db)" depois do nome é um construtor primário (C# 12): o
// parâmetro "db" fica disponível em toda a classe, como se fosse um campo
// privado preenchido pelo construtor.
public sealed class AeronaveRepository(AppDbContext db) : IAeronaveRepository
{
    public async Task<IReadOnlyList<AeronaveDto>> ListarAsync(bool ativo)
        => await db.Aeronaves.AsNoTracking()
            .Where(a => a.Ativo == ativo)
            .OrderBy(a => a.Prefixo)
            .Select(AeronaveMapper.Projecao)
            .ToListAsync();

    public Task<AeronaveDto?> ObterDtoAsync(int id)
        => db.Aeronaves.AsNoTracking()
            .Where(a => a.Id == id)
            .Select(AeronaveMapper.Projecao)
            .FirstOrDefaultAsync();

    public Task<Aeronave?> ObterParaAlterarAsync(int id) => db.Aeronaves.FirstOrDefaultAsync(a => a.Id == id);

    public void Adicionar(Aeronave aeronave) => db.Aeronaves.Add(aeronave);

    public Task SalvarAsync() => ErrosSql.Executar(() => db.SaveChangesAsync(), "Prefixo já cadastrado.");
}

public interface IDestinoRepository
{
    Task<IReadOnlyList<DestinoDto>> ListarAsync(bool ativo);
    Task<DestinoDto?> ObterDtoAsync(int id);

    /// <summary>A entidade com rastreamento: a rota guarda uma ligação para ela.</summary>
    Task<Destino?> ObterEntidadeAsync(int id);
}

public sealed class DestinoRepository(AppDbContext db) : IDestinoRepository
{
    public async Task<IReadOnlyList<DestinoDto>> ListarAsync(bool ativo)
        => await db.Destinos.AsNoTracking()
            .Where(d => d.Ativo == ativo)
            .OrderBy(d => d.Cidade)
            .Select(DestinoMapper.Projecao)
            .ToListAsync();

    public Task<DestinoDto?> ObterDtoAsync(int id)
        => db.Destinos.AsNoTracking()
            .Where(d => d.Id == id)
            .Select(DestinoMapper.Projecao)
            .FirstOrDefaultAsync();

    public Task<Destino?> ObterEntidadeAsync(int id) => db.Destinos.FirstOrDefaultAsync(d => d.Id == id);
}

public interface IRotaRepository
{
    Task<IReadOnlyList<RotaDto>> ListarAsync(bool ativo);
    Task<RotaDto?> ObterDtoAsync(int id);

    /// <summary>A entidade com o destino (para alterar e depois montar a resposta).</summary>
    Task<Rota?> ObterParaAlterarAsync(int id);

    void Adicionar(Rota rota);
    Task SalvarAsync();
}

public sealed class RotaRepository(AppDbContext db) : IRotaRepository
{
    // A projeção usa r.Destino.Cidade: o EF gera o JOIN com Destino sozinho,
    // sem precisar de Include (Aula 4, seção 5, "verificar se a projeção resolve").
    public async Task<IReadOnlyList<RotaDto>> ListarAsync(bool ativo)
        => await db.Rotas.AsNoTracking()
            .Where(r => r.Ativo == ativo)
            .OrderBy(r => r.CidadeOrigem).ThenBy(r => r.Destino.Cidade)
            .Select(RotaMapper.Projecao)
            .ToListAsync();

    public Task<RotaDto?> ObterDtoAsync(int id)
        => db.Rotas.AsNoTracking()
            .Where(r => r.Id == id)
            .Select(RotaMapper.Projecao)
            .FirstOrDefaultAsync();

    // Aqui o Include é necessário: a entidade inteira vai ser alterada e o
    // Destino é usado depois, no ParaDto da resposta.
    public Task<Rota?> ObterParaAlterarAsync(int id)
        => db.Rotas.Include(r => r.Destino).FirstOrDefaultAsync(r => r.Id == id);

    public void Adicionar(Rota rota) => db.Rotas.Add(rota);

    public Task SalvarAsync() => ErrosSql.Executar(() => db.SaveChangesAsync(), "Rota já cadastrada.");
}
