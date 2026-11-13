# Referências - SkyCrew PIM IV

**Responsável:** Alexandre (2ª pessoa), que escreve o capítulo de Referências.
Todos podem adicionar itens.
**Criado em:** 26/10/2026

> Lista de tudo o que o projeto usa ou cita (leis, normas, segurança,
> tecnologias, métodos), já no formato ABNT (NBR 6023:2018), com o link e
> onde cada item aparece no repo. Serve de base para o capítulo de Referências
> e para as citações no texto.

## Como usar

1. **Validar o link:** abrir, conferir se é a página certa e se o título bate
   com o da referência, e marcar `[x] Validado`. Se o título da página for
   diferente, corrigir o título na referência.
2. **Data de acesso:** está como "26 out. 2026" (data em que a lista foi
   montada). Trocar pela data em que o link foi validado.
3. **Só entra no relatório o que for citado no texto.** Pela ABNT, a lista
   final só tem as obras citadas. Ao escrever uma etapa, citar no formato
   autor-data (ex: "(OWASP FOUNDATION, 2021)") e depois copiar a referência
   daqui para o relatório.
4. **Coisa nova no projeto = referência nova aqui.** Quem passar a usar uma
   tecnologia, norma ou pacote novo adiciona o item na seção certa, no mesmo
   formato.
5. **Ordem no relatório:** alfabética pelo primeiro elemento (ex: AGÊNCIA...,
   BRASIL..., MICROSOFT...).

---

## 1. Leis e regulamentos

**R01 - LGPD**
- BRASIL. **Lei nº 13.709, de 14 de agosto de 2018**. Lei Geral de Proteção de Dados Pessoais (LGPD). Brasília, DF: Presidência da República, 2018. Disponível em: https://www.planalto.gov.br/ccivil_03/_ato2015-2018/2018/lei/l13709.htm. Acesso em: 26 out. 2026.
- Onde usamos: RN-21 (sem dados sensíveis), `docs/03`, `docs/07`, `docs/10` e a tela "Sobre e privacidade" do app (art. 18, direitos do titular).
- [ ] Validado

**R02 - Lei Brasileira de Inclusão**
- BRASIL. **Lei nº 13.146, de 6 de julho de 2015**. Institui a Lei Brasileira de Inclusão da Pessoa com Deficiência (Estatuto da Pessoa com Deficiência). Brasília, DF: Presidência da República, 2015. Disponível em: https://www.planalto.gov.br/ccivil_03/_ato2015-2018/2015/lei/l13146.htm. Acesso em: 26 out. 2026.
- Onde usamos: `docs/03` (acessibilidade).
- [ ] Validado

**R03 - Resolução ANAC 400/2016**
- AGÊNCIA NACIONAL DE AVIAÇÃO CIVIL (Brasil). **Resolução nº 400, de 13 de dezembro de 2016**. Dispõe sobre as Condições Gerais de Transporte Aéreo. Brasília, DF: ANAC, 2016. Disponível em: https://www.anac.gov.br/assuntos/legislacao/legislacao-1/resolucoes/resolucoes-2016/resolucao-no-400-13-12-2016. Acesso em: 26 out. 2026.
- Link alternativo (Diário Oficial da União): https://www.in.gov.br/materia/-/asset_publisher/Kujrw0TZC2Mb/content/id/24777675
- Onde usamos: RN-18 (aviso de direitos), `docs/03`, `docs/regras-de-negocio.md`, `docs/05` e o app (`mobile/lib/features/voos/telas/aviso_direitos.dart`).
- [ ] Validado

## 2. Normas técnicas e padrões

**R04 - WCAG 2.2**
- W3C. **Web Content Accessibility Guidelines (WCAG) 2.2**. [S. l.]: W3C, 2023. Disponível em: https://www.w3.org/TR/WCAG22/. Acesso em: 26 out. 2026.
- Onde usamos: `docs/03` (acessibilidade digital).
- [ ] Validado

**R05 - ISO 8601 (datas e horas)**
- INTERNATIONAL ORGANIZATION FOR STANDARDIZATION. **ISO 8601-1:2019**: Date and time - Representations for information interchange - Part 1: Basic rules. Genebra: ISO, 2019. Disponível em: https://www.iso.org/iso-8601-date-and-time-format.html. Acesso em: 26 out. 2026.
- Onde usamos: `docs/api-contract.md` (datas em ISO 8601 UTC).
- [ ] Validado

**R06 - RFC 2606 (domínio `.example`)**
- EASTLAKE 3RD, D.; PANITZ, A. **RFC 2606**: Reserved Top Level DNS Names. [S. l.]: IETF, 1999. Disponível em: https://www.rfc-editor.org/rfc/rfc2606. Acesso em: 26 out. 2026.
- Onde usamos: `docs/10` seção 1 (e-mails fictícios só em `.example`).
- [ ] Validado

