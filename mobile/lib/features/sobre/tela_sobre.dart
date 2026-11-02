import 'package:flutter/material.dart';

import '../../core/widgets/aviso_ficticio.dart';

/// Tela "Sobre" (pedida no `mobile/CLAUDE.md`) com o aviso de dados fictícios
/// e o aviso de privacidade (OWASP MASVS-PRIVACY-3; LGPD, R01).
class TelaSobre extends StatelessWidget {
  const TelaSobre({super.key});

  static const secoes = <(String, List<String>)>[
    (
      'Quais dados usamos',
      [
        'Nome completo e, se você quiser, nome social.',
        'CPF e e-mail, para identificar a sua conta.',
        'Senha: a SkyCrew guarda só um resumo cifrado, nunca a senha.',
        'Suas reservas: voo, valor e forma de pagamento (sem dados de cartão).',
      ],
    ),
    (
      'Para que usamos',
      [
        'Entrar na conta, com o código de acesso enviado por e-mail.',
        'Fazer, mostrar e cancelar as suas reservas.',
      ],
    ),
    (
      'O que não coletamos',
      [
        'Raça, etnia, religião ou origem.',
        'Localização, contatos, fotos ou dados do aparelho.',
        'Nenhum rastreador ou ferramenta de anúncios.',
      ],
    ),
    (
      'Onde os dados ficam',
      [
        'No servidor da SkyCrew, com acesso por HTTPS.',
        'No celular fica só a sessão, numa pasta privada do app. Ela é '
            'apagada quando você toca em Sair.',
      ],
    ),
    (
      'Seus direitos (LGPD)',
      [
        'Pedir acesso, correção ou exclusão dos seus dados pelo atendimento '
            'da SkyCrew (Lei nº 13.709/2018, art. 18).',
      ],
    ),
  ];

  @override
  Widget build(BuildContext context) {
    final tema = Theme.of(context);
    return Scaffold(
      appBar: AppBar(title: const Text('Sobre e privacidade')),
      body: SafeArea(
        child: ListView(
          padding: const EdgeInsets.all(24),
          children: [
            Text('SkyCrew', style: tema.textTheme.headlineSmall),
            const SizedBox(height: 4),
            const Text('App do passageiro: consulta de voos e reservas.'),
            const AvisoFicticio(),
            const SizedBox(height: 8),
            for (final (titulo, itens) in secoes) ...[
              Text(titulo, style: tema.textTheme.titleMedium),
              const SizedBox(height: 4),
              for (final item in itens)
                Padding(
                  padding: const EdgeInsets.only(bottom: 4),
                  child: Text('•  $item'),
                ),
              const SizedBox(height: 12),
            ],
          ],
        ),
      ),
    );
  }
}
