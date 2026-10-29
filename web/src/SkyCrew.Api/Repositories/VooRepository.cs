using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SkyCrew.Api.Comum;
using SkyCrew.Api.Contratos;
using SkyCrew.Api.Data;
using SkyCrew.Api.Entities;

namespace SkyCrew.Api.Repositories;

/// <summary>
/// Voos. Leitura pelo EF Core com projeção (Aula 4); cadastro e mudanças pelas
/// procedures, porque as regras RN-01 a RN-03 dependem de outras linhas do banco (ADR-0004).
/// </summary>
public interface IVooRepository
{
    Task<Paginado<VooResumoDto>> ListarAsync(FiltroVoos filtro, Paginacao paginacao);
    Task<VooDetalheDto?> ObterDetalheAsync(int id);
    /// <summary>usp_CadastrarVoo (RN-02, RN-03). Devolve o Id do voo novo.</summary>
    Task<int> CadastrarAsync(DadosVoo voo);
    /// <summary>usp_AlterarVoo (RN-02, RN-03).</summary>
    Task AlterarAsync(int id, DadosVoo voo);
    /// <summary>usp_AtualizarStatusVoo (RN-01). Cancelado dispara o RN-09 no banco.</summary>
    Task AtualizarStatusAsync(int id, string status);
}

public sealed class VooRepository(AppDbContext db) : IVooRepository
{
    public async Task<Paginado<VooResumoDto>> ListarAsync(FiltroVoos filtro, Paginacao paginacao)
    {
        // Filtros opcionais montados sobre o IQueryable: nada roda até o
        // CountAsync e o ToListAsync (Aula 4, seção 1).
        IQueryable<Voo> consulta = db.Voos.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filtro.Origem))
            consulta = consulta.Where(v => v.Rota.CidadeOrigem == filtro.Origem);
        if (!string.IsNullOrWhiteSpace(filtro.Destino))
            consulta = consulta.Where(v => v.Rota.Destino.Cidade == filtro.Destino);
        if (!string.IsNullOrWhiteSpace(filtro.Status))
            consulta = consulta.Where(v => v.Status == filtro.Status);
        if (filtro.Data is { } dia)
        {
            var inicio = HorarioBrasilia.InicioDoDiaUtc(dia);
            var fim = inicio.AddDays(1);
            consulta = consulta.Where(v => v.HorarioPartida >= inicio && v.HorarioPartida < fim);
        }

        // Duas idas ao banco: o total (para a tela saber quantas páginas há) e a página.
        var total = await consulta.CountAsync();

        // Ordem estável (partida e depois Id) é obrigatória para paginar (Aula 4, seção 2.1).
        var itens = await consulta
            .OrderBy(v => v.HorarioPartida).ThenBy(v => v.Id)
            .Skip(paginacao.Pular).Take(paginacao.Tamanho)
            .Select(VooMapper.ProjecaoResumo)
            .ToListAsync();

        return new Paginado<VooResumoDto>(itens, paginacao.Pagina, paginacao.Tamanho, total);
    }

    public Task<VooDetalheDto?> ObterDetalheAsync(int id)
        => db.Voos.AsNoTracking()
            .Where(v => v.Id == id)
            .Select(VooMapper.ProjecaoDetalhe)
            .FirstOrDefaultAsync();

    public async Task<int> CadastrarAsync(DadosVoo voo)
    {
        // Parâmetro de saída: a procedure devolve o Id do voo novo por ele.
        // Os outros parâmetros vão tipados (nunca texto montado), o que evita SQL injection.
        var novoId = new SqlParameter("@VooId", SqlDbType.Int) { Direction = ParameterDirection.Output };

        await ErrosSql.Executar(() => db.Database.ExecuteSqlRawAsync(
            "EXEC dbo.usp_CadastrarVoo @Numero, @RotaId, @AeronaveId, @HorarioPartida, @HorarioChegada, @VooId OUTPUT",
            Texto("@Numero", voo.Numero, 10),
            Inteiro("@RotaId", voo.RotaId),
            Inteiro("@AeronaveId", voo.AeronaveId),
            Data("@HorarioPartida", voo.Partida),
            Data("@HorarioChegada", voo.Chegada),
            novoId));

        return (int)novoId.Value;
    }

    public Task AlterarAsync(int id, DadosVoo voo)
        => ErrosSql.Executar(() => db.Database.ExecuteSqlRawAsync(
            "EXEC dbo.usp_AlterarVoo @VooId, @Numero, @RotaId, @AeronaveId, @HorarioPartida, @HorarioChegada",
            Inteiro("@VooId", id),
            Texto("@Numero", voo.Numero, 10),
            Inteiro("@RotaId", voo.RotaId),
            Inteiro("@AeronaveId", voo.AeronaveId),
            Data("@HorarioPartida", voo.Partida),
            Data("@HorarioChegada", voo.Chegada)));

    public Task AtualizarStatusAsync(int id, string status)
        => ErrosSql.Executar(() => db.Database.ExecuteSqlRawAsync(
            "EXEC dbo.usp_AtualizarStatusVoo @VooId, @NovoStatus",
            Inteiro("@VooId", id),
            Texto("@NovoStatus", status, 12)));

    // Atalhos para criar os parâmetros das procedures (usados também pelos
    // repositórios de reserva e dashboard).
    internal static SqlParameter Inteiro(string nome, int valor) => new(nome, SqlDbType.Int) { Value = valor };

    internal static SqlParameter Texto(string nome, string valor, int tamanho)
        => new(nome, SqlDbType.NVarChar, tamanho) { Value = valor };

    internal static SqlParameter Data(string nome, DateTime valor)
        => new(nome, SqlDbType.DateTime2) { Value = AppDbContext.ParaUtc(valor) };
}