**R07 - RFC 7519 (JWT)**
- JONES, M.; BRADLEY, J.; SAKIMURA, N. **RFC 7519**: JSON Web Token (JWT). [S. l.]: IETF, 2015. Disponível em: https://www.rfc-editor.org/rfc/rfc7519. Acesso em: 26 out. 2026.
- Onde usamos: ADR-0002, ADR-0003 e o app (`mobile/`), que recebe o JWT no cookie `access_token`.
- [ ] Validado

**R08 - RFC 6265 (cookies)**
- BARTH, A. **RFC 6265**: HTTP State Management Mechanism. [S. l.]: IETF, 2011. Disponível em: https://www.rfc-editor.org/rfc/rfc6265. Acesso em: 26 out. 2026.
- Onde usamos: ADR-0002 (cookies `Secure`, `HttpOnly`, `SameSite`) e o app (`mobile/`), que guarda e reenvia os cookies pelo `cookie_jar` (R32).
- [ ] Validado

**R09 - RFC 8018 (PBKDF2)**
- MORIARTY, K. (ed.); KALISKI, B.; RUSCH, A. **RFC 8018**: PKCS #5: Password-Based Cryptography Specification Version 2.1. [S. l.]: IETF, 2017. Disponível em: https://www.rfc-editor.org/rfc/rfc8018. Acesso em: 26 out. 2026.
- Onde usamos: ADR-0002, seção "Armazenamento de senhas".
- [ ] Validado

**R10 - RFC 9110 (HTTP e códigos de resposta)**
- FIELDING, R.; NOTTINGHAM, M.; RESCHKE, J. (ed.). **RFC 9110**: HTTP Semantics. [S. l.]: IETF, 2022. Disponível em: https://www.rfc-editor.org/rfc/rfc9110. Acesso em: 26 out. 2026.
- Onde usamos: `docs/api-contract.md` (códigos 400, 401, 403, 404, 409, 429).
- [ ] Validado

## 3. Segurança

**R11 - OWASP Top 10**
- OWASP FOUNDATION. **OWASP Top 10:2021**. [S. l.]: OWASP, 2021. Disponível em: https://owasp.org/Top10/. Acesso em: 26 out. 2026.
- Onde usamos: `docs/10` (base do checklist).
- [ ] Validado

**R12 - OWASP API Security Top 10**
- OWASP FOUNDATION. **OWASP API Security Top 10:2023**. [S. l.]: OWASP, 2023. Disponível em: https://owasp.org/API-Security/editions/2023/en/0x11-t10/. Acesso em: 26 out. 2026.
- Onde usamos: `docs/10` (SEG-04, SEG-05, SEG-13).
- [ ] Validado

**R13 - OWASP MFA Cheat Sheet**
- OWASP FOUNDATION. **Multifactor Authentication Cheat Sheet**. [S. l.]: OWASP Cheat Sheet Series, 2026. Disponível em: https://cheatsheetseries.owasp.org/cheatsheets/Multifactor_Authentication_Cheat_Sheet.html. Acesso em: 26 out. 2026.
- Onde usamos: ADR-0003, `docs/04`, `docs/10`.
- [ ] Validado

**R14 - OWASP Password Storage Cheat Sheet**
- OWASP FOUNDATION. **Password Storage Cheat Sheet**. [S. l.]: OWASP Cheat Sheet Series, 2026. Disponível em: https://cheatsheetseries.owasp.org/cheatsheets/Password_Storage_Cheat_Sheet.html. Acesso em: 26 out. 2026.
- Onde usamos: ADR-0002 (PBKDF2-HMAC-SHA512 com 210.000 repetições).
- [ ] Validado

**R15 - OWASP Authentication Cheat Sheet**
- OWASP FOUNDATION. **Authentication Cheat Sheet**. [S. l.]: OWASP Cheat Sheet Series, 2026. Disponível em: https://cheatsheetseries.owasp.org/cheatsheets/Authentication_Cheat_Sheet.html. Acesso em: 26 out. 2026.
- Onde usamos: ADR-0002 (senha de 14 a 64 caracteres, sem regra de composição), resposta genérica no login.
- [ ] Validado

**R16 - OWASP Session Management Cheat Sheet**
- OWASP FOUNDATION. **Session Management Cheat Sheet**. [S. l.]: OWASP Cheat Sheet Series, 2026. Disponível em: https://cheatsheetseries.owasp.org/cheatsheets/Session_Management_Cheat_Sheet.html. Acesso em: 26 out. 2026.
- Onde usamos: ADR-0002 e ADR-0003 (cookies, refresh token, logout).
- [ ] Validado

**R17 - OWASP ZAP (evolução futura)**
- ZAP. **Zed Attack Proxy**. [S. l.]: ZAP, 2026. Disponível em: https://www.zaproxy.org/. Acesso em: 26 out. 2026.
- Onde usamos: `docs/10`, seção 4 (fora do escopo).
- [ ] Validado

**R86 - Burp Suite Community Edition**
- PORTSWIGGER. **Burp Suite Community Edition**. Knutsford: PortSwigger, 2026. Disponível em: https://portswigger.net/burp/communitydownload. Acesso em: 8 nov. 2026.
- Onde usamos: prints das requisições HTTP da API no relatório (capítulo 5, prints B1 a B10 da `REVISAO-v2.txt`), só no ambiente local e com dados fictícios. Citar como "(PORTSWIGGER, 2026)".
- [ ] Validado

