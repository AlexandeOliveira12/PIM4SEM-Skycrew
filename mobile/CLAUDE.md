# Mobile - SkyCrew (Flutter/Dart)

**Responsável:** Vinícius (3ª pessoa)
**Stack:** Flutter / Dart

## Contexto

Ver `../CLAUDE.md` para o contexto geral do projeto e `../docs/05-requisitos-mobile.md`
para os requisitos detalhados desta frente.

**Começando agora?** Ler `GUIA-VINICIUS.md` (nesta pasta): mapa de onde está
cada coisa, situação atual, decisões em aberto, ordem das tarefas e datas.

## Escopo desta pasta

- Login
- Cadastro de passageiro (validado por segundo fator)
- Consulta de voo, status do voo
- Horário de partida/chegada, dados das viagens
- Consulta/reserva
- Check-in digital e cartão de embarque digital
- Aviso de direitos do passageiro (voo atrasado ou cancelado) e cultura do
  destino nos detalhes do voo
- Integração com a API (ver `../docs/api-contract.md`)
- Sincronização de dados

## Dependências

- O `../docs/api-contract.md` foi fechado e revisado em 12/10/2026. A API
  ficou pronta e foi validada com o banco em 29/10/2026: dá para usar a API
  real (ver `GUIA-VINICIUS.md`, seção 9) ou um mock baseado no contrato
  (decisão do Vinícius, `GUIA-VINICIUS.md`, seção 6).
- No emulador Android, a API local fica em `https://10.0.2.2:5001` (ver
  "Base URL" no contrato).

## Segurança e dados fictícios

- Verificações desta frente: `../docs/10-seguranca.md`, SEG-20 a SEG-25.
- Aviso na tela de login e na tela "Sobre": "Sistema acadêmico (PIM IV -
  UNIP). Todos os dados são fictícios."
- Mock da API só com dados fictícios (regra do `../CLAUDE.md`, ex:
  `ana.teste@skycrew.example`, voo `SKY-1001`).

## Convenções

Decididas pelo Vinícius (3ª pessoa) em 02/11/2026 (pendências 1 e 5).

- **Cliente HTTP e cookies:** `dio` + `dio_cookie_manager` + `cookie_jar`
  (`PersistCookieJar`), com os cookies salvos na pasta privada do app
  (`getApplicationSupportDirectory`, do `path_provider`; SEG-20). Nunca usar
  `Authorization: Bearer` (ADR-0002). Um interceptador do `dio` trata o 401:
  chama `POST /auth/refresh` uma vez e repete o pedido; se o refresh também
  der 401, volta para o login.
- **Estado:** `provider` (ex: `ChangeNotifier` com o usuário logado).
- **Pastas:** `lib/core/` (cliente da API, cookies, configuração, tema,
  widgets comuns) e `lib/features/<módulo>/` (`auth`, `voos`, `reservas`...),
  cada módulo com suas telas, serviço e modelos.
- **Lint:** `flutter_lints` (`flutter analyze` sem aviso antes de enviar).
- **Mock ou API real:** API real no Docker (`devops/docker`), no emulador
  em `https://10.0.2.2:5001/api/v1`. Sem mock.
- **Certificado HTTPS no emulador:** aceitar o certificado de
  desenvolvimento só em modo debug (`kDebugMode`) e só para `10.0.2.2` e
  `localhost`, nunca na versão de entrega (SEG-21).
- **Pacote novo:** referência ABNT em `../final-document/referencias.md` na
  hora (R29 a R32 e R60 a R63 já cobrem os de cima).
