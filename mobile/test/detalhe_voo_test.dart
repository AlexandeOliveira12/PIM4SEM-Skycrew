// Testes do detalhe do voo: aviso de direitos (item 16, RN-18) e cultura do
// destino (item 17, RN-19). Todos os dados são fictícios.

import 'package:cookie_jar/cookie_jar.dart';
import 'package:flutter/material.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:provider/provider.dart';
import 'package:skycrew_mobile/core/api/cliente_api.dart';
import 'package:skycrew_mobile/features/reservas/reservas_servico.dart';
import 'package:skycrew_mobile/features/voos/telas/tela_voo_detalhe.dart';
import 'package:skycrew_mobile/features/voos/voos_servico.dart';

import 'voos_test.dart' show vooJson;
import 'widget_test.dart' show ApiFalsa;

Future<void> abrirDetalhe(WidgetTester tester, Map<String, Object?> voo) async {
  final api = ClienteApi.comCookies(CookieJar());
  api.dio.httpClientAdapter = ApiFalsa({
    'voos/1': [(200, voo, [])],
  });
  await tester.pumpWidget(MultiProvider(
    providers: [
      Provider(create: (_) => VoosServico(api)),
      Provider(create: (_) => ReservasServico(api)),
    ],
    child: const MaterialApp(home: TelaVooDetalhe(vooId: 1)),
  ));
  await tester.pumpAndSettle();
}

void main() {
  testWidgets('voo programado não mostra aviso de direitos', (tester) async {
    await abrirDetalhe(tester, vooJson);

    expect(find.text('SKY-1001'), findsOneWidget);
    expect(find.textContaining('seus direitos'), findsNothing);
  });

  testWidgets('voo atrasado mostra os direitos da ANAC 400 (RN-18)',
      (tester) async {
    await abrirDetalhe(tester, {...vooJson, 'status': 'Atrasado'});

    expect(find.text('Voo atrasado: seus direitos'), findsOneWidget);
    expect(find.textContaining('A partir de 2 horas: alimentação'),
        findsOneWidget);
    expect(find.textContaining('Resolução ANAC nº 400/2016'), findsOneWidget);
  });

  testWidgets('voo cancelado mostra reacomodação ou reembolso', (tester) async {
    await abrirDetalhe(tester, {...vooJson, 'status': 'Cancelado'});

    expect(find.text('Voo cancelado: seus direitos'), findsOneWidget);
    expect(find.textContaining('reacomodação em outro voo, reembolso'),
        findsOneWidget);
    // Voo cancelado não aceita reserva (RN-04).
    expect(find.text('Reservar'), findsNothing);
  });

  testWidgets('cultura do destino aparece quando a API manda (RN-19)',
      (tester) async {
    await abrirDetalhe(tester, {
      ...vooJson,
      'culturaDestino': 'Texto de teste sobre a cultura da cidade.',
    });

    expect(find.text('Cultura de Curitiba'), findsOneWidget);
    expect(find.text('Texto de teste sobre a cultura da cidade.'),
        findsOneWidget);
  });

  testWidgets('sem texto de cultura, a seção não aparece', (tester) async {
    await abrirDetalhe(tester, vooJson);

    expect(find.textContaining('Cultura de'), findsNothing);
  });
}