## 4. Tecnologias - Web, API e banco (Microsoft)

**R18 - ASP.NET Core**
- MICROSOFT. **Documentação do ASP.NET Core**. [S. l.]: Microsoft Learn, 2026. Disponível em: https://learn.microsoft.com/pt-br/aspnet/core/. Acesso em: 26 out. 2026.
- Onde usamos: ADR-0001, `docs/04`, `web/`.
- [ ] Validado

**R19 - Blazor**
- MICROSOFT. **ASP.NET Core Blazor**. [S. l.]: Microsoft Learn, 2026. Disponível em: https://learn.microsoft.com/pt-br/aspnet/core/blazor/. Acesso em: 26 out. 2026.
- Onde usamos: ADR-0001 (Blazor WebAssembly), `docs/04`.
- [ ] Validado

**R20 - Entity Framework Core**
- MICROSOFT. **Entity Framework Core**. [S. l.]: Microsoft Learn, 2026. Disponível em: https://learn.microsoft.com/pt-br/ef/core/. Acesso em: 26 out. 2026.
- Onde usamos: ADR-0004, `docs/07`.
- [ ] Validado

**R21 - Interceptadores do EF Core**
- MICROSOFT. **Interceptadores**. [S. l.]: Microsoft Learn, 2026. Disponível em: https://learn.microsoft.com/pt-br/ef/core/logging-events-diagnostics/interceptors. Acesso em: 26 out. 2026.
- Onde usamos: ADR-0004 (gravar o `SESSION_CONTEXT` a cada conexão).
- [ ] Validado

**R22 - PasswordHasher**
- MICROSOFT. **PasswordHasher<TUser> Classe**. [S. l.]: Microsoft Learn, 2026. Disponível em: https://learn.microsoft.com/pt-br/dotnet/api/microsoft.aspnetcore.identity.passwordhasher-1. Acesso em: 26 out. 2026.
- Onde usamos: ADR-0002, seção "Armazenamento de senhas".
- [ ] Validado

**R23 - Injeção de dependência no .NET**
- MICROSOFT. **Injeção de dependência no .NET**. [S. l.]: Microsoft Learn, 2026. Disponível em: https://learn.microsoft.com/pt-br/dotnet/core/extensions/dependency-injection. Acesso em: 26 out. 2026.
- Onde usamos: ADR-0001 (interfaces dos Repositories), `docs/04`, `docs/06`.
- [ ] Validado

**R24 - CORS no ASP.NET Core**
- MICROSOFT. **Habilitar solicitações entre origens (CORS) no ASP.NET Core**. [S. l.]: Microsoft Learn, 2026. Disponível em: https://learn.microsoft.com/pt-br/aspnet/core/security/cors. Acesso em: 26 out. 2026.
- Onde usamos: ADR-0001 (CORS com credenciais), `docs/10` (SEG-16).
- [ ] Validado

**R25 - SQL Server**
- MICROSOFT. **Documentação do SQL Server**. [S. l.]: Microsoft Learn, 2026. Disponível em: https://learn.microsoft.com/pt-br/sql/sql-server/. Acesso em: 26 out. 2026.
- Onde usamos: `docs/07`, `database/`.
- [ ] Validado

**R26 - SESSION_CONTEXT**
- MICROSOFT. **SESSION_CONTEXT (Transact-SQL)**. [S. l.]: Microsoft Learn, 2026. Disponível em: https://learn.microsoft.com/pt-br/sql/t-sql/functions/session-context-transact-sql. Acesso em: 26 out. 2026.
- Onde usamos: ADR-0004, `docs/07` (auditoria de reservas).
- [ ] Validado

**R27 - sp_set_session_context**
- MICROSOFT. **sp_set_session_context (Transact-SQL)**. [S. l.]: Microsoft Learn, 2026. Disponível em: https://learn.microsoft.com/pt-br/sql/relational-databases/system-stored-procedures/sp-set-session-context-transact-sql. Acesso em: 26 out. 2026.
- Onde usamos: ADR-0004, `docs/07`.
- [ ] Validado

**R28 - Dicas de tabela (UPDLOCK, HOLDLOCK)**
- MICROSOFT. **Dicas de tabela (Transact-SQL)**. [S. l.]: Microsoft Learn, 2026. Disponível em: https://learn.microsoft.com/pt-br/sql/t-sql/queries/hints-transact-sql-table. Acesso em: 26 out. 2026.
- Onde usamos: ADR-0004, `docs/07` (`usp_CriarReserva` com trava para a lotação).
- [ ] Validado

