import '../../core/api/cliente_api.dart';

/// Usuário logado, como a API devolve em `POST auth/mfa`.
class UsuarioLogado {
  const UsuarioLogado({required this.nome, required this.perfil});

  final String nome;
  final String perfil;

  bool get ehPassageiro => perfil == 'Passageiro';

  factory UsuarioLogado.deJson(Map<String, dynamic> json) => UsuarioLogado(
        nome: json['nome'] as String,
        perfil: json['perfil'] as String,
      );
}

/// Rotas de autenticação (contrato, seção "Autenticação").
class AuthServico {
  AuthServico(this._api);

  final ClienteApi _api;

  /// Passo 1: e-mail e senha. A API guarda o cookie `mfa_pendente` e manda
  /// o código para o e-mail.
  Future<void> entrar(String email, String senha) => _api.chamar(
        (dio) => dio.post<void>('auth/login', data: {
          'email': email,
          'senha': senha,
        }),
      );

  /// Passo 2: código de 8 caracteres. A API devolve os cookies da sessão.
  Future<UsuarioLogado> confirmarCodigo(String codigo) async {
    final resposta = await _api.chamar(
      (dio) => dio.post<Map<String, dynamic>>('auth/mfa', data: {
        'codigo': codigo,
      }),
    );
    return UsuarioLogado.deJson(resposta.data!);
  }

  Future<void> reenviarCodigo() =>
      _api.chamar((dio) => dio.post<void>('auth/codigo/reenviar'));

  /// Volta a sessão guardada ao abrir o app. Se o `access_token` venceu, o
  /// [ClienteApi] faz o refresh sozinho.
  Future<UsuarioLogado> usuarioAtual() async {
    final resposta = await _api.chamar(
      (dio) => dio.get<Map<String, dynamic>>('passageiros/me'),
    );
    final dados = resposta.data!;
    final nomeSocial = dados['nomeSocial'] as String?;
    return UsuarioLogado(
      // RN-20: o nome social, quando houver, é o nome mostrado.
      nome: (nomeSocial != null && nomeSocial.trim().isNotEmpty)
          ? nomeSocial
          : dados['nome'] as String,
      perfil: 'Passageiro',
    );
  }

  /// Sai na API (cancela o refresh token) e apaga os cookies do app, mesmo
  /// sem internet (SEG-23).
  Future<void> sair() async {
    try {
      await _api.chamar((dio) => dio.post<void>('auth/logout'));
    } catch (_) {
      // Sem conexão: os cookies são apagados do mesmo jeito.
    } finally {
      await _api.limparSessao();
    }
  }

  Future<bool> temSessaoGuardada() => _api.temSessaoGuardada();
}
