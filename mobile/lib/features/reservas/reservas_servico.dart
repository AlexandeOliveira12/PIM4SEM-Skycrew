import '../../core/api/cliente_api.dart';
import '../voos/voo.dart';
import 'reserva.dart';

/// Rotas de reservas do passageiro (contrato, seção "Reservas").
class ReservasServico {
  ReservasServico(this._api);

  final ClienteApi _api;

  static const tamanhoPagina = 20;

  /// Só as reservas do passageiro logado (a API usa o token).
  Future<Pagina<Reserva>> minhas({int pagina = 1}) async {
    final resposta = await _api.chamar(
      (dio) => dio.get<Map<String, dynamic>>('reservas/minhas',
          queryParameters: {'pagina': pagina, 'tamanho': tamanhoPagina}),
    );
    return Pagina.deJson(resposta.data!, Reserva.deJson);
  }

  /// O passageiro reserva para si: não manda `passageiroId` (a API usa o do
  /// token). 409 quando o voo está lotado, fechado ou já reservado
  /// (RN-04 a RN-06).
  Future<void> reservar(int vooId, String formaPagamento) => _api.chamar(
        (dio) => dio.post<void>('reservas', data: {
          'vooId': vooId,
          'formaPagamento': formaPagamento,
        }),
      );

  /// 409 fora do prazo de 24 h, depois do check-in ou depois da partida
  /// (RN-08), com a mensagem pronta para a tela.
  Future<void> cancelar(int reservaId) =>
      _api.chamar((dio) => dio.post<void>('reservas/$reservaId/cancelar'));
}