**R47 - Autenticação JWT Bearer no ASP.NET Core**
- MICROSOFT. **Configurar a autenticação de portador JWT no ASP.NET Core**. [S. l.]: Microsoft Learn, 2026. Disponível em: https://learn.microsoft.com/pt-br/aspnet/core/security/authentication/configure-jwt-bearer-authentication. Acesso em: 26 out. 2026.
- Onde usamos: `web/src/SkyCrew.Api/Program.cs` (JWT lido só do cookie `access_token`, ADR-0002).
- [ ] Validado

**R48 - Limitação de taxa (rate limiting) no ASP.NET Core**
- MICROSOFT. **Middleware de limitação de taxa no ASP.NET Core**. [S. l.]: Microsoft Learn, 2026. Disponível em: https://learn.microsoft.com/pt-br/aspnet/core/performance/rate-limit. Acesso em: 26 out. 2026.
- Onde usamos: `web/src/SkyCrew.Api/Comum/Limites.cs` (20 pedidos por minuto nas rotas de login).
- [ ] Validado

**R49 - OpenAPI no ASP.NET Core**
- MICROSOFT. **Gerar documentos OpenAPI**. [S. l.]: Microsoft Learn, 2026. Disponível em: https://learn.microsoft.com/pt-br/aspnet/core/fundamentals/openapi/aspnetcore-openapi. Acesso em: 26 out. 2026.
- Onde usamos: `/openapi/v1.json` da API (descrição das rotas para o Web e o app), `web/src/README.md`.
- [ ] Validado

**R50 - Testes de integração no ASP.NET Core**
- MICROSOFT. **Testes de integração no ASP.NET Core**. [S. l.]: Microsoft Learn, 2026. Disponível em: https://learn.microsoft.com/pt-br/aspnet/core/test/integration-tests. Acesso em: 26 out. 2026.
- Onde usamos: `web/src/SkyCrew.Api.Tests/ApiSegurancaTests.cs` (verificações do `docs/10` rodando automáticas).
- [ ] Validado

**R51 - xUnit.net**
- XUNIT.NET. **xUnit.net**: documentation. [S. l.]: .NET Foundation, 2026. Disponível em: https://xunit.net/. Acesso em: 26 out. 2026.
- Onde usamos: `web/src/SkyCrew.Api.Tests/` (testes automáticos da API, pipeline mínimo do item 21); `docs/06` (arquitetura).
- [ ] Validado

**R52 - THROW (Transact-SQL)**
- MICROSOFT. **THROW (Transact-SQL)**. [S. l.]: Microsoft Learn, 2026. Disponível em: https://learn.microsoft.com/pt-br/sql/t-sql/language-elements/throw-transact-sql. Acesso em: 26 out. 2026.
- Onde usamos: `database/migrations/0002` (erros das procedures com o código HTTP no número, ex: 50409), `docs/07`.
- [ ] Validado

**R53 - Índices filtrados**
- MICROSOFT. **Criar índices filtrados**. [S. l.]: Microsoft Learn, 2026. Disponível em: https://learn.microsoft.com/pt-br/sql/relational-databases/indexes/create-filtered-indexes. Acesso em: 26 out. 2026.
- Onde usamos: `database/migrations/0001` (RN-06: uma reserva confirmada por passageiro por voo; código de embarque único), `docs/07`.
- [ ] Validado

**R54 - TRIGGER_NESTLEVEL**
- MICROSOFT. **TRIGGER_NESTLEVEL (Transact-SQL)**. [S. l.]: Microsoft Learn, 2026. Disponível em: https://learn.microsoft.com/pt-br/sql/t-sql/functions/trigger-nestlevel-transact-sql. Acesso em: 26 out. 2026.
- Onde usamos: `tr_Reserva_Auditoria` (log sem usuário quando a mudança vem do trigger da RN-09), `docs/07`.
- [ ] Validado

**R55 - nginx**
- NGINX. **nginx documentation**. [S. l.]: nginx.org, 2026. Disponível em: https://nginx.org/en/docs/. Acesso em: 2 nov. 2026.
- Onde usamos: servidor das telas do Web no Docker (`devops/docker/Dockerfile.web` e `nginx-web.conf`), `docs/08`.
- [ ] Validado

**R56 - nginx security advisories**
- NGINX. **nginx security advisories**. [S. l.]: nginx.org, 2026. Disponível em: https://nginx.org/en/security_advisories.html. Acesso em: 2 nov. 2026.
- Onde usamos: escolha da versão 1.30 (estável e sem as falhas publicadas), `devops/docker/Dockerfile.web`, `docs/08`.
- [ ] Validado

**R57 - Imagens Docker do .NET**
- MICROSOFT. **Containerize a .NET app**. [S. l.]: Microsoft Learn, 2026. Disponível em: https://learn.microsoft.com/pt-br/dotnet/core/docker/build-container. Acesso em: 2 nov. 2026.
- Onde usamos: `devops/docker/Dockerfile.api` e `Dockerfile.web` (build em 2 estágios, usuário sem privilégio), `docs/08`.
- [ ] Validado

