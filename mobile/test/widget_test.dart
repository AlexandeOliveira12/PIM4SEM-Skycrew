// Testes do login do app SkyCrew. Todos os dados são fictícios.

import 'dart:convert';
import 'dart:typed_data';

import 'package:cookie_jar/cookie_jar.dart';
import 'package:dio/dio.dart';
import 'package:flutter/material.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:provider/provider.dart';
import 'package:skycrew_mobile/core/api/cliente_api.dart';
import 'package:skycrew_mobile/core/api/falha_api.dart';
import 'package:skycrew_mobile/core/config.dart';
import 'package:skycrew_mobile/features/auth/auth_servico.dart';
import 'package:skycrew_mobile/features/auth/sessao.dart';
import 'package:skycrew_mobile/features/auth/telas/tela_login.dart';
import 'package:skycrew_mobile/main.dart';

/// API falsa: responde cada rota com o que o teste mandar.
class ApiFalsa implements HttpClientAdapter {
  ApiFalsa(this.respostas);

  final Map<String, List<(int, Object?, List<String>)>> respostas;
  final List<String> chamadas = [];

  @override
  Future<ResponseBody> fetch(
    RequestOptions options,
    Stream<Uint8List>? requestStream,
    Future<void>? cancelFuture,
  ) async {
    final rota = options.uri.path.replaceFirst('/api/v1/', '');
    chamadas.add(rota);
    final fila = respostas[rota]!;
    final (status, corpo, cookies) =
        fila.length > 1 ? fila.removeAt(0) : fila.first;
    return ResponseBody.fromString(
      corpo == null ? '' : jsonEncode(corpo),
      status,
      headers: {
        Headers.contentTypeHeader: [Headers.jsonContentType],
        if (cookies.isNotEmpty) 'set-cookie': cookies,
      },
    );
  }

  @override
  void close({bool force = false}) {}
}

ClienteApi clienteCom(ApiFalsa falsa) {
  final api = ClienteApi.comCookies(CookieJar());
  api.dio.httpClientAdapter = falsa;
  return api;
}

const naoAutorizado = {'mensagem': 'Não autorizado.'};

