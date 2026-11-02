// App do passageiro SkyCrew (PIM IV - UNIP).
// Sistema acadêmico. Todos os dados são fictícios.

import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import 'core/api/cliente_api.dart';
import 'features/auth/auth_servico.dart';
import 'features/auth/sessao.dart';
import 'features/auth/telas/tela_codigo.dart';
import 'features/auth/telas/tela_login.dart';
import 'features/inicio/tela_inicio.dart';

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
        ChangeNotifierProvider<Sessao>.value(value: sessao),
      ],
      child: const SkyCrewApp(),
    ),
  );
}

class SkyCrewApp extends StatelessWidget {
  const SkyCrewApp({super.key});

  @override
  Widget build(BuildContext context) {
    return MaterialApp(
      title: 'SkyCrew',
      debugShowCheckedModeBanner: false,
      theme: ThemeData(
        colorScheme: ColorScheme.fromSeed(seedColor: const Color(0xFF1E5AA8)),
        inputDecorationTheme:
            const InputDecorationTheme(border: OutlineInputBorder()),
      ),
      darkTheme: ThemeData(
        colorScheme: ColorScheme.fromSeed(
          seedColor: const Color(0xFF1E5AA8),
          brightness: Brightness.dark,
        ),
        inputDecorationTheme:
            const InputDecorationTheme(border: OutlineInputBorder()),
      ),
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
    return switch (estado) {
      EstadoSessao.verificando =>
        const Scaffold(body: Center(child: CircularProgressIndicator())),
      EstadoSessao.deslogado => const TelaLogin(),
      EstadoSessao.aguardandoCodigo => const TelaCodigo(),
      EstadoSessao.logado => const TelaInicio(),
    };
  }
}