**R58 - HTTPS com ASP.NET Core no Docker**
- MICROSOFT. **Hosting ASP.NET Core images with Docker over HTTPS**. [S. l.]: Microsoft Learn, 2026. Disponível em: https://learn.microsoft.com/pt-br/aspnet/core/security/docker-https. Acesso em: 2 nov. 2026.
- Onde usamos: certificado de desenvolvimento montado na API e no Web (`devops/docker/certificado-exportar.sh`), `docs/08`.
- [ ] Validado

**R59 - OWASP HTTP Headers Cheat Sheet**
- OWASP FOUNDATION. **HTTP Security Response Headers Cheat Sheet**. [S. l.]: OWASP, 2026. Disponível em: https://cheatsheetseries.owasp.org/cheatsheets/HTTP_Headers_Cheat_Sheet.html. Acesso em: 2 nov. 2026.
- Onde usamos: cabeçalhos de segurança da API (`Program.cs`) e do Web (`nginx-web.conf`), `docs/10`.
- [ ] Validado

## 5. Tecnologias - Mobile

Tudo o que o app Flutter (`mobile/`) usa, conferido na internet pelo Vinícius
(3ª pessoa) em 02/11/2026: os links abrem, os títulos batem e as versões dos
pacotes são as do `mobile/pubspec.yaml`. Resumo do que é cada coisa e onde
entra no app: `docs/05`, seção "Tecnologias usadas no app".

### 5.1 Linguagem e framework

**R29 - Flutter**
- GOOGLE. **Flutter documentation**. [S. l.]: Google, 2026. Disponível em: https://docs.flutter.dev/. Acesso em: 2 nov. 2026.
- Onde usamos: `docs/05`, `mobile/` (framework do app; versão 3.47.9, canal stable).
- [x] Validado

**R30 - Dart**
- GOOGLE. **Dart documentation**. [S. l.]: Google, 2026. Disponível em: https://dart.dev/docs. Acesso em: 2 nov. 2026.
- Onde usamos: `docs/05`, `mobile/` (linguagem do app; versão 3.13.7).
- [x] Validado

**R70 - Material Design 3**
- GOOGLE. **Material Design 3**. [S. l.]: Google, 2026. Disponível em: https://m3.material.io/. Acesso em: 2 nov. 2026.
- Onde usamos: `mobile/` (componentes visuais e cores do app, `ColorScheme.fromSeed`, tema claro e escuro).
- [x] Validado

**R71 - Internacionalização no Flutter (`flutter_localizations`)**
- GOOGLE. **Internationalizing Flutter apps**. [S. l.]: Google, 2026. Disponível em: https://docs.flutter.dev/ui/internationalization. Acesso em: 2 nov. 2026.
- Onde usamos: `mobile/lib/main.dart` (app em português do Brasil, inclusive o calendário da busca de voos).
- [x] Validado

**R72 - Gerência de estado simples no Flutter**
- GOOGLE. **Simple app state management**. [S. l.]: Google, 2026. Disponível em: https://docs.flutter.dev/data-and-backend/state-mgmt/simple. Acesso em: 2 nov. 2026.
- Onde usamos: `mobile/lib/features/auth/sessao.dart` (`ChangeNotifier` com o `provider`, como a página ensina); justifica a escolha do R62; `docs/06` (arquitetura).
- [x] Validado

### 5.2 Pacotes do app (pub.dev)

**R31 - Pacote dio** (escolhido pelo Vinícius em 02/11/2026; versão 5.11.1)
- CFUG. **dio**. [S. l.]: pub.dev, 2026. Disponível em: https://pub.dev/packages/dio. Acesso em: 2 nov. 2026.
- Onde usamos: `mobile/lib/core/api/cliente_api.dart` (cliente HTTP do app e interceptador do refresh no 401), ADR-0002.
- [x] Validado

**R32 - Pacote cookie_jar** (escolhido pelo Vinícius em 02/11/2026; versão 4.0.9)
- CFUG. **cookie_jar**. [S. l.]: pub.dev, 2026. Disponível em: https://pub.dev/packages/cookie_jar. Acesso em: 2 nov. 2026.
- Onde usamos: `mobile/lib/core/api/cliente_api.dart` (guardar os cookies no app, `PersistCookieJar`), ADR-0002.
- [x] Validado

**R60 - Pacote dio_cookie_manager** (versão 3.5.0)
- CFUG. **dio_cookie_manager**. [S. l.]: pub.dev, 2026. Disponível em: https://pub.dev/packages/dio_cookie_manager. Acesso em: 2 nov. 2026.
- Onde usamos: `mobile/lib/core/api/cliente_api.dart` (liga o `cookie_jar` ao `dio`: guarda e reenvia os cookies a cada pedido).
- [x] Validado

**R61 - Pacote path_provider** (versão 2.1.6)
- GOOGLE. **path_provider**. [S. l.]: pub.dev, 2026. Disponível em: https://pub.dev/packages/path_provider. Acesso em: 2 nov. 2026.
- Onde usamos: `mobile/lib/core/api/cliente_api.dart` (pasta privada do app para os cookies, `getApplicationSupportDirectory`, SEG-20).
- [x] Validado

