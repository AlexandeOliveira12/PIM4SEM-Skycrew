import 'package:flutter/material.dart';
import 'package:flutter/services.dart';
import 'package:provider/provider.dart';

import '../../../core/api/falha_api.dart';
import '../../../core/widgets/aviso_ficticio.dart';
import '../sessao.dart';

/// Cadastro de passageiro (item 8). A conta só é ativada depois do código
/// enviado por e-mail (segundo fator). Nome social opcional (RN-20) e
/// nenhum campo de raça, etnia ou religião (RN-21).
class TelaCadastro extends StatefulWidget {
  const TelaCadastro({super.key});

  /// Regra de senha do ADR-0002 (a API confere de novo).
  static const senhaMinimo = 14;
  static const senhaMaximo = 64;

  @override
  State<TelaCadastro> createState() => _TelaCadastroState();
}

class _TelaCadastroState extends State<TelaCadastro> {
  final _formulario = GlobalKey<FormState>();
  final _nome = TextEditingController();
  final _nomeSocial = TextEditingController();
  final _cpf = TextEditingController();
  final _email = TextEditingController();
  final _senha = TextEditingController();
  final _confirmacao = TextEditingController();
  bool _enviando = false;
  bool _senhaVisivel = false;
  String? _erro;

  @override
  void dispose() {
    for (final c in [_nome, _nomeSocial, _cpf, _email, _senha, _confirmacao]) {
      c.dispose();
    }
    super.dispose();
  }

  Future<void> _cadastrar() async {
    if (!_formulario.currentState!.validate()) return;
    setState(() {
      _enviando = true;
      _erro = null;
    });
    try {
      await context.read<Sessao>().cadastrar(
            nome: _nome.text.trim(),
            nomeSocial: _nomeSocial.text.trim(),
            cpf: FormatoCpf.numeros(_cpf.text),
            email: _email.text.trim(),
            senha: _senha.text,
          );
    } on FalhaApi catch (e) {
      if (mounted) setState(() => _erro = e.mensagem);
    } finally {
      if (mounted) setState(() => _enviando = false);
    }
  }

