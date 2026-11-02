// Testes das correções de segurança do OWASP (MASVS-PLATFORM-3 e
// PRIVACY-3). Todos os dados são fictícios.

import 'package:cookie_jar/cookie_jar.dart';
import 'package:flutter/material.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:provider/provider.dart';
import 'package:skycrew_mobile/core/api/cliente_api.dart';
import 'package:skycrew_mobile/core/config.dart';
import 'package:skycrew_mobile/features/auth/auth_servico.dart';
import 'package:skycrew_mobile/features/auth/sessao.dart';
import 'package:skycrew_mobile/features/auth/telas/tela_login.dart';
import 'package:skycrew_mobile/features/sobre/tela_sobre.dart';

Widget loginComSessao() => ChangeNotifierProvider<Sessao>.value(
      value: Sessao(AuthServico(ClienteApi.comCookies(CookieJar()))),
      child: const MaterialApp(home: TelaLogin()),
    );

void main() {
  testWidgets('e-mail do login sem correção automática (PLATFORM-3)',
      (tester) async {
    await tester.pumpWidget(loginComSessao());

    final email = tester.widget<TextField>(find.byType(TextField).first);
    final senha = tester.widget<TextField>(find.byType(TextField).last);
    expect(email.autocorrect, isFalse);
    expect(senha.obscureText, isTrue);
  });

  testWidgets('login leva para Sobre e privacidade', (tester) async {
    await tester.pumpWidget(loginComSessao());

    await tester.ensureVisible(find.text('Sobre e privacidade'));
    await tester.tap(find.text('Sobre e privacidade'));
    await tester.pumpAndSettle();

    expect(find.byType(TelaSobre), findsOneWidget);
  });

  testWidgets('Sobre mostra o aviso fictício e o de privacidade (PRIVACY-3)',
      (tester) async {
    await tester.pumpWidget(const MaterialApp(home: TelaSobre()));

    expect(find.text(avisoFicticio), findsOneWidget);
    expect(find.text('O que não coletamos'), findsOneWidget);
    expect(find.textContaining('Raça, etnia, religião'), findsOneWidget);

    await tester.scrollUntilVisible(find.text('Seus direitos (LGPD)'), 200);
    expect(find.textContaining('13.709/2018'), findsOneWidget);
  });
}