**R62 - Pacote provider** (versão 6.1.5+1)
- ROUSSELET, R. **provider**. [S. l.]: pub.dev, 2026. Disponível em: https://pub.dev/packages/provider. Acesso em: 2 nov. 2026.
- Onde usamos: `mobile/lib/main.dart` e `sessao.dart` (gerência de estado: usuário logado e serviços da API).
- [x] Validado

**R63 - Pacote flutter_lints** (versão 6.0.0, só no desenvolvimento)
- GOOGLE. **flutter_lints**. [S. l.]: pub.dev, 2026. Disponível em: https://pub.dev/packages/flutter_lints. Acesso em: 2 nov. 2026.
- Onde usamos: `mobile/analysis_options.yaml` (verificação automática do código, `flutter analyze`).
- [x] Validado

### 5.3 Ferramentas de desenvolvimento e testes

**R73 - Instalação do Flutter para Android**
- GOOGLE. **Set up Android development**. [S. l.]: Google, 2026. Disponível em: https://docs.flutter.dev/platform-integration/android/setup. Acesso em: 2 nov. 2026.
- Onde usamos: preparação do ambiente (Flutter em `C:\src\flutter`, `flutter doctor`, licenças do Android), `mobile/README.md`.
- [x] Validado

**R74 - Android Studio**
- GOOGLE. **Android Studio**. [S. l.]: Android Developers, 2026. Disponível em: https://developer.android.com/studio. Acesso em: 2 nov. 2026.
- Onde usamos: ambiente do app (Android SDK 36, Command-line Tools; versão Rabbit 2, 2026.2.2).
- [x] Validado

**R75 - Android Emulator**
- GOOGLE. **Run apps on the Android Emulator**. [S. l.]: Android Developers, 2026. Disponível em: https://developer.android.com/studio/run/emulator. Acesso em: 2 nov. 2026.
- Onde usamos: testes do app no aparelho virtual "Medium Phone" (API 37), que acessa a API do computador por `10.0.2.2`.
- [x] Validado

**R76 - Android NDK**
- GOOGLE. **Android NDK**. [S. l.]: Android Developers, 2026. Disponível em: https://developer.android.com/ndk. Acesso em: 2 nov. 2026.
- Onde usamos: exigido pelo build Android do Flutter (versão 28.2.13676358); o app não tem código nativo próprio.
- [x] Validado

**R77 - Testes no Flutter (`flutter_test`)**
- GOOGLE. **Testing Flutter apps**. [S. l.]: Google, 2026. Disponível em: https://docs.flutter.dev/testing/overview. Acesso em: 2 nov. 2026.
- Onde usamos: `mobile/test/` (35 testes de unidade e de widget, rodados também pelo `devops/ci-cd/pipeline.sh`); `docs/06` (arquitetura).
- [x] Validado

**R78 - Build de entrega para Android**
- GOOGLE. **Build and release an Android app**. [S. l.]: Google, 2026. Disponível em: https://docs.flutter.dev/deployment/android. Acesso em: 2 nov. 2026.
- Onde usamos: `flutter build apk --release`, testado na bateria de 02/11/2026 (`LOG.md`).
- [x] Validado

### 5.4 Segurança do app

**R79 - Certificado HTTPS no Dart (`badCertificateCallback`)**
- GOOGLE. **badCertificateCallback property - HttpClient class - dart:io library**. [S. l.]: Dart API, 2026. Disponível em: https://api.dart.dev/dart-io/HttpClient/badCertificateCallback.html. Acesso em: 2 nov. 2026.
- Onde usamos: `mobile/lib/core/api/cliente_api.dart` (aceita o certificado de desenvolvimento só em modo debug e só em `10.0.2.2` e `localhost`, SEG-21).
- [x] Validado

**R80 - Backup automático do Android (`allowBackup`)**
- GOOGLE. **Back up user data with Auto Backup**. [S. l.]: Android Developers, 2026. Disponível em: https://developer.android.com/identity/data/autobackup. Acesso em: 2 nov. 2026.
- Onde usamos: `mobile/android/app/src/main/AndroidManifest.xml` (`allowBackup="false"`: os cookies de login não vão para o backup do Google, SEG-20). A página recomenda desligar o backup quando o app lida com informação sensível.
- [x] Validado

**R81 - OWASP MASVS (segurança de apps móveis)**
- OWASP FOUNDATION. **OWASP Mobile Application Security Verification Standard (MASVS)**. [S. l.]: OWASP, 2026. Disponível em: https://mas.owasp.org/MASVS/. Acesso em: 2 nov. 2026.
- Onde usamos: `docs/05`, seção "Segurança do app": SEG-20 e SEG-24 se ligam à categoria MASVS-STORAGE (guardar dados) e SEG-21 à MASVS-NETWORK (comunicação); teste completo do app pelos 24 controles e pelo Mobile Top 10 em 02/11/2026.
- [x] Validado

