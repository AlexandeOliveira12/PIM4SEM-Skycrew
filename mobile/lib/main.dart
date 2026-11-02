// App do passageiro SkyCrew (PIM IV - UNIP).
// Sistema acadêmico. Todos os dados são fictícios.

import 'package:flutter/material.dart';
import 'package:flutter_localizations/flutter_localizations.dart';
import 'package:provider/provider.dart';

import 'core/api/cliente_api.dart';
import 'features/auth/auth_servico.dart';
import 'features/auth/sessao.dart';
import 'features/auth/telas/tela_cadastro.dart';
import 'features/auth/telas/tela_codigo.dart';
import 'features/auth/telas/tela_login.dart';
import 'features/inicio/tela_inicio.dart';
import 'features/reservas/reservas_servico.dart';
import 'features/voos/voos_servico.dart';

Future<void> main() async {
  WidgetsFlutterBinding.ensureInitialized();
  final api = await ClienteApi.criar();
  final sessao = Sessao(AuthServico(api));
  api.aoPerderSessao = sessao.sessaoPerdida;
  sessao.iniciar();

  runApp(
    MultiProvider(
      providers: [
        Provider<ClienteApi>.value(value: api),
        Provider<VoosServico>(create: (_) => VoosServico(api)),
        Provider<ReservasServico>(create: (_) => ReservasServico(api)),
        ChangeNotifierProvider<Sessao>.value(value: sessao),
      ],
      child: const SkyCrewApp(),
    ),
  );
}

class SkyCrewApp extends StatefulWidget {
  const SkyCrewApp({super.key});

  @override
  State<SkyCrewApp> createState() => _SkyCrewAppState();
}

class _SkyCrewAppState extends State<SkyCrewApp> {
  final _navegador = GlobalKey<NavigatorState>();
  late final Sessao _sessao;

  @override
  void initState() {
    super.initState();
    _sessao = context.read<Sessao>()..addListener(_aoMudarSessao);
  }

  @override
  void dispose() {
    _sessao.removeListener(_aoMudarSessao);
    super.dispose();
  }

  /// Saiu ou perdeu a sessão: fecha as telas abertas por cima (ex: detalhe
  /// do voo) para o login aparecer.
  void _aoMudarSessao() {
    if (_sessao.estado != EstadoSessao.logado) {
      _navegador.currentState?.popUntil((rota) => rota.isFirst);
    }
  }

  @override
  Widget build(BuildContext context) {
    ThemeData tema(Brightness brilho) => ThemeData(
          colorScheme: ColorScheme.fromSeed(
            seedColor: const Color(0xFF1E5AA8),
            brightness: brilho,
          ),
          inputDecorationTheme:
              const InputDecorationTheme(border: OutlineInputBorder()),
        );

    return MaterialApp(
      title: 'SkyCrew',
      navigatorKey: _navegador,
      debugShowCheckedModeBanner: false,
      theme: tema(Brightness.light),
      darkTheme: tema(Brightness.dark),
      locale: const Locale('pt', 'BR'),
      supportedLocales: const [Locale('pt', 'BR')],
      localizationsDelegates: GlobalMaterialLocalizations.delegates,
      home: const PortaoSessao(),
    );
  }
}

/// Mostra a tela certa conforme o estado do login.
class PortaoSessao extends StatelessWidget {
  const PortaoSessao({super.key});

  @override
  Widget build(BuildContext context) {
    final estado = context.select<Sessao, EstadoSessao>((s) => s.estado);
    final tela = switch (estado) {
      EstadoSessao.verificando =>
        const Scaffold(body: Center(child: CircularProgressIndicator())),
      EstadoSessao.deslogado => const TelaLogin(),
      EstadoSessao.aguardandoCodigo ||
      EstadoSessao.confirmandoCadastro =>
        TelaCodigo(key: ValueKey(estado)),
      EstadoSessao.cadastrando => const TelaCadastro(),
      EstadoSessao.logado => const TelaInicio(),
    };

    // Botão "voltar" do Android: no cadastro e no código, volta ao login em
    // vez de fechar o app.
    final voltaAoLogin = estado == EstadoSessao.aguardandoCodigo ||
        estado == EstadoSessao.cadastrando ||
        estado == EstadoSessao.confirmandoCadastro;
    return PopScope(
      canPop: !voltaAoLogin,
      onPopInvokedWithResult: (jaSaiu, _) {
        if (!jaSaiu) context.read<Sessao>().voltarParaLogin();
      },
      child: tela,
    );
  }
}
