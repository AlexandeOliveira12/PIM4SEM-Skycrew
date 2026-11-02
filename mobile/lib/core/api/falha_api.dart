import 'package:dio/dio.dart';

/// Erro da API pronto para mostrar na tela.
/// A API sempre responde `{ "mensagem": "..." }` em português
/// (contrato, seção "Formato de erros").
class FalhaApi implements Exception {
  const FalhaApi(this.mensagem, {this.status});

  final String mensagem;
  final int? status;

  static const semConexao =
      'Não foi possível falar com o servidor. Confira a internet e tente de novo.';
  static const generica = 'Erro inesperado. Tente novamente mais tarde.';

  factory FalhaApi.deDio(DioException e) {
    final resposta = e.response;
    if (resposta == null) {
      return const FalhaApi(semConexao);
    }
    final dados = resposta.data;
    if (dados is Map && dados['mensagem'] is String) {
      return FalhaApi(dados['mensagem'] as String, status: resposta.statusCode);
    }
    return FalhaApi(generica, status: resposta.statusCode);
  }

  @override
  String toString() => mensagem;
}
