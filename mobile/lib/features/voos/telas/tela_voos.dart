import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../../../core/api/falha_api.dart';
import '../../../core/formatos.dart';
import '../voo.dart';
import '../voos_servico.dart';
import 'status_voo.dart';
import 'tela_voo_detalhe.dart';

/// Consulta de voos (item 7): filtros opcionais de origem, destino e data.
/// Busca de novo ao abrir e ao puxar a lista para baixo (item 22).
class TelaVoos extends StatefulWidget {
  const TelaVoos({super.key});

  @override
  State<TelaVoos> createState() => _TelaVoosState();
}

class _TelaVoosState extends State<TelaVoos> {
  final _origem = TextEditingController();
  final _destino = TextEditingController();
  DateTime? _data;

  final List<VooResumo> _voos = [];
  int _pagina = 1;
  bool _temMais = false;
  bool _carregando = false;
  String? _erro;

  @override
  void initState() {
    super.initState();
    _buscar();
  }

  @override
  void dispose() {
    _origem.dispose();
    _destino.dispose();
    super.dispose();
  }

  FiltroVoos get _filtro => FiltroVoos(
        origem: _origem.text,
        destino: _destino.text,
        data: _data,
      );

  /// Primeira página (ou recarregar). [maisUma] busca a próxima página.
  Future<void> _buscar({bool maisUma = false}) async {
    if (_carregando) return;
    setState(() {
      _carregando = true;
      _erro = null;
    });
    try {
      final pagina = maisUma ? _pagina + 1 : 1;
      final resultado =
          await context.read<VoosServico>().buscar(_filtro, pagina: pagina);
      if (!mounted) return;
      setState(() {
        if (!maisUma) _voos.clear();
        _voos.addAll(resultado.itens);
        _pagina = resultado.pagina;
        _temMais = resultado.temMais;
      });
    } on FalhaApi catch (e) {
      if (mounted) setState(() => _erro = e.mensagem);
    } finally {
      if (mounted) setState(() => _carregando = false);
    }
  }

  Future<void> _escolherData() async {
    final hoje = DateTime.now();
    final escolhida = await showDatePicker(
      context: context,
      initialDate: _data ?? hoje,
      firstDate: hoje.subtract(const Duration(days: 365)),
      lastDate: hoje.add(const Duration(days: 365)),
      helpText: 'Data da partida',
    );
    if (escolhida != null) {
      setState(() => _data = escolhida);
      _buscar();
    }
  }

  void _limparFiltros() {
    _origem.clear();
    _destino.clear();
    setState(() => _data = null);
    _buscar();
  }

  @override
  Widget build(BuildContext context) {
    return RefreshIndicator(
      onRefresh: _buscar,
      child: ListView(
        physics: const AlwaysScrollableScrollPhysics(),
        padding: const EdgeInsets.all(16),
        children: [
          _filtros(context),
          const SizedBox(height: 16),
          if (_erro != null) _MensagemErro(_erro!, aoTentar: _buscar),
          if (_erro == null && !_carregando && _voos.isEmpty)
            const Padding(
              padding: EdgeInsets.all(32),
              child: Text('Nenhum voo encontrado.', textAlign: TextAlign.center),
            ),
          for (final voo in _voos)
            _CartaoVoo(
              voo,
              aoTocar: () => Navigator.of(context).push(MaterialPageRoute<void>(
                builder: (_) => TelaVooDetalhe(vooId: voo.id),
              )),
            ),
          if (_carregando)
            const Padding(
              padding: EdgeInsets.all(24),
              child: Center(child: CircularProgressIndicator()),
            )
          else if (_temMais)
            TextButton(
              onPressed: () => _buscar(maisUma: true),
              child: const Text('Carregar mais voos'),
            ),
        ],
      ),
    );
  }

  Widget _filtros(BuildContext context) {
    return Card.outlined(
      child: Padding(
        padding: const EdgeInsets.all(12),
        child: Column(
          children: [
            Row(
              children: [
                Expanded(
                  child: TextField(
                    controller: _origem,
                    textCapitalization: TextCapitalization.words,
                    textInputAction: TextInputAction.next,
                    decoration: const InputDecoration(
                      labelText: 'Origem',
                      isDense: true,
                    ),
                  ),
                ),
                const SizedBox(width: 8),
                Expanded(
                  child: TextField(
                    controller: _destino,
                    textCapitalization: TextCapitalization.words,
                    textInputAction: TextInputAction.search,
                    onSubmitted: (_) => _buscar(),
                    decoration: const InputDecoration(
                      labelText: 'Destino',
                      isDense: true,
                    ),
                  ),
                ),
              ],
            ),
            const SizedBox(height: 8),
            Row(
              children: [
                Expanded(
                  child: OutlinedButton.icon(
                    onPressed: _escolherData,
                    icon: const Icon(Icons.calendar_today, size: 18),
                    label: Text(_data == null
                        ? 'Qualquer data'
                        : formatarData(_data!)),
                  ),
                ),
                const SizedBox(width: 8),
                IconButton(
                  tooltip: 'Limpar filtros',
                  onPressed: _carregando ? null : _limparFiltros,
                  icon: const Icon(Icons.filter_alt_off_outlined),
                ),
                FilledButton.icon(
                  onPressed: _carregando ? null : _buscar,
                  icon: const Icon(Icons.search),
                  label: const Text('Buscar'),
                ),
              ],
            ),
          ],
        ),
      ),
    );
  }
}

class _CartaoVoo extends StatelessWidget {
  const _CartaoVoo(this.voo, {required this.aoTocar});

  final VooResumo voo;
  final VoidCallback aoTocar;

  @override
  Widget build(BuildContext context) {
    final tema = Theme.of(context);
    return Card(
      margin: const EdgeInsets.only(bottom: 12),
      child: InkWell(
        borderRadius: BorderRadius.circular(12),
        onTap: aoTocar,
        child: Padding(
          padding: const EdgeInsets.all(16),
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              Row(
                children: [
                  Text(voo.numero, style: tema.textTheme.titleMedium),
                  const Spacer(),
                  StatusVoo(voo.status),
                ],
              ),
              const SizedBox(height: 8),
              Text('${voo.origem}  →  ${voo.destino}',
                  style: tema.textTheme.titleSmall),
              const SizedBox(height: 4),
              Text(
                '${formatarDataHora(voo.partida)} - ${formatarHora(voo.chegada)}'
                '  ·  ${voo.lugaresDisponiveis} '
                '${voo.lugaresDisponiveis == 1 ? 'lugar livre' : 'lugares livres'}',
                style: tema.textTheme.bodySmall,
              ),
            ],
          ),
        ),
      ),
    );
  }
}

class _MensagemErro extends StatelessWidget {
  const _MensagemErro(this.texto, {required this.aoTentar});

  final String texto;
  final VoidCallback aoTentar;

  @override
  Widget build(BuildContext context) {
    return Column(
      children: [
        Text(texto,
            textAlign: TextAlign.center,
            style: TextStyle(color: Theme.of(context).colorScheme.error)),
        TextButton(onPressed: aoTentar, child: const Text('Tentar de novo')),
      ],
    );
  }
}
