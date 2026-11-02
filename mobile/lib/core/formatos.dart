// Formatos de data e dinheiro para as telas.
// Sistema acadêmico (PIM IV - UNIP). Todos os dados são fictícios.

/// A API manda as datas em UTC (contrato, "Regras gerais"); a tela mostra
/// o horário de Brasília (UTC-3, sem horário de verão desde 2019).
DateTime horaBrasilia(DateTime utc) =>
    utc.toUtc().subtract(const Duration(hours: 3));

String _dois(int n) => n.toString().padLeft(2, '0');

/// Ex: `05/11/2026`.
String formatarData(DateTime data) =>
    '${_dois(data.day)}/${_dois(data.month)}/${data.year}';

/// Ex: `13:00`, no horário de Brasília.
String formatarHora(DateTime utc) {
  final b = horaBrasilia(utc);
  return '${_dois(b.hour)}:${_dois(b.minute)}';
}

/// Ex: `05/11/2026 13:00`, no horário de Brasília.
String formatarDataHora(DateTime utc) =>
    '${formatarData(horaBrasilia(utc))} ${formatarHora(utc)}';

/// Ex: `2026-11-05`, para os filtros `?data=` da API.
String dataParaApi(DateTime data) =>
    '${data.year}-${_dois(data.month)}-${_dois(data.day)}';

/// Ex: `R$ 1.299,90`.
String formatarDinheiro(num valor) {
  final partes = valor.toStringAsFixed(2).split('.');
  final inteiro = partes[0].replaceAllMapped(
    RegExp(r'(\d)(?=(\d{3})+$)'),
    (m) => '${m[1]}.',
  );
  return 'R\$ $inteiro,${partes[1]}';
}
