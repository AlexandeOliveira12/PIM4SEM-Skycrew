import 'package:flutter/foundation.dart';

import '../../core/api/falha_api.dart';
import 'auth_servico.dart';

enum EstadoSessao { verificando, deslogado, aguardandoCodigo, logado }

/// Estado do login do app, compartilhado pelo `provider`.
class Sessao extends ChangeNotifier {
  Sessao(this._auth);

  final AuthServico _auth;

  EstadoSessao estado = EstadoSessao.verificando;
  UsuarioLogado? usuario;

  /// Aviso para mostrar na tela de login (ex: sessão expirada).
  String? aviso;

  static const avisoSomentePassageiro =
      'Este app é para passageiros. Funcionários usam o sistema Web.';
  static const avisoSessaoExpirada = 'Sua sessão expirou. Entre de novo.';

  /// Ao abrir o app: tenta voltar a sessão guardada.
  Future<void> iniciar() async {
    if (await _auth.temSessaoGuardada()) {
      try {
        usuario = await _auth.usuarioAtual();
        _mudar(EstadoSessao.logado);
        return;
      } on FalhaApi {
        // Sem conexão ou sessão inválida: pede o login de novo.
      }
    }
    _mudar(EstadoSessao.deslogado);
  }

  /// Passo 1. Lança [FalhaApi] com a mensagem da API (ex: 401 genérico).
  Future<void> entrar(String email, String senha) async {
    aviso = null;
    await _auth.entrar(email, senha);
    _mudar(EstadoSessao.aguardandoCodigo);
  }

  /// Passo 2. Conta de funcionário é desconectada: o acesso dela é pelo Web.
  Future<void> confirmarCodigo(String codigo) async {
    final logado = await _auth.confirmarCodigo(codigo);
    if (!logado.ehPassageiro) {
      await _auth.sair();
      aviso = avisoSomentePassageiro;
      _mudar(EstadoSessao.deslogado);
      return;
    }
    usuario = logado;
    _mudar(EstadoSessao.logado);
  }

  Future<void> reenviarCodigo() => _auth.reenviarCodigo();

  void voltarParaLogin() => _mudar(EstadoSessao.deslogado);

  Future<void> sair() async {
    await _auth.sair();
    usuario = null;
    _mudar(EstadoSessao.deslogado);
  }

  /// Chamado pelo cliente da API quando o refresh foi recusado.
  void sessaoPerdida() {
    if (estado != EstadoSessao.logado) return;
    usuario = null;
    aviso = avisoSessaoExpirada;
    _mudar(EstadoSessao.deslogado);
  }

  void _mudar(EstadoSessao novo) {
    estado = novo;
    notifyListeners();
  }
}
