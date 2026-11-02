import 'dart:io';

import 'package:cookie_jar/cookie_jar.dart';
import 'package:dio/dio.dart';
import 'package:dio/io.dart';
import 'package:dio_cookie_manager/dio_cookie_manager.dart';
import 'package:flutter/foundation.dart';
import 'package:path_provider/path_provider.dart';

import '../config.dart';
import 'falha_api.dart';

/// Cliente HTTP do app (ADR-0002 e ADR-0003).
///
/// - Os tokens chegam em cookies (`mfa_pendente`, `access_token`,
///   `refresh_token`), nunca em `Authorization: Bearer`.
/// - Os cookies ficam na pasta privada do app (SEG-20).
/// - Recebeu 401: chama `POST auth/refresh` uma vez e repete o pedido. Se o
///   refresh também der 401, avisa [aoPerderSessao] (volta para o login).
class ClienteApi {
  ClienteApi._(this.dio, this._cookies);

  final Dio dio;
  final CookieJar _cookies;

  /// Chamado quando a sessão acabou de vez (refresh recusado).
  VoidCallback? aoPerderSessao;

  Future<bool>? _refreshEmAndamento;

  static Future<ClienteApi> criar() async {
    final pasta = await getApplicationSupportDirectory();
    final cookies = PersistCookieJar(
      storage: FileStorage('${pasta.path}${Platform.pathSeparator}cookies'),
    );
    return ClienteApi.comCookies(cookies);
  }

  /// Usado também pelos testes, com um [CookieJar] em memória.
  factory ClienteApi.comCookies(CookieJar cookies) {
    final dio = Dio(BaseOptions(
      baseUrl: apiUrl,
      connectTimeout: const Duration(seconds: 10),
      receiveTimeout: const Duration(seconds: 20),
      contentType: Headers.jsonContentType,
    ));
    _aceitarCertificadoLocalEmDebug(dio);
    dio.interceptors.add(CookieManager(cookies));

    final cliente = ClienteApi._(dio, cookies);
    dio.interceptors.add(InterceptorsWrapper(onError: cliente._tratarErro));
    return cliente;
  }

  /// SEG-21: o certificado de desenvolvimento do .NET não é confiável no
  /// emulador. Só no modo debug e só nos hosts locais; na versão de entrega
  /// esta função não muda nada.
  static void _aceitarCertificadoLocalEmDebug(Dio dio) {
    if (!kDebugMode) return;
    dio.httpClientAdapter = IOHttpClientAdapter(createHttpClient: () {
      final cliente = HttpClient();
      cliente.badCertificateCallback =
          (cert, host, port) => hostsDesenvolvimento.contains(host);
      return cliente;
    });
  }

  /// Existe um `refresh_token` guardado (sessão anterior)? O cookie só vale
  /// no caminho `/api/v1/auth`, por isso a consulta usa `auth/refresh`.
  Future<bool> temSessaoGuardada() async {
    final lista =
        await _cookies.loadForRequest(Uri.parse(apiUrl).resolve('auth/refresh'));
    return lista.any((c) => c.name == 'refresh_token');
  }

  /// Apaga todos os cookies do app (logout, SEG-23).
  Future<void> limparSessao() => _cookies.deleteAll();

  Future<void> _tratarErro(
    DioException e,
    ErrorInterceptorHandler handler,
  ) async {
    final pedido = e.requestOptions;
    final ehAuth = pedido.path.startsWith('auth/');
    final jaRepetiu = pedido.extra['repetido'] == true;

    if (e.response?.statusCode != 401 || ehAuth || jaRepetiu) {
      return handler.next(e);
    }

    final renovou = await _renovar();
    if (!renovou) {
      aoPerderSessao?.call();
      return handler.next(e);
    }

    try {
      pedido.extra['repetido'] = true;
      final resposta = await dio.fetch<dynamic>(pedido);
      return handler.resolve(resposta);
    } on DioException catch (erro) {
      return handler.next(erro);
    }
  }

  /// Vários pedidos com 401 ao mesmo tempo usam um só refresh.
  Future<bool> _renovar() {
    return _refreshEmAndamento ??= () async {
      try {
        await dio.post<void>('auth/refresh');
        return true;
      } on DioException {
        return false;
      } finally {
        _refreshEmAndamento = null;
      }
    }();
  }

  /// Faz o pedido e troca o [DioException] por [FalhaApi].
  Future<T> chamar<T>(Future<T> Function(Dio dio) pedido) async {
    try {
      return await pedido(dio);
    } on DioException catch (e) {
      throw FalhaApi.deDio(e);
    }
  }
}
