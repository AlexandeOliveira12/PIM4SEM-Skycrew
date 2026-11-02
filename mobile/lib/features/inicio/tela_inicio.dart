import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../auth/sessao.dart';
import '../reservas/telas/tela_minhas_reservas.dart';
import '../sobre/tela_sobre.dart';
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

  /// Muda a cada vez que a aba de reservas é aberta, para ela buscar de
  /// novo (item 22: recarregar ao abrir a tela).
  int _aberturaReservas = 0;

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
            tooltip: 'Sobre e privacidade',
            icon: const Icon(Icons.info_outline),
            onPressed: () => Navigator.of(context).push(
              MaterialPageRoute<void>(builder: (_) => const TelaSobre()),
            ),
          ),
          IconButton(
            tooltip: 'Sair',
            icon: const Icon(Icons.logout),
            onPressed: () => context.read<Sessao>().sair(),
          ),
        ],
      ),
      body: IndexedStack(
        index: _aba,
        children: [
          const TelaVoos(),
          TelaMinhasReservas(key: ValueKey(_aberturaReservas)),
        ],
      ),
      bottomNavigationBar: NavigationBar(
        selectedIndex: _aba,
        onDestinationSelected: (i) => setState(() {
          if (i == 1 && _aba != 1) _aberturaReservas++;
          _aba = i;
        }),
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
