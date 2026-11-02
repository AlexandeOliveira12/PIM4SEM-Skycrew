// Configuração do app SkyCrew.
// Sistema acadêmico (PIM IV - UNIP). Todos os dados são fictícios.

/// Endereço da API. No emulador Android, o computador é `10.0.2.2`
/// (contrato, seção "Base URL"). Para trocar sem mexer no código:
/// `flutter run --dart-define=API_URL=https://10.0.2.2:5001/api/v1/`
const String apiUrl = String.fromEnvironment(
  'API_URL',
  defaultValue: 'https://10.0.2.2:5001/api/v1/',
);

/// Hosts locais em que o certificado de desenvolvimento é aceito,
/// só no modo debug (SEG-21).
const Set<String> hostsDesenvolvimento = {'10.0.2.2', 'localhost'};

const String avisoFicticio =
    'Sistema acadêmico (PIM IV - UNIP). Todos os dados são fictícios.';
