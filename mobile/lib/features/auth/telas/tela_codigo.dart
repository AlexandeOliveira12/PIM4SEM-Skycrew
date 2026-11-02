import 'package:flutter/material.dart';
import 'package:flutter/services.dart';
import 'package:provider/provider.dart';

import '../../../core/api/falha_api.dart';
import '../../../core/widgets/aviso_ficticio.dart';
import '../sessao.dart';

/// Login, passo 2: código de 8 caracteres enviado por e-mail (ADR-0003).
/// Letras maiúsculas e números, por isso o teclado é de texto.
class TelaCodigo extends StatefulWidget {
  const TelaCodigo({super.key});

  @override
  State<TelaCodigo> createState() => _TelaCodigoState();
}

class _TelaCodigoState extends State<TelaCodigo> {
  final _codigo = TextEditingController();
  bool _enviando = false;
  String? _erro;
  String? _info;

  @override
  void dispose() {
    _codigo.dispose();
    super.dispose();
  }

  Future<void> _confirmar() async {
    final codigo = _codigo.text.trim();
    if (codigo.length != 8) {
      setState(() => _erro = 'O código tem 8 caracteres.');
      return;
    }
    await _executar(() => context.read<Sessao>().confirmarCodigo(codigo));
  }

  Future<void> _reenviar() async {
    await _executar(() async {
      await context.read<Sessao>().reenviarCodigo();
      if (mounted) setState(() => _info = 'Enviamos um código novo.');
    });
  }

  Future<void> _executar(Future<void> Function() acao) async {
    setState(() {
      _enviando = true;
      _erro = null;
      _info = null;
    });
    try {
      await acao();
    } on FalhaApi catch (e) {
      if (mounted) setState(() => _erro = e.mensagem);
    } finally {
      if (mounted) setState(() => _enviando = false);
    }
  }

  @override
  Widget build(BuildContext context) {
    final tema = Theme.of(context);
    final sessao = context.read<Sessao>();
    final cadastro = sessao.estado == EstadoSessao.confirmandoCadastro;

    return Scaffold(
      appBar: AppBar(
        title: Text(cadastro ? 'Confirmar cadastro' : 'Código de acesso'),
        leading: IconButton(
          tooltip: 'Voltar',
          icon: const Icon(Icons.arrow_back),
          onPressed: _enviando
              ? null
              : () => context.read<Sessao>().voltarParaLogin(),
        ),
      ),
      body: SafeArea(
        child: SingleChildScrollView(
          padding: const EdgeInsets.all(24),
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.stretch,
            children: [
              if (cadastro && sessao.mensagemCadastro != null) ...[
                Text(sessao.mensagemCadastro!, style: tema.textTheme.bodyLarge),
                const SizedBox(height: 8),
                Text('E-mail: ${sessao.emailCadastro}',
                    style: tema.textTheme.bodyMedium),
                const SizedBox(height: 8),
                Text('Digite o código de 8 caracteres para ativar a conta. '
                    'Ele vale por 10 minutos.'),
              ] else
                Text(
                  'Enviamos um código de 8 caracteres para o seu e-mail. '
                  'Ele vale por 10 minutos.',
                  style: tema.textTheme.bodyLarge,
                ),
              const SizedBox(height: 24),
              if (_erro != null)
                Padding(
                  padding: const EdgeInsets.only(bottom: 12),
                  child: Text(_erro!,
                      style: TextStyle(color: tema.colorScheme.error)),
                ),
              if (_info != null)
                Padding(
                  padding: const EdgeInsets.only(bottom: 12),
                  child: Text(_info!),
                ),
              TextField(
                controller: _codigo,
                autofocus: true,
                maxLength: 8,
                keyboardType: TextInputType.text,
                textCapitalization: TextCapitalization.characters,
                autocorrect: false,
                enableSuggestions: false,
                textAlign: TextAlign.center,
                style: tema.textTheme.headlineSmall?.copyWith(letterSpacing: 6),
                inputFormatters: [
                  FilteringTextInputFormatter.allow(RegExp('[A-Za-z0-9]')),
                  _Maiusculas(),
                ],
                decoration: const InputDecoration(
                  labelText: 'Código',
                  counterText: '',
                ),
                onSubmitted: (_) => _enviando ? null : _confirmar(),
              ),
              const SizedBox(height: 24),
              FilledButton(
                onPressed: _enviando ? null : _confirmar,
                child: _enviando
                    ? const SizedBox.square(
                        dimension: 20,
                        child: CircularProgressIndicator(strokeWidth: 2),
                      )
                    : const Text('Confirmar'),
              ),
              const SizedBox(height: 8),
              TextButton(
                onPressed: _enviando ? null : _reenviar,
                child: const Text('Reenviar código'),
              ),
              const SizedBox(height: 24),
              const AvisoFicticio(),
            ],
          ),
        ),
      ),
    );
  }
}

class _Maiusculas extends TextInputFormatter {
  @override
  TextEditingValue formatEditUpdate(
    TextEditingValue oldValue,
    TextEditingValue newValue,
  ) =>
      newValue.copyWith(text: newValue.text.toUpperCase());
}
