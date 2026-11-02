// Testes da reserva pelo app (item 10). Todos os dados são fictícios.

import 'package:cookie_jar/cookie_jar.dart';
import 'package:dio/dio.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:skycrew_mobile/core/api/cliente_api.dart';
import 'package:skycrew_mobile/core/api/falha_api.dart';
import 'package:skycrew_mobile/features/reservas/reserva.dart';
import 'package:skycrew_mobile/features/reservas/reservas_servico.dart';

import 'widget_test.dart' show ApiFalsa;

const reservaJson = {
  'id': 1,
  'vooId': 1,
  'numeroVoo': 'SKY-1001',
  'origem': 'São Paulo',
  'destino': 'Curitiba',
  'partida': '2026-11-05T16:00:00Z',
  'passageiroId': 1,
  'nomePassageiro': 'Ana Teste Souza',
  'valor': 299.90,
  'formaPagamento': 'Pix',
  'status': 'Confirmada',
  'criadaEm': '2026-10-31T16:00:00Z',
  'canceladaEm': null,
  'checkinEm': null,
};

(ClienteApi, List<Object?>) clienteComCorpos(ApiFalsa falsa) {
  final api = ClienteApi.comCookies(CookieJar());
  api.dio.httpClientAdapter = falsa;
  final corpos = <Object?>[];
  api.dio.interceptors.insert(
    0,
    InterceptorsWrapper(onRequest: (o, h) {
      corpos.add(o.data);
      h.next(o);
    }),
  );
  return (api, corpos);
}

void main() {
  test('minhas reservas', () async {
    final (api, _) = clienteComCorpos(ApiFalsa({
      'reservas/minhas': [
        (200, {'itens': [reservaJson], 'pagina': 1, 'tamanho': 20, 'total': 1}, []),
      ],
    }));

    final pagina = await ReservasServico(api).minhas();

    final reserva = pagina.itens.single;
    expect(reserva.numeroVoo, 'SKY-1001');
    expect(reserva.valor, 299.90);
    expect(reserva.confirmada, isTrue);
    expect(pagina.temMais, isFalse);
  });

  test('reservar não manda passageiroId', () async {
    final falsa = ApiFalsa({
      'reservas': [(201, reservaJson, [])],
    });
    final (api, corpos) = clienteComCorpos(falsa);

    await ReservasServico(api).reservar(2, 'Pix');

    expect(corpos.single, {'vooId': 2, 'formaPagamento': 'Pix'});
  });

  test('409 da API vira mensagem para a tela (RN-06)', () async {
    final (api, _) = clienteComCorpos(ApiFalsa({
      'reservas': [(409, {'mensagem': 'Você já tem reserva neste voo.'}, [])],
    }));

    await expectLater(
      ReservasServico(api).reservar(1, 'Pix'),
      throwsA(isA<FalhaApi>()
          .having((f) => f.mensagem, 'mensagem', 'Você já tem reserva neste voo.')
          .having((f) => f.status, 'status', 409)),
    );
  });

  test('cancelar fora do prazo mostra a mensagem da API (RN-08)', () async {
    const mensagem =
        'Cancelamento pelo app só até 24 h antes da partida. Fale com o atendimento.';
    final (api, _) = clienteComCorpos(ApiFalsa({
      'reservas/6/cancelar': [(409, {'mensagem': mensagem}, [])],
    }));

    await expectLater(
      ReservasServico(api).cancelar(6),
      throwsA(isA<FalhaApi>().having((f) => f.mensagem, 'mensagem', mensagem)),
    );
  });

  group('botão Cancelar', () {
    final reserva = Reserva.deJson(reservaJson);
    final antes = DateTime.parse('2026-11-01T00:00:00Z');

    test('aparece na reserva confirmada antes da partida', () {
      expect(reserva.podeTentarCancelar(antes), isTrue);
    });

    test('some depois da partida, no check-in ou se já cancelada', () {
      final depois = DateTime.parse('2026-11-06T00:00:00Z');
      final comCheckin =
          Reserva.deJson({...reservaJson, 'checkinEm': '2026-11-04T10:00:00Z'});
      final cancelada = Reserva.deJson({...reservaJson, 'status': 'Cancelada'});

      expect(reserva.podeTentarCancelar(depois), isFalse);
      expect(comCheckin.podeTentarCancelar(antes), isFalse);
      expect(cancelada.podeTentarCancelar(antes), isFalse);
    });
  });
}
