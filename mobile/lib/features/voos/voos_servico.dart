import '../../core/api/cliente_api.dart';
import '../../core/formatos.dart';
import 'voo.dart';

/// Rotas de voos (contrato, seção "Voos"). Todas aceitam qualquer usuário
/// logado.
class VoosServico {
  VoosServico(this._api);

  final ClienteApi _api;

  static const tamanhoPagina = 20;

  Future<Pagina<VooResumo>> buscar(FiltroVoos filtro, {int pagina = 1}) async {
    final resposta = await _api.chamar(
      (dio) => dio.get<Map<String, dynamic>>('voos', queryParameters: {
        if (_preenchido(filtro.origem)) 'origem': filtro.origem!.trim(),
        if (_preenchido(filtro.destino)) 'destino': filtro.destino!.trim(),
        if (filtro.data != null) 'data': dataParaApi(filtro.data!),
        'pagina': pagina,
        'tamanho': tamanhoPagina,
      }),
    );
    return Pagina.deJson(resposta.data!, VooResumo.deJson);
  }

  Future<VooDetalhe> detalhe(int id) async {
    final resposta = await _api.chamar(
      (dio) => dio.get<Map<String, dynamic>>('voos/$id'),
    );
    return VooDetalhe.deJson(resposta.data!);
  }

  static bool _preenchido(String? texto) =>
      texto != null && texto.trim().isNotEmpty;
}
