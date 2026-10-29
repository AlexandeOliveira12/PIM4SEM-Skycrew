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

_(escrever uma linha para cada item: como controlar o estado do app, ex:
"Provider" ou "Riverpod"; como organizar as pastas, ex: "lib/features/<módulo>/";
qual lint (verificador automático de código) usar, ex: "flutter_lints")_
