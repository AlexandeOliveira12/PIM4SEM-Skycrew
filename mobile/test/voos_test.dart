// Testes da consulta de voos (item 7). Todos os dados são fictícios.

import 'package:cookie_jar/cookie_jar.dart';
import 'package:dio/dio.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:skycrew_mobile/core/api/cliente_api.dart';
import 'package:skycrew_mobile/core/formatos.dart';
import 'package:skycrew_mobile/features/voos/voo.dart';
import 'package:skycrew_mobile/features/voos/voos_servico.dart';

import 'widget_test.dart' show ApiFalsa;

const vooJson = {
  'id': 1,
  'numero': 'SKY-1001',
  'rota': {
    'id': 1,
    'cidadeOrigem': 'São Paulo',
    'destinoId': 1,
    'cidadeDestino': 'Curitiba',
    'precoBase': 299.90,
    'ativo': true,
  },
  'aeronave': {
    'id': 1,
    'prefixo': 'PR-SK01',
    'modelo': 'Modelo Teste 100',
    'capacidade': 150,
  },
  'partida': '2026-11-05T16:00:00Z',
  'chegada': '2026-11-05T17:10:00Z',
  'status': 'Programado',
  'lugaresDisponiveis': 149,
  'culturaDestino': null,
};

void main() {
  group('Formatos', () {
    test('horário de Brasília (UTC-3)', () {
      final partida = DateTime.parse('2026-11-05T16:00:00Z');
      expect(formatarDataHora(partida), '05/11/2026 13:00');
      // Voo que chega depois da meia-noite UTC ainda é o dia anterior em Brasília.
      expect(formatarDataHora(DateTime.parse('2026-11-03T02:00:00Z')),
          '02/11/2026 23:00');
    });

    test('dinheiro em reais', () {
      expect(formatarDinheiro(299.9), r'R$ 299,90');
      expect(formatarDinheiro(48000), r'R$ 48.000,00');
    });

    test('data para a API', () {
      expect(dataParaApi(DateTime(2026, 11, 5)), '2026-11-05');
    });
  });

  group('VoosServico', () {
    test('lista com página e filtros', () async {
      final falsa = ApiFalsa({
        'voos': [
          (200, {
            'itens': [
              {
                'id': 3,
                'numero': 'SKY-1003',
                'origem': 'São Paulo',
                'destino': 'Salvador',
                'partida': '2026-11-02T22:00:00Z',
                'chegada': '2026-11-03T00:30:00Z',
                'status': 'Atrasado',
                'lugaresDisponiveis': 1,
              }
            ],
            'pagina': 1,
            'tamanho': 20,
            'total': 21,
          }, []),
        ],
      });
      final api = ClienteApi.comCookies(CookieJar());
      api.dio.httpClientAdapter = falsa;
      Map<String, dynamic>? parametros;
      api.dio.interceptors.insert(
        0,
        InterceptorsWrapper(onRequest: (o, h) {
          parametros = o.queryParameters;
          h.next(o);
        }),
      );

      final pagina = await VoosServico(api).buscar(
        FiltroVoos(origem: ' São Paulo ', destino: '', data: DateTime(2026, 11, 2)),
      );

      expect(pagina.itens.single.numero, 'SKY-1003');
      expect(pagina.itens.single.status, 'Atrasado');
      expect(pagina.temMais, isTrue);
      expect(parametros, {
        'origem': 'São Paulo',
        'data': '2026-11-02',
        'pagina': 1,
        'tamanho': 20,
      });
    });

    test('detalhe com rota e aeronave', () async {
      final falsa = ApiFalsa({
        'voos/1': [(200, vooJson, [])],
      });
      final api = ClienteApi.comCookies(CookieJar());
      api.dio.httpClientAdapter = falsa;

      final voo = await VoosServico(api).detalhe(1);

      expect(voo.origem, 'São Paulo');
      expect(voo.destino, 'Curitiba');
      expect(voo.prefixoAeronave, 'PR-SK01');
      expect(voo.precoBase, 299.90);
    });
  });

  group('RN-04 e RN-05', () {
    final voo = VooDetalhe.deJson(vooJson);
    final antes = DateTime.parse('2026-11-01T00:00:00Z');

    test('voo programado no futuro com lugar aceita reserva', () {
      expect(voo.aceitaReserva(antes), isTrue);
    });

    test('depois da partida não aceita', () {
      expect(voo.aceitaReserva(DateTime.parse('2026-11-06T00:00:00Z')), isFalse);
    });

    test('cancelado ou lotado não aceita', () {
      final cancelado = VooDetalhe.deJson({...vooJson, 'status': 'Cancelado'});
      final lotado = VooDetalhe.deJson({...vooJson, 'lugaresDisponiveis': 0});
      expect(cancelado.aceitaReserva(antes), isFalse);
      expect(lotado.aceitaReserva(antes), isFalse);
    });
  });
}