  @override
  Widget build(BuildContext context) {
    final tema = Theme.of(context);
    const espaco = SizedBox(height: 12);

    return Scaffold(
      appBar: AppBar(
        title: const Text('Criar conta'),
        leading: IconButton(
          tooltip: 'Voltar',
          icon: const Icon(Icons.arrow_back),
          onPressed:
              _enviando ? null : () => context.read<Sessao>().voltarParaLogin(),
        ),
      ),
      body: SafeArea(
        child: SingleChildScrollView(
          padding: const EdgeInsets.all(24),
          child: Form(
            key: _formulario,
            child: Column(
              crossAxisAlignment: CrossAxisAlignment.stretch,
              children: [
                Text(
                  'Depois do cadastro, enviamos um código para o seu e-mail '
                  'para ativar a conta.',
                  style: tema.textTheme.bodyMedium,
                ),
                const SizedBox(height: 20),
                if (_erro != null)
                  Padding(
                    padding: const EdgeInsets.only(bottom: 12),
                    child: Text(_erro!,
                        style: TextStyle(color: tema.colorScheme.error)),
                  ),
                TextFormField(
                  controller: _nome,
                  textCapitalization: TextCapitalization.words,
                  textInputAction: TextInputAction.next,
                  maxLength: 150,
                  decoration: const InputDecoration(
                    labelText: 'Nome completo',
                    helperText: 'Como está no documento de identificação.',
                    counterText: '',
                  ),
                  validator: (v) =>
                      (v == null || v.trim().isEmpty) ? 'Informe o nome.' : null,
                ),
                espaco,
                TextFormField(
                  controller: _nomeSocial,
                  textCapitalization: TextCapitalization.words,
                  textInputAction: TextInputAction.next,
                  maxLength: 150,
                  decoration: const InputDecoration(
                    labelText: 'Nome social (opcional)',
                    helperText: 'Se preencher, é o nome que o app mostra.',
                    counterText: '',
                  ),
                ),
                espaco,
                TextFormField(
                  controller: _cpf,
                  keyboardType: TextInputType.number,
                  textInputAction: TextInputAction.next,
                  inputFormatters: [FormatoCpf()],
                  decoration: const InputDecoration(
                    labelText: 'CPF',
                    hintText: '000.000.000-00',
                  ),
                  validator: (v) => FormatoCpf.numeros(v ?? '').length == 11
                      ? null
                      : 'O CPF tem 11 números.',
                ),
                espaco,
                TextFormField(
                  controller: _email,
                  keyboardType: TextInputType.emailAddress,
                  autocorrect: false,
                  textInputAction: TextInputAction.next,
                  decoration: const InputDecoration(labelText: 'E-mail'),
                  validator: (v) {
                    final texto = v?.trim() ?? '';
                    if (texto.isEmpty) return 'Informe o e-mail.';
                    if (!RegExp(r'^[^@\s]+@[^@\s]+\.[^@\s]+$').hasMatch(texto)) {
                      return 'E-mail inválido.';
                    }
                    return null;
                  },
                ),
                espaco,
                TextFormField(
                  controller: _senha,
                  obscureText: !_senhaVisivel,
                  textInputAction: TextInputAction.next,
                  maxLength: TelaCadastro.senhaMaximo,
                  decoration: InputDecoration(
                    labelText: 'Senha',
                    helperText: 'De 14 a 64 caracteres (pode ser uma frase).',
                    suffixIcon: IconButton(
                      tooltip:
                          _senhaVisivel ? 'Esconder senha' : 'Mostrar senha',
                      icon: Icon(_senhaVisivel
                          ? Icons.visibility_off
                          : Icons.visibility),
                      onPressed: () =>
                          setState(() => _senhaVisivel = !_senhaVisivel),
                    ),
                  ),
                  validator: (v) {
                    final tamanho = v?.length ?? 0;
                    if (tamanho < TelaCadastro.senhaMinimo ||
                        tamanho > TelaCadastro.senhaMaximo) {
                      return 'A senha precisa ter de 14 a 64 caracteres.';
                    }
                    return null;
                  },
                ),
                espaco,
                TextFormField(
                  controller: _confirmacao,
                  obscureText: !_senhaVisivel,
                  textInputAction: TextInputAction.done,
                  onFieldSubmitted: (_) => _enviando ? null : _cadastrar(),
                  decoration: const InputDecoration(labelText: 'Repita a senha'),
                  validator: (v) =>
                      v == _senha.text ? null : 'As senhas não são iguais.',
                ),
                const SizedBox(height: 24),
                FilledButton(
                  onPressed: _enviando ? null : _cadastrar,
                  child: _enviando
                      ? const SizedBox.square(
                          dimension: 20,
                          child: CircularProgressIndicator(strokeWidth: 2),
                        )
                      : const Text('Criar conta'),
                ),
                const SizedBox(height: 16),
                const AvisoFicticio(),
              ],
            ),
          ),
        ),
      ),
    );
  }
}

/// Máscara do CPF: `000.000.000-00`. A API aceita com ou sem pontos e
/// confere só o formato e a repetição (RN-13).
class FormatoCpf extends TextInputFormatter {
  static String numeros(String texto) => texto.replaceAll(RegExp(r'\D'), '');

  static String formatar(String texto) {
    final n = numeros(texto);
    final digitos = n.length > 11 ? n.substring(0, 11) : n;
    final saida = StringBuffer();
    for (var i = 0; i < digitos.length; i++) {
      if (i == 3 || i == 6) saida.write('.');
      if (i == 9) saida.write('-');
      saida.write(digitos[i]);
    }
    return saida.toString();
  }

  @override
  TextEditingValue formatEditUpdate(
    TextEditingValue oldValue,
    TextEditingValue newValue,
  ) {
    final texto = formatar(newValue.text);
    return TextEditingValue(
      text: texto,
      selection: TextSelection.collapsed(offset: texto.length),
    );
  }
}
