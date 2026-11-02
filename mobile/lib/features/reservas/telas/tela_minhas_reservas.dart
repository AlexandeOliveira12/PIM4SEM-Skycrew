import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../../../core/api/falha_api.dart';
import '../../../core/formatos.dart';
import '../reserva.dart';
import '../reservas_servico.dart';

/// Minhas reservas (item 10): lista do passageiro logado e cancelamento
/// (RN-08). Busca de novo ao abrir a aba e ao puxar para baixo (item 22).
class TelaMinhasReservas extends StatefulWidget {
  const TelaMinhasReservas({super.key});

  @override
  State<TelaMinhasReservas> createState() => _TelaMinhasReservasState();
}

class _TelaMinhasReservasState extends State<TelaMinhasReservas> {
  final List<Reserva> _reservas = [];
  int _pagina = 1;
  bool _temMais = false;
  bool _carregando = false;
  String? _erro;

  @override
  void initState() {
    super.initState();
    _buscar();
  }

  Future<void> _buscar({bool maisUma = false}) async {
    if (_carregando) return;
    setState(() {
      _carregando = true;
      _erro = null;
    });
    try {
      final pagina = maisUma ? _pagina + 1 : 1;
      final resultado =
          await context.read<ReservasServico>().minhas(pagina: pagina);
      if (!mounted) return;
      setState(() {
        if (!maisUma) _reservas.clear();
        _reservas.addAll(resultado.itens);
        _pagina = resultado.pagina;
        _temMais = resultado.temMais;
      });
    } on FalhaApi catch (e) {
      if (mounted) setState(() => _erro = e.mensagem);
    } finally {
      if (mounted) setState(() => _carregando = false);
    }
  }

  Future<void> _cancelar(Reserva reserva) async {
    final confirmou = await showDialog<bool>(
      context: context,
      builder: (contexto) => AlertDialog(
        title: const Text('Cancelar reserva?'),
        content: Text(
          '${reserva.numeroVoo}, ${reserva.origem} → ${reserva.destino}, '
          '${formatarDataHora(reserva.partida)}.\n\n'
          'A reserva cancelada não volta a ficar confirmada: para viajar, '
          'é preciso reservar de novo.',
        ),
        actions: [
          TextButton(
            onPressed: () => Navigator.of(contexto).pop(false),
            child: const Text('Voltar'),
          ),
          FilledButton(
            onPressed: () => Navigator.of(contexto).pop(true),
            child: const Text('Cancelar reserva'),
          ),
        ],
      ),
    );
    if (confirmou != true || !mounted) return;

    final mensageiro = ScaffoldMessenger.of(context);
    try {
      await context.read<ReservasServico>().cancelar(reserva.id);
      mensageiro.showSnackBar(
          const SnackBar(content: Text('Reserva cancelada.')));
      _buscar();
    } on FalhaApi catch (e) {
      // RN-08: menos de 24 h para a partida -> mensagem da API para falar
      // com o atendimento.
      if (!mounted) return;
      showDialog<void>(
        context: context,
        builder: (contexto) => AlertDialog(
          title: const Text('Não foi possível cancelar'),
          content: Text(e.mensagem),
          actions: [
            TextButton(
              onPressed: () => Navigator.of(contexto).pop(),
              child: const Text('Entendi'),
            ),
          ],
        ),
      );
    }
  }

  @override
  Widget build(BuildContext context) {
    final tema = Theme.of(context);
    return RefreshIndicator(
      onRefresh: _buscar,
      child: ListView(
        physics: const AlwaysScrollableScrollPhysics(),
        padding: const EdgeInsets.all(16),
        children: [
          Text(
            'Pelo app, o cancelamento vai até 24 h antes da partida e antes '
            'do check-in. Depois disso, fale com o atendimento.',
            style: tema.textTheme.bodySmall,
          ),
          const SizedBox(height: 12),
          if (_erro != null)
            Column(
              children: [
                Text(_erro!,
                    textAlign: TextAlign.center,
                    style: TextStyle(color: tema.colorScheme.error)),
                TextButton(
                    onPressed: _buscar, child: const Text('Tentar de novo')),
              ],
            ),
          if (_erro == null && !_carregando && _reservas.isEmpty)
            const Padding(
              padding: EdgeInsets.all(32),
              child: Text(
                'Você ainda não tem reservas. Escolha um voo na aba Voos.',
                textAlign: TextAlign.center,
              ),
            ),
          for (final reserva in _reservas)
            _CartaoReserva(reserva, aoCancelar: () => _cancelar(reserva)),
          if (_carregando)
            const Padding(
              padding: EdgeInsets.all(24),
              child: Center(child: CircularProgressIndicator()),
            )
          else if (_temMais)
            TextButton(
              onPressed: () => _buscar(maisUma: true),
              child: const Text('Carregar mais reservas'),
            ),
        ],
      ),
    );
  }
}

class _CartaoReserva extends StatelessWidget {
  const _CartaoReserva(this.reserva, {required this.aoCancelar});

  final Reserva reserva;
  final VoidCallback aoCancelar;

  @override
  Widget build(BuildContext context) {
    final tema = Theme.of(context);
    final cores = tema.colorScheme;
    final confirmada = reserva.confirmada;

    return Card(
      margin: const EdgeInsets.only(bottom: 12),
      child: Padding(
        padding: const EdgeInsets.all(16),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Row(
              children: [
                Text(reserva.numeroVoo, style: tema.textTheme.titleMedium),
                const Spacer(),
                Chip(
                  label: Text(reserva.status),
                  visualDensity: VisualDensity.compact,
                  backgroundColor: confirmada
                      ? cores.secondaryContainer
                      : cores.errorContainer,
                  labelStyle: TextStyle(
                    color: confirmada
                        ? cores.onSecondaryContainer
                        : cores.onErrorContainer,
                  ),
                  side: BorderSide.none,
                ),
              ],
            ),
            Text('${reserva.origem}  →  ${reserva.destino}',
                style: tema.textTheme.titleSmall),
            const SizedBox(height: 4),
            Text('Partida: ${formatarDataHora(reserva.partida)}',
                style: tema.textTheme.bodySmall),
            Text(
              '${formatarDinheiro(reserva.valor)} (valor fictício) · '
              '${reserva.formaPagamento}',
              style: tema.textTheme.bodySmall,
            ),
            if (reserva.canceladaEm != null)
              Text('Cancelada em ${formatarDataHora(reserva.canceladaEm!)}',
                  style: tema.textTheme.bodySmall),
            if (reserva.podeTentarCancelar(DateTime.now()))
              Align(
                alignment: Alignment.centerRight,
                child: TextButton.icon(
                  onPressed: aoCancelar,
                  icon: const Icon(Icons.close),
                  label: const Text('Cancelar'),
                  style: TextButton.styleFrom(foregroundColor: cores.error),
                ),
              ),
          ],
        ),
      ),
    );
  }
}
