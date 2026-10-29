using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SkyCrew.Api.Comum;
using SkyCrew.Api.Contratos;
using SkyCrew.Api.Data;
using SkyCrew.Api.Entities;

namespace SkyCrew.Api.Repositories;

/// <summary>
/// Reservas. Leitura com projeção (Aula 4); criar pela usp_CriarReserva (trava
/// de lotação, ADR-0004); cancelar pelo EF Core, com a regra na entidade (RN-08).
/// </summary>
public interface IReservaRepository
{
    Task<Paginado<ReservaDto>> ListarAsync(FiltroReservas filtro, Paginacao paginacao);
    Task<ReservaDto?> ObterDtoAsync(int id);
    /// <summary>A entidade com o voo, com rastreamento, para cancelar e salvar.</summary>
    Task<Reserva?> ObterParaCancelarAsync(int id);
    /// <summary>usp_CriarReserva (RN-04 a RN-07). Devolve o Id da reserva nova.</summary>
    Task<int> CriarAsync(int passageiroId, int vooId, string formaPagamento);
    Task SalvarAsync();
}

public sealed class ReservaRepository(AppDbContext db) : IReservaRepository
{
    public async Task<Paginado<ReservaDto>> ListarAsync(FiltroReservas filtro, Paginacao paginacao)
    {
        IQueryable<Reserva> consulta = db.Reservas.AsNoTracking();
        if (filtro.VooId is { } vooId)
            consulta = consulta.Where(r => r.VooId == vooId);
        if (filtro.PassageiroId is { } passageiroId)
            consulta = consulta.Where(r => r.PassageiroId == passageiroId);
        if (!string.IsNullOrWhiteSpace(filtro.Status))
            consulta = consulta.Where(r => r.Status == filtro.Status);

        var total = await consulta.CountAsync();
        var itens = await consulta
            .OrderByDescending(r => r.CriadaEm).ThenByDescending(r => r.Id)
            .Skip(paginacao.Pular).Take(paginacao.Tamanho)
            .Select(ReservaMapper.Projecao)
            .ToListAsync();

        return new Paginado<ReservaDto>(itens, paginacao.Pagina, paginacao.Tamanho, total);
    }

    public Task<ReservaDto?> ObterDtoAsync(int id)
        => db.Reservas.AsNoTracking().Where(r => r.Id == id).Select(ReservaMapper.Projecao).FirstOrDefaultAsync();

    // Include(r => r.Voo): a regra de cancelamento (Reserva.Cancelar) precisa da
    // partida e do status do voo.
    public Task<Reserva?> ObterParaCancelarAsync(int id)
        => db.Reservas.Include(r => r.Voo).FirstOrDefaultAsync(r => r.Id == id);

    public async Task<int> CriarAsync(int passageiroId, int vooId, string formaPagamento)
    {
        var novoId = new SqlParameter("@ReservaId", SqlDbType.Int) { Direction = ParameterDirection.Output };

        await ErrosSql.Executar(() => db.Database.ExecuteSqlRawAsync(
            "EXEC dbo.usp_CriarReserva @PassageiroId, @VooId, @FormaPagamento, @ReservaId OUTPUT",
            VooRepository.Inteiro("@PassageiroId", passageiroId),
            VooRepository.Inteiro("@VooId", vooId),
            VooRepository.Texto("@FormaPagamento", formaPagamento, 20),
            novoId),
            "O passageiro já tem uma reserva neste voo.");

        return (int)novoId.Value;
    }

    public Task SalvarAsync() => db.SaveChangesAsync();
}
