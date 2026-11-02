/// Reserva do passageiro, como vem de `GET /reservas/minhas`.
class Reserva {
  const Reserva({
    required this.id,
    required this.vooId,
    required this.numeroVoo,
    required this.origem,
    required this.destino,
    required this.partida,
    required this.valor,
    required this.formaPagamento,
    required this.status,
    required this.criadaEm,
    this.canceladaEm,
    this.checkinEm,
  });

  final int id;
  final int vooId;
  final String numeroVoo;
  final String origem;
  final String destino;
  final DateTime partida;
  final double valor;
  final String formaPagamento;
  final String status;
  final DateTime criadaEm;
  final DateTime? canceladaEm;
  final DateTime? checkinEm;

  bool get confirmada => status == 'Confirmada';

  /// Mostra o botão Cancelar: reserva confirmada, sem check-in e antes da
  /// partida. O prazo de 24 h (RN-08) quem confere é a API, que responde 409
  /// com a mensagem para falar com o atendimento.
  bool podeTentarCancelar(DateTime agora) =>
      confirmada && checkinEm == null && partida.isAfter(agora);

  factory Reserva.deJson(Map<String, dynamic> json) => Reserva(
        id: json['id'] as int,
        vooId: json['vooId'] as int,
        numeroVoo: json['numeroVoo'] as String,
        origem: json['origem'] as String,
        destino: json['destino'] as String,
        partida: DateTime.parse(json['partida'] as String),
        valor: (json['valor'] as num).toDouble(),
        formaPagamento: json['formaPagamento'] as String,
        status: json['status'] as String,
        criadaEm: DateTime.parse(json['criadaEm'] as String),
        canceladaEm: _data(json['canceladaEm']),
        checkinEm: _data(json['checkinEm']),
      );

  static DateTime? _data(Object? valor) =>
      valor == null ? null : DateTime.parse(valor as String);
}

/// Formas de pagamento aceitas (contrato, "Valores fixos"; fictícias).
const formasPagamento = ['Pix', 'Cartão de crédito', 'Cartão de débito'];