**R82 - OWASP Mobile Top 10**
- OWASP FOUNDATION. **OWASP Mobile Top 10**. [S. l.]: OWASP, 2024. Disponível em: https://owasp.github.io/www-project-mobile-top-10/2023-risks/. Acesso em: 2 nov. 2026.
- Onde usamos: `docs/05`, seção "Segurança do app" (teste do app pelos riscos M1 a M10).
- [x] Validado

**R83 - Assinatura do app Android**
- GOOGLE. **Sign your app**. [S. l.]: Android Developers, 2026. Disponível em: https://developer.android.com/studio/publish/app-signing. Acesso em: 2 nov. 2026.
- Onde usamos: `mobile/android/app/build.gradle.kts` (chave própria do APK de entrega, lida de um `key.properties` fora do Git; a página diz que o certificado de debug é inseguro por natureza).
- [x] Validado

**R84 - Ofuscação do código Dart**
- GOOGLE. **Obfuscate Dart code**. [S. l.]: Google, 2026. Disponível em: https://docs.flutter.dev/deployment/obfuscate. Acesso em: 2 nov. 2026.
- Onde usamos: build de entrega com `--obfuscate --split-debug-info` (`mobile/README.md`).
- [x] Validado

**R85 - Bloqueio de captura de tela (`FLAG_SECURE`)**
- GOOGLE. **WindowManager.LayoutParams**. [S. l.]: Android Developers, 2026. Disponível em: https://developer.android.com/reference/android/view/WindowManager.LayoutParams#FLAG_SECURE. Acesso em: 2 nov. 2026.
- Onde usamos: `mobile/android/.../MainActivity.kt` (no APK de entrega, a tela não aparece em capturas nem na lista de apps recentes).
- [x] Validado

Também usados pelo app, já listados em outras seções: R01 (LGPD, tela "Sobre e privacidade"), R03 (ANAC 400/2016, aviso de direitos), R07 (JWT), R08 (cookies), R33 (Docker Compose, a API que o app chama) e R34 (Mailpit, onde chegam os códigos do MFA nos testes).

## 6. Tecnologias - Infraestrutura e ferramentas

**R33 - Docker Compose**
- DOCKER INC. **Docker Compose**. [S. l.]: Docker Docs, 2026. Disponível em: https://docs.docker.com/compose/. Acesso em: 26 out. 2026.
- Onde usamos: ADR-0005, `docs/08`, `devops/`.
- [ ] Validado

**R34 - Caixa de e-mail falsa** (Mailpit, a usada no `docker-compose.yml`; o smtp4dev saiu em 02/11/2026)
- SLOOTEN, R. **Mailpit**. [S. l.], 2026. Disponível em: https://mailpit.axllent.org/. Acesso em: 26 out. 2026.
- Onde usamos: ADR-0003, ADR-0005, `docs/08` (serviço `mail`).
- [ ] Validado

**R64 - Azure Container Apps**
- MICROSOFT. **Azure Container Apps documentation**. [S. l.]: Microsoft Learn, 2026. Disponível em: https://learn.microsoft.com/azure/container-apps/. Acesso em: 2 nov. 2026.
- Onde usamos: `docs/08` (proposta de nuvem: API e Web, regra de escala).
- [ ] Validado

**R65 - Azure Container Registry**
- MICROSOFT. **Azure Container Registry documentation**. [S. l.]: Microsoft Learn, 2026. Disponível em: https://learn.microsoft.com/azure/container-registry/. Acesso em: 2 nov. 2026.
- Onde usamos: `docs/08` (proposta de nuvem: guarda das imagens).
- [ ] Validado

**R66 - Azure SQL Database**
- MICROSOFT. **Azure SQL Database documentation**. [S. l.]: Microsoft Learn, 2026. Disponível em: https://learn.microsoft.com/azure/azure-sql/database/. Acesso em: 2 nov. 2026.
- Onde usamos: `docs/08` (proposta de nuvem: banco gerenciado, rede privada).
- [ ] Validado

**R67 - Azure Key Vault**
- MICROSOFT. **Azure Key Vault documentation**. [S. l.]: Microsoft Learn, 2026. Disponível em: https://learn.microsoft.com/azure/key-vault/. Acesso em: 2 nov. 2026.
- Onde usamos: `docs/08` (proposta de nuvem: segredos).
- [ ] Validado

**R68 - Azure Monitor e Application Insights**
- MICROSOFT. **Azure Monitor documentation**. [S. l.]: Microsoft Learn, 2026. Disponível em: https://learn.microsoft.com/azure/azure-monitor/. Acesso em: 2 nov. 2026.
- Onde usamos: `docs/08` (proposta de nuvem: monitoramento, teste de disponibilidade, logs).
- [ ] Validado

**R69 - Azure Communication Services (Email)**
- MICROSOFT. **Azure Communication Services documentation**. [S. l.]: Microsoft Learn, 2026. Disponível em: https://learn.microsoft.com/azure/communication-services/. Acesso em: 2 nov. 2026.
- Onde usamos: `docs/08` (proposta de nuvem: e-mail do MFA no lugar do Mailpit).
- [ ] Validado

