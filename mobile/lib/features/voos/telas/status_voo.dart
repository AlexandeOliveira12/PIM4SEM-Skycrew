import 'package:flutter/material.dart';

/// Etiqueta colorida com o status do voo (contrato, "Valores fixos").
class StatusVoo extends StatelessWidget {
  const StatusVoo(this.status, {super.key});

  final String status;

  @override
  Widget build(BuildContext context) {
    final cores = Theme.of(context).colorScheme;
    final (fundo, texto, icone) = switch (status) {
      'Atrasado' => (cores.tertiaryContainer, cores.onTertiaryContainer,
          Icons.schedule),
      'Cancelado' => (cores.errorContainer, cores.onErrorContainer,
          Icons.cancel_outlined),
      'Embarque' => (cores.primaryContainer, cores.onPrimaryContainer,
          Icons.airline_seat_recline_normal),
      'Concluído' => (cores.surfaceContainerHighest, cores.onSurfaceVariant,
          Icons.check_circle_outline),
      _ => (cores.secondaryContainer, cores.onSecondaryContainer,
          Icons.flight),
    };
    return Container(
      padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 4),
      decoration: BoxDecoration(
        color: fundo,
        borderRadius: BorderRadius.circular(16),
      ),
      child: Row(
        mainAxisSize: MainAxisSize.min,
        children: [
          Icon(icone, size: 16, color: texto),
          const SizedBox(width: 4),
          Text(status,
              style: TextStyle(color: texto, fontWeight: FontWeight.w600)),
        ],
      ),
    );
  }
}
