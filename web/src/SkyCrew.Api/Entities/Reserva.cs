using SkyCrew.Api.Comum;

namespace SkyCrew.Api.Entities;

/// <summary>
/// Tabela Reserva. Criada só pela usp_CriarReserva (RN-04 a RN-07, com trava
/// de lotação, ADR-0004). Na API, a única mudança possível é cancelar (RN-08).
/// </summary>
public class Reserva
{
    /// <summary>Prazo mínimo para o passageiro cancelar sozinho pelo app (RN-08).</summary>
    public static readonly TimeSpan PrazoCancelamentoPassageiro = TimeSpan.FromHours(24);

    /// <summary>Usado só pelo EF Core ao ler do banco.</summary>
    private Reserva() { }

    public int Id { get; private set; }
    public int PassageiroId { get; private set; }
    public int VooId { get; private set; }
    public decimal Valor { get; private set; }
    public string FormaPagamento { get; private set; } = "";
    public string Status { get; private set; } = "";
    public DateTime CriadaEm { get; private set; }
    public DateTime? CanceladaEm { get; private set; }
    public DateTime? CheckinEm { get; private set; }
    public string? CodigoEmbarque { get; private set; }

    public Passageiro Passageiro { get; private set; } = null!;
    public Voo Voo { get; private set; } = null!;

    /// <summary>
    /// Cancela a reserva, se a RN-08 deixar.
    /// </summary>
    /// <returns>
    /// <c>null</c> quando cancelou; senão, o motivo da recusa, para mostrar ao usuário.
    /// </returns>
    /// <remarks>
    /// Recusar o cancelamento não é um erro de programação, é um resultado
    /// previsto pela regra. Por isso o método devolve o motivo em vez de lançar
    /// exceção, como o <c>Vender</c> da Aula 1 (seção 11) devolve <c>false</c>.
    /// Quando recusa, nada muda na reserva. Precisa do <see cref="Voo"/>
    /// carregado (o repositório lê a reserva com <c>Include(r => r.Voo)</c>).
    /// </remarks>
    public string? Cancelar(string perfilDeQuemPede, DateTime agoraUtc)
    {
        var motivo = MotivoParaNaoCancelar(Status, CheckinEm, Voo.HorarioPartida, Voo.Status, perfilDeQuemPede, agoraUtc);
        if (motivo is not null)
            return motivo;

        Status = StatusReserva.Cancelada;
        CanceladaEm = agoraUtc;
        return null;   // o trigger tr_Reserva_Auditoria grava quem cancelou
    }

    /// <summary>
    /// RN-08 (decidida pelo Alexandre em 26/10/2026), escrita como função pura:
    /// recebe só valores e devolve o motivo da recusa, ou <c>null</c> se pode cancelar.
    /// </summary>
    /// <remarks>
    /// É estática e não lê nada do objeto para poder ser testada sem banco e sem
    /// montar uma reserva inteira (ver RegrasTests). O <see cref="Cancelar"/> usa esta função.
    /// A ordem das conferências importa: a primeira regra que barrar é a mensagem mostrada.
    /// </remarks>
    public static string? MotivoParaNaoCancelar(string statusReserva, DateTime? checkinEm, DateTime partidaUtc,
        string statusVoo, string perfilDeQuemPede, DateTime agoraUtc)
    {
        if (statusReserva != StatusReserva.Confirmada)
            return "A reserva já está cancelada.";

        // Depois da partida, ninguém cancela (nem o atendente, nem o TI).
        if (agoraUtc >= partidaUtc || statusVoo == StatusVoo.Concluido)
            return "O voo já partiu. A reserva não pode mais ser cancelada.";

        // Daqui para baixo, só o passageiro tem limite. Atendente e TI cancelam até a partida.
        if (perfilDeQuemPede == Perfis.Passageiro)
        {
            // Check-in trava o cancelamento pelo app.
            if (checkinEm is not null)
                return "Depois do check-in, só o atendimento pode cancelar a reserva.";

            if (partidaUtc - agoraUtc < PrazoCancelamentoPassageiro)
                return "Faltam menos de 24 horas para a partida. Fale com o atendimento para cancelar.";
        }

        return null;
    }
}

/// <summary>
/// Tabela ReservaLog: histórico de cada mudança de reserva. Só o trigger
/// tr_Reserva_Auditoria grava nela; a API apenas lê.
/// </summary>
public class ReservaLog
{
    /// <summary>Usado só pelo EF Core ao ler do banco.</summary>
    private ReservaLog() { }

    public long Id { get; private set; }
    public int ReservaId { get; private set; }
    public string Acao { get; private set; } = "";
    public string? StatusAnterior { get; private set; }
    public string StatusNovo { get; private set; } = "";
    public int? UsuarioId { get; private set; }
    public DateTime Em { get; private set; }
}
