import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../../../core/api/falha_api.dart';
import '../../../core/formatos.dart';
import '../../reservas/reserva.dart';
import '../../reservas/reservas_servico.dart';
import '../voo.dart';
import '../voos_servico.dart';
import 'aviso_direitos.dart';
import 'status_voo.dart';

/// Detalhe e status do voo (item 7): horários, aeronave, preço e lugares.
/// Busca de novo ao abrir e ao puxar para baixo (item 22).
class TelaVooDetalhe extends StatefulWidget {
  const TelaVooDetalhe({super.key, required this.vooId});

  final int vooId;

  @override
  State<TelaVooDetalhe> createState() => _TelaVooDetalheState();
}

class _TelaVooDetalheState extends State<TelaVooDetalhe> {
  VooDetalhe? _voo;
  String? _erro;

  @override
  void initState() {
    super.initState();
    _carregar();
  }

  Future<void> _carregar() async {
    try {
      final voo = await context.read<VoosServico>().detalhe(widget.vooId);
      if (mounted) {
        setState(() {
          _voo = voo;
          _erro = null;
        });
      }
    } on FalhaApi catch (e) {
      if (mounted) setState(() => _erro = e.mensagem);
    }
  }

  @override
  Widget build(BuildContext context) {
    final voo = _voo;
    return Scaffold(
      appBar: AppBar(title: Text(voo?.numero ?? 'Voo')),
      body: RefreshIndicator(
        onRefresh: _carregar,
        child: ListView(
          physics: const AlwaysScrollableScrollPhysics(),
          padding: const EdgeInsets.all(16),
          children: [
            if (_erro != null)
              Padding(
                padding: const EdgeInsets.all(24),
                child: Column(
                  children: [
                    Text(_erro!,
                        textAlign: TextAlign.center,
                        style: TextStyle(
                            color: Theme.of(context).colorScheme.error)),
                    TextButton(
                        onPressed: _carregar,
                        child: const Text('Tentar de novo')),
                  ],
                ),
              )
            else if (voo == null)
              const Padding(
                padding: EdgeInsets.all(48),
                child: Center(child: CircularProgressIndicator()),
              )
            else
              ..._conteudo(context, voo),
          ],
        ),
      ),
    );
  }

  List<Widget> _conteudo(BuildContext context, VooDetalhe voo) {
    final tema = Theme.of(context);
    return [
      Row(
        children: [
          Expanded(
            child: Text('${voo.origem}  →  ${voo.destino}',
                style: tema.textTheme.titleLarge),
          ),
          StatusVoo(voo.status),
        ],
      ),
      const SizedBox(height: 16),
      if (AvisoDireitos.aparece(voo.status)) ...[
        AvisoDireitos(status: voo.status),
        const SizedBox(height: 16),
      ],
      Card.outlined(
        child: Column(
          children: [
            _Linha(Icons.flight_takeoff, 'Partida',
                formatarDataHora(voo.partida)),
            _Linha(Icons.flight_land, 'Chegada', formatarDataHora(voo.chegada)),
            _Linha(Icons.airplanemode_active, 'Aeronave',
                '${voo.prefixoAeronave} (${voo.modeloAeronave})'),
            _Linha(Icons.event_seat_outlined, 'Lugares livres',
                '${voo.lugaresDisponiveis}'),
            _Linha(Icons.payments_outlined, 'Preço',
                '${formatarDinheiro(voo.precoBase)} (valor fictício)'),
          ],
        ),
      ),
      const SizedBox(height: 8),
      Text('Horários de Brasília. Puxe para baixo para atualizar o status.',
          style: tema.textTheme.bodySmall),
      if (voo.culturaDestino != null &&
          voo.culturaDestino!.trim().isNotEmpty) ...[
        const SizedBox(height: 16),
        Card.outlined(
          child: Padding(
            padding: const EdgeInsets.all(16),
            child: Column(
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                Row(
                  children: [
                    const Icon(Icons.museum_outlined),
                    const SizedBox(width: 8),
                    Text('Cultura de ${voo.destino}',
                        style: tema.textTheme.titleMedium),
                  ],
                ),
                const SizedBox(height: 8),
                Text(voo.culturaDestino!),
              ],
            ),
          ),
        ),
      ],
      const SizedBox(height: 24),
      if (voo.aceitaReserva(DateTime.now()))
        FilledButton.icon(
          onPressed: () => _reservar(voo),
          icon: const Icon(Icons.confirmation_number_outlined),
          label: const Text('Reservar'),
        )
      else
        Text(
          'Este voo não aceita reservas agora (lotado, encerrado ou '
          'cancelado).',
          textAlign: TextAlign.center,
          style: tema.textTheme.bodyMedium,
        ),
    ];
  }

  /// Item 10: escolhe a forma de pagamento (fictícia) e confirma.
  Future<void> _reservar(VooDetalhe voo) async {
    final forma = await showModalBottomSheet<String>(
      context: context,
      showDragHandle: true,
      builder: (_) => _EscolherPagamento(voo),
    );
    if (forma == null || !mounted) return;

    final mensageiro = ScaffoldMessenger.of(context);
    try {
      await context.read<ReservasServico>().reservar(voo.id, forma);
      mensageiro.showSnackBar(const SnackBar(
        content: Text('Reserva confirmada! Veja em "Minhas reservas".'),
      ));
      _carregar();
    } on FalhaApi catch (e) {
      mensageiro.showSnackBar(SnackBar(content: Text(e.mensagem)));
    }
  }
}

class _EscolherPagamento extends StatefulWidget {
  const _EscolherPagamento(this.voo);

  final VooDetalhe voo;

  @override
  State<_EscolherPagamento> createState() => _EscolherPagamentoState();
}

class _EscolherPagamentoState extends State<_EscolherPagamento> {
  String _forma = formasPagamento.first;

  @override
  Widget build(BuildContext context) {
    final tema = Theme.of(context);
    final voo = widget.voo;
    return SafeArea(
      child: Padding(
        padding: const EdgeInsets.fromLTRB(24, 0, 24, 24),
        child: Column(
          mainAxisSize: MainAxisSize.min,
          crossAxisAlignment: CrossAxisAlignment.stretch,
          children: [
            Text('Reservar ${voo.numero}', style: tema.textTheme.titleLarge),
            const SizedBox(height: 4),
            Text('${voo.origem} → ${voo.destino}, '
                '${formatarDataHora(voo.partida)}'),
            const SizedBox(height: 16),
            Text('Forma de pagamento (fictícia)',
                style: tema.textTheme.titleSmall),
            RadioGroup<String>(
              groupValue: _forma,
              onChanged: (v) => setState(() => _forma = v!),
              child: Column(
                children: [
                  for (final forma in formasPagamento)
                    RadioListTile<String>(
                      value: forma,
                      title: Text(forma),
                      contentPadding: EdgeInsets.zero,
                    ),
                ],
              ),
            ),
            const SizedBox(height: 8),
            Text('Total: ${formatarDinheiro(voo.precoBase)} (valor fictício)',
                style: tema.textTheme.titleMedium),
            const SizedBox(height: 16),
            FilledButton(
              onPressed: () => Navigator.of(context).pop(_forma),
              child: const Text('Confirmar reserva'),
            ),
          ],
        ),
      ),
    );
  }
}

class _Linha extends StatelessWidget {
  const _Linha(this.icone, this.rotulo, this.valor);

  final IconData icone;
  final String rotulo;
  final String valor;

  @override
  Widget build(BuildContext context) {
    return ListTile(
      leading: Icon(icone),
      title: Text(rotulo),
      subtitle: Text(valor),
      dense: true,
    );
  }
}
