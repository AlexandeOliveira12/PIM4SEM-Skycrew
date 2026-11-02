import 'package:flutter/material.dart';

import '../config.dart';

/// Aviso obrigatório na tela de login e na tela "Sobre" (`CLAUDE.md`,
/// seção "Dados fictícios").
class AvisoFicticio extends StatelessWidget {
  const AvisoFicticio({super.key});

  @override
  Widget build(BuildContext context) {
    final tema = Theme.of(context);
    return Padding(
      padding: const EdgeInsets.symmetric(vertical: 12),
      child: Text(
        avisoFicticio,
        textAlign: TextAlign.center,
        style: tema.textTheme.bodySmall?.copyWith(
          color: tema.colorScheme.onSurfaceVariant,
        ),
      ),
    );
  }
}
