/// Página de resultados (contrato, "Paginação").
class Pagina<T> {
  const Pagina({
    required this.itens,
    required this.pagina,
    required this.tamanho,
    required this.total,
  });

  final List<T> itens;
  final int pagina;
  final int tamanho;
  final int total;

  bool get temMais => pagina * tamanho < total;

  factory Pagina.deJson(
    Map<String, dynamic> json,
    T Function(Map<String, dynamic>) item,
  ) =>
      Pagina(
        itens: (json['itens'] as List)
            .map((e) => item(e as Map<String, dynamic>))
            .toList(),
        pagina: json['pagina'] as int,
        tamanho: json['tamanho'] as int,
        total: json['total'] as int,
      );
}

/// Voo na lista de `GET /voos`.
class VooResumo {
  const VooResumo({
    required this.id,
    required this.numero,
    required this.origem,
    required this.destino,
    required this.partida,
    required this.chegada,
    required this.status,
    required this.lugaresDisponiveis,
  });

  final int id;
  final String numero;
  final String origem;
  final String destino;
  final DateTime partida;
  final DateTime chegada;
  final String status;
  final int lugaresDisponiveis;

  factory VooResumo.deJson(Map<String, dynamic> json) => VooResumo(
        id: json['id'] as int,
        numero: json['numero'] as String,
        origem: json['origem'] as String,
        destino: json['destino'] as String,
        partida: DateTime.parse(json['partida'] as String),
        chegada: DateTime.parse(json['chegada'] as String),
        status: json['status'] as String,
        lugaresDisponiveis: json['lugaresDisponiveis'] as int,
      );
}

/// Voo completo de `GET /voos/{id}`, com rota e aeronave.
class VooDetalhe {
  const VooDetalhe({
    required this.id,
    required this.numero,
    required this.origem,
    required this.destino,
    required this.precoBase,
    required this.prefixoAeronave,
    required this.modeloAeronave,
    required this.partida,
    required this.chegada,
    required this.status,
    required this.lugaresDisponiveis,
    this.culturaDestino,
  });

  final int id;
  final String numero;
  final String origem;
  final String destino;
  final double precoBase;

  /// Texto curto sobre a cultura da cidade de destino (item 17, RN-19).
  /// Escrito pelo Administrativo no Web; nulo enquanto ninguém escreveu.
  final String? culturaDestino;
  final String prefixoAeronave;
  final String modeloAeronave;
  final DateTime partida;
  final DateTime chegada;
  final String status;
  final int lugaresDisponiveis;

  /// RN-04 e RN-05: só dá para reservar voo `Programado` ou `Atrasado`,
  /// com partida no futuro e lugar livre. A API confere de novo.
  bool aceitaReserva(DateTime agora) =>
      (status == 'Programado' || status == 'Atrasado') &&
      partida.isAfter(agora) &&
      lugaresDisponiveis > 0;

  factory VooDetalhe.deJson(Map<String, dynamic> json) {
    final rota = json['rota'] as Map<String, dynamic>;
    final aeronave = json['aeronave'] as Map<String, dynamic>;
    return VooDetalhe(
      id: json['id'] as int,
      numero: json['numero'] as String,
      origem: rota['cidadeOrigem'] as String,
      destino: rota['cidadeDestino'] as String,
      precoBase: (rota['precoBase'] as num).toDouble(),
      prefixoAeronave: aeronave['prefixo'] as String,
      modeloAeronave: aeronave['modelo'] as String,
      partida: DateTime.parse(json['partida'] as String),
      chegada: DateTime.parse(json['chegada'] as String),
      status: json['status'] as String,
      lugaresDisponiveis: json['lugaresDisponiveis'] as int,
      culturaDestino: json['culturaDestino'] as String?,
    );
  }
}

/// Filtros opcionais da busca (`?origem=&destino=&data=`).
class FiltroVoos {
  const FiltroVoos({this.origem, this.destino, this.data});

  final String? origem;
  final String? destino;
  final DateTime? data;
}
