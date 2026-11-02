import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../../core/widgets/aviso_ficticio.dart';
import '../auth/sessao.dart';

/// Tela inicial depois do login. Por enquanto só o nome e o botão Sair; a
/// consulta de voos (item 7) e as reservas (item 10) entram aqui.
class TelaInicio extends StatelessWidget {
  const TelaInicio({super.key});

  @override
  Widget build(BuildContext context) {
    final nome = context.select<Sessao, String>((s) => s.usuario?.nome ?? '');
    final tema = Theme.of(context);

    return Scaffold(
      appBar: AppBar(
        title: const Text('SkyCrew'),
        actions: [
          IconButton(
            tooltip: 'Sair',
            icon: const Icon(Icons.logout),
            onPressed: () => context.read<Sessao>().sair(),
          ),
        ],
      ),
      body: SafeArea(
        child: Padding(
          padding: const EdgeInsets.all(24),
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.stretch,
            children: [
              Text('Olá, $nome!', style: tema.textTheme.headlineSmall),
              const SizedBox(height: 8),
              const Text('Em breve: consulta de voos e suas reservas.'),
              const Spacer(),
              const AvisoFicticio(),
            ],
          ),
        ),
      ),
    );
  }
}
