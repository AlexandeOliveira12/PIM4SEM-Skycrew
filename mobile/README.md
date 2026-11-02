# SkyCrew - app do passageiro (Flutter)

Sistema acadêmico (PIM IV - UNIP). Todos os dados são fictícios.

Contexto, convenções e decisões: `CLAUDE.md` e `GUIA-VINICIUS.md` (nesta pasta).

## Como rodar

1. Subir a API: `docker compose up -d` em `../devops/docker` (`../mobile/GUIA-VINICIUS.md`, seção 9).
2. Abrir o emulador Android (Android Studio > Device Manager).
3. Nesta pasta: `flutter run`.

O app usa `https://10.0.2.2:5001/api/v1/` (a API do computador vista pelo
emulador). Para outro endereço:
`flutter run --dart-define=API_URL=https://10.0.2.2:5001/api/v1/`.

Contas de teste: `../database/CLAUDE.md` (passageiros, ex:
`ana.teste@skycrew.example`). O código do login chega no Mailpit:
`http://localhost:8025`.

## Verificar antes de enviar

```bash
flutter analyze
flutter test
```

## Pastas

- `lib/core/`: cliente da API (cookies e refresh), configuração e widgets comuns.
- `lib/features/<módulo>/`: `auth` (login e código), `inicio` e, depois, `voos` e `reservas`.