void main() {
  group('FalhaApi', () {
    test('usa a mensagem da API', () {
      final erro = DioException(
        requestOptions: RequestOptions(path: 'auth/login'),
        response: Response(
          requestOptions: RequestOptions(path: 'auth/login'),
          statusCode: 401,
          data: {'mensagem': 'Credenciais inválidas.'},
        ),
      );
      final falha = FalhaApi.deDio(erro);
      expect(falha.mensagem, 'Credenciais inválidas.');
      expect(falha.status, 401);
    });

    test('sem resposta = sem conexão', () {
      final erro = DioException(
        requestOptions: RequestOptions(path: 'auth/login'),
        type: DioExceptionType.connectionError,
      );
      expect(FalhaApi.deDio(erro).mensagem, FalhaApi.semConexao);
    });
  });

  group('ClienteApi', () {
    test('401 faz um refresh e repete o pedido', () async {
      final falsa = ApiFalsa({
        'passageiros/me': [
          (401, naoAutorizado, []),
          (200, {'id': 1, 'nome': 'Ana Teste Souza', 'nomeSocial': null}, []),
        ],
        'auth/refresh': [(204, null, [])],
      });
      final auth = AuthServico(clienteCom(falsa));

      final usuario = await auth.usuarioAtual();

      expect(usuario.nome, 'Ana Teste Souza');
      expect(falsa.chamadas, ['passageiros/me', 'auth/refresh', 'passageiros/me']);
    });

    test('refresh recusado avisa que a sessão acabou', () async {
      final falsa = ApiFalsa({
        'passageiros/me': [(401, naoAutorizado, [])],
        'auth/refresh': [(401, naoAutorizado, [])],
      });
      final api = clienteCom(falsa);
      var perdeu = false;
      api.aoPerderSessao = () => perdeu = true;

      await expectLater(
        AuthServico(api).usuarioAtual(),
        throwsA(isA<FalhaApi>()),
      );
      expect(perdeu, isTrue);
      expect(falsa.chamadas, ['passageiros/me', 'auth/refresh']);
    });

    test('401 no login não chama refresh', () async {
      final falsa = ApiFalsa({
        'auth/login': [(401, {'mensagem': 'Credenciais inválidas.'}, [])],
      });

      await expectLater(
        AuthServico(clienteCom(falsa))
            .entrar('ana.teste@skycrew.example', 'senha-ficticia'),
        throwsA(isA<FalhaApi>()),
      );
      expect(falsa.chamadas, ['auth/login']);
    });

    test('nome social vem primeiro (RN-20)', () async {
      final falsa = ApiFalsa({
        'passageiros/me': [
          (200, {'id': 2, 'nome': 'Beatriz Teste Lima', 'nomeSocial': 'Bia Teste'}, []),
        ],
      });
      final usuario = await AuthServico(clienteCom(falsa)).usuarioAtual();
      expect(usuario.nome, 'Bia Teste');
    });
  });

  group('Sessao', () {
    test('login completo de passageiro', () async {
      final falsa = ApiFalsa({
        'auth/login': [(200, {'etapa': 'mfa'}, [])],
        'auth/mfa': [
          (200, {'id': 7, 'nome': 'Ana Teste Souza', 'perfil': 'Passageiro'}, []),
        ],
      });
      final sessao = Sessao(AuthServico(clienteCom(falsa)));

      await sessao.entrar('ana.teste@skycrew.example', 'senha-ficticia');
      expect(sessao.estado, EstadoSessao.aguardandoCodigo);

      await sessao.confirmarCodigo('K7XM4QPR');
      expect(sessao.estado, EstadoSessao.logado);
      expect(sessao.usuario!.nome, 'Ana Teste Souza');
    });

    test('funcionário é desconectado com aviso', () async {
      final falsa = ApiFalsa({
        'auth/login': [(200, {'etapa': 'mfa'}, [])],
        'auth/mfa': [
          (200, {'id': 1, 'nome': 'Carlos Teste Lima', 'perfil': 'Administrador'}, []),
        ],
        'auth/logout': [(204, null, [])],
      });
      final sessao = Sessao(AuthServico(clienteCom(falsa)));

      await sessao.entrar('admin.teste@skycrew.example', 'senha-ficticia');
      await sessao.confirmarCodigo('K7XM4QPR');

      expect(sessao.estado, EstadoSessao.deslogado);
      expect(sessao.aviso, Sessao.avisoSomentePassageiro);
      expect(falsa.chamadas, contains('auth/logout'));
    });

    test('sem cookie guardado abre no login', () async {
      final sessao = Sessao(AuthServico(clienteCom(ApiFalsa({}))));
      await sessao.iniciar();
      expect(sessao.estado, EstadoSessao.deslogado);
    });
  });

  group('Telas', () {
    Widget comSessao(Sessao sessao, Widget filho) =>
        ChangeNotifierProvider<Sessao>.value(
          value: sessao,
          child: MaterialApp(home: filho),
        );

    testWidgets('login mostra o aviso de dados fictícios', (tester) async {
      final sessao = Sessao(AuthServico(clienteCom(ApiFalsa({}))));
      await tester.pumpWidget(comSessao(sessao, const TelaLogin()));

      expect(find.text(avisoFicticio), findsOneWidget);
      expect(find.text('Entrar'), findsOneWidget);
    });

    testWidgets('login valida os campos vazios', (tester) async {
      final sessao = Sessao(AuthServico(clienteCom(ApiFalsa({}))));
      await tester.pumpWidget(comSessao(sessao, const TelaLogin()));

      await tester.tap(find.text('Entrar'));
      await tester.pump();

      expect(find.text('Informe o e-mail.'), findsOneWidget);
      expect(find.text('Informe a senha.'), findsOneWidget);
    });

    testWidgets('erro da API aparece na tela', (tester) async {
      final falsa = ApiFalsa({
        'auth/login': [(401, {'mensagem': 'Credenciais inválidas.'}, [])],
      });
      final sessao = Sessao(AuthServico(clienteCom(falsa)));
      await tester.pumpWidget(comSessao(sessao, const PortaoSessao()));
      sessao.voltarParaLogin();
      await tester.pump();

      await tester.enterText(
          find.byType(TextFormField).first, 'ana.teste@skycrew.example');
      await tester.enterText(find.byType(TextFormField).last, 'senha-ficticia');
      await tester.tap(find.text('Entrar'));
      await tester.pumpAndSettle();

      expect(find.text('Credenciais inválidas.'), findsOneWidget);
    });
  });
}
