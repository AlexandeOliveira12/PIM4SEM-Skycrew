import 'package:flutter/material.dart';

/// Aviso de direitos do passageiro (item 16, RN-18), com base na Resolução
/// ANAC nº 400/2016 (lei real, R03). O texto é fixo no app; o que muda é
/// quando ele aparece: só com o voo `Atrasado` ou `Cancelado`.
class AvisoDireitos extends StatelessWidget {
  const AvisoDireitos({super.key, required this.status});

  final String status;

  static bool aparece(String status) =>
      status == 'Atrasado' || status == 'Cancelado';

  static const direitosAtraso = [
    'A partir de 1 hora de atraso: facilidades de comunicação (ex: internet '
        'e ligações).',
    'A partir de 2 horas: alimentação.',
    'A partir de 4 horas: hospedagem (se precisar passar a noite) e traslado.',
    'Atraso de mais de 4 horas: você escolhe entre reacomodação em outro voo, '
        'reembolso ou outra forma de transporte.',
  ];

  static const direitosCancelamento = [
    'Você escolhe entre reacomodação em outro voo, reembolso ou outra forma '
        'de transporte.',
    'Enquanto espera: comunicação (a partir de 1 hora), alimentação (a partir '
        'de 2 horas) e hospedagem com traslado (a partir de 4 horas, se '
        'precisar passar a noite).',
  ];

  @override
  Widget build(BuildContext context) {
    if (!aparece(status)) return const SizedBox.shrink();

    final tema = Theme.of(context);
    final cores = tema.colorScheme;
    final cancelado = status == 'Cancelado';
    final itens = cancelado ? direitosCancelamento : direitosAtraso;

    return Card(
      color: cores.tertiaryContainer,
      child: Padding(
        padding: const EdgeInsets.all(16),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Row(
              children: [
                Icon(Icons.gavel, color: cores.onTertiaryContainer),
                const SizedBox(width: 8),
                Expanded(
                  child: Text(
                    cancelado
                        ? 'Voo cancelado: seus direitos'
                        : 'Voo atrasado: seus direitos',
                    style: tema.textTheme.titleMedium
                        ?.copyWith(color: cores.onTertiaryContainer),
                  ),
                ),
              ],
            ),
            const SizedBox(height: 8),
            for (final item in itens)
              Padding(
                padding: const EdgeInsets.only(bottom: 4),
                child: Text('•  $item',
                    style: TextStyle(color: cores.onTertiaryContainer)),
              ),
            const SizedBox(height: 4),
            Text(
              'Fonte: Resolução ANAC nº 400/2016. Para pedir, fale com o '
              'atendimento da SkyCrew.',
              style: tema.textTheme.bodySmall
                  ?.copyWith(color: cores.onTertiaryContainer),
            ),
          ],
        ),
      ),
    );
  }
}