**R87 - GitHub Actions**
- GITHUB. **GitHub Actions documentation**. [S. l.]: GitHub, 2026. Disponível em: https://docs.github.com/actions. Acesso em: 13 nov. 2026.
- Onde usamos: relatório, seção 9.3 (entrega contínua planejada, item 24; não implantada). Citar como "(GITHUB, 2026)".
- [ ] Validado

**R35 - Notion**
- NOTION LABS. **Notion**. [S. l.]: Notion Labs, 2026. Disponível em: https://www.notion.com/. Acesso em: 26 out. 2026.
- Onde usamos: `docs/09` (Kanban e cronograma), `project-management/`.
- [ ] Validado

## 7. Métodos, arquitetura e negócio

**R36 - Scrum**
- SCHWABER, K.; SUTHERLAND, J. **The Scrum Guide**: the definitive guide to Scrum: the rules of the game. [S. l.], 2020. Disponível em: https://scrumguides.org/scrum-guide.html. Acesso em: 26 out. 2026.
- Onde usamos: `docs/09` (Scrum adaptado).
- [ ] Validado

**R37 - Kanban**
- KANBAN UNIVERSITY. **The Official Kanban Guide**. [S. l.]: Kanban University, [2022?]. Disponível em: https://kanban.university/kanban-guide/. Acesso em: 26 out. 2026.
- Onde usamos: `docs/09`, `project-management/kanban.md`.
- Conferir o ano da edição na página e trocar o "[2022?]".
- [ ] Validado

**R38 - ADR (registro de decisões de arquitetura)**
- NYGARD, M. **Documenting Architecture Decisions**. [S. l.]: Cognitect, 15 nov. 2011. Disponível em: https://cognitect.com/blog/2011/11/15/documenting-architecture-decisions. Acesso em: 26 out. 2026.
- Onde usamos: `architecture/decisions/` (formato dos ADRs), `docs/06`.
- [ ] Validado

**R39 - Padrão Repository**
- FOWLER, M. **Patterns of Enterprise Application Architecture**. Boston: Addison-Wesley, 2002.
- Versão on-line do padrão: FOWLER, M. Repository. *In*: FOWLER, M. **Catalog of Patterns of Enterprise Application Architecture**. [S. l.], 2002. Disponível em: https://martinfowler.com/eaaCatalog/repository.html. Acesso em: 26 out. 2026.
- Onde usamos: ADR-0001, `docs/04`, `docs/06`.
- [ ] Validado

**R40 - REST**
- FIELDING, R. T. **Architectural Styles and the Design of Network-based Software Architectures**. 2000. Tese (Doutorado em Information and Computer Science) - University of California, Irvine, 2000. Disponível em: https://ics.uci.edu/~fielding/pubs/dissertation/top.htm. Acesso em: 26 out. 2026.
- Onde usamos: `docs/api-contract.md`, `docs/04` (APIs REST); `docs/06` (arquitetura).
- [ ] Validado

**R41 - Business Model Canvas**
- OSTERWALDER, A.; PIGNEUR, Y. **Business Model Generation**: inovação em modelos de negócios. Rio de Janeiro: Alta Books, 2011.
- Página do quadro: STRATEGYZER. **The Business Model Canvas**. [S. l.]: Strategyzer, 2026. Disponível em: https://www.strategyzer.com/library/the-business-model-canvas. Acesso em: 26 out. 2026.
- Onde usamos: `docs/02` (modelo de negócio).
- [ ] Validado

## 8. Normas do próprio relatório (ABNT e UNIP)

As normas da ABNT são pagas e não têm link aberto. Citar pelo número e pelo
ano.

**R42** - ASSOCIAÇÃO BRASILEIRA DE NORMAS TÉCNICAS. **NBR 14724**: informação e documentação: trabalhos acadêmicos: apresentação. Rio de Janeiro: ABNT, 2011.
**R43** - ASSOCIAÇÃO BRASILEIRA DE NORMAS TÉCNICAS. **NBR 6023**: informação e documentação: referências: elaboração. Rio de Janeiro: ABNT, 2018.
**R44** - ASSOCIAÇÃO BRASILEIRA DE NORMAS TÉCNICAS. **NBR 10520**: informação e documentação: citações em documentos: apresentação. Rio de Janeiro: ABNT, 2023.
**R45** - ASSOCIAÇÃO BRASILEIRA DE NORMAS TÉCNICAS. **NBR 6028**: informação e documentação: resumo, resenha e recensão: apresentação. Rio de Janeiro: ABNT, 2021.

- [ ] Validados (conferir os anos com a versão que a UNIP pede no manual)

**R46 - Manual do PIM IV**
- _(escrever a referência do manual do PIM IV da UNIP, com o título e o ano
  que aparecem na capa do PDF, ex: "UNIVERSIDADE PAULISTA. **Manual do
  Projeto Integrado Multidisciplinar IV**: Análise e Desenvolvimento de
  Sistemas. São Paulo: UNIP, 2026.")_
- Onde usamos: `final-document/CLAUDE.md` (formatação e estrutura).
- [ ] Validado
