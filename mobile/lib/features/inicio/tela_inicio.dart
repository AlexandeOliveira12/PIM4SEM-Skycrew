import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../../core/widgets/aviso_ficticio.dart';
import '../auth/sessao.dart';
import '../voos/telas/tela_voos.dart';

/// Tela inicial depois do login: abas Voos (item 7) e Minhas reservas
/// (item 10).
class TelaInicio extends StatefulWidget {
  const TelaInicio({super.key});

  @override
  State<TelaInicio> createState() => _TelaInicioState();
}

class _TelaInicioState extends State<TelaInicio> {
  int _aba = 0;

  @override
  Widget build(BuildContext context) {
    final nome = context.select<Sessao, String>((s) => s.usuario?.nome ?? '');

    return Scaffold(
      appBar: AppBar(
        title: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            const Text('SkyCrew'),
            Text('Olá, $nome!', style: Theme.of(context).textTheme.bodySmall),
          ],
        ),
        actions: [
          IconButton(
            tooltip: 'Sair',
            icon: const Icon(Icons.logout),
            onPressed: () => context.read<Sessao>().sair(),
          ),
        ],
      ),
      body: IndexedStack(
        index: _aba,
        children: const [
          TelaVoos(),
          _EmBreve('Suas reservas aparecem aqui.'),
        ],
      ),
      bottomNavigationBar: NavigationBar(
        selectedIndex: _aba,
        onDestinationSelected: (i) => setState(() => _aba = i),
        destinations: const [
          NavigationDestination(
            icon: Icon(Icons.flight_outlined),
            selectedIcon: Icon(Icons.flight),
            label: 'Voos',
          ),
          NavigationDestination(
            icon: Icon(Icons.confirmation_number_outlined),
            selectedIcon: Icon(Icons.confirmation_number),
            label: 'Minhas reservas',
          ),
        ],
      ),
    );
  }
}

class _EmBreve extends StatelessWidget {
  const _EmBreve(this.texto);

  final String texto;

  @override
  Widget build(BuildContext context) {
    return Padding(
      padding: const EdgeInsets.all(24),
      child: Column(
        children: [
          Expanded(child: Center(child: Text(texto))),
          const AvisoFicticio(),
        ],
      ),
    );
  }
}
