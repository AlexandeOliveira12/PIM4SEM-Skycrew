# Requisitos - Sistema Mobile (Flutter/Dart)

**Responsável:** Vinícius (3ª pessoa)
**Etapa do manual:** Etapa 5 - Desenvolvimento da solução Mobile
**Disciplina aplicada:** Desenvolvimento Mobile

> Preencher cada seção conforme as telas/fluxos forem definidos.
> Ver `docs/api-contract.md` para o contrato de API compartilhado com o web.
> Até o contrato ser fechado, desenvolver contra um mock da API.

## Telas principais

Escopo decidido em 12/10/2026 (`project-management/backlog.md`): as telas
marcadas com **(se der tempo)** só são feitas depois de todas as outras.

- Login
- Cadastro de passageiro (o passageiro cria a conta no app; a conta só é ativada
  depois da validação por segundo fator). Tem campo opcional de nome social
  (RN-20) e nenhum campo de raça, etnia ou religião (RN-21)
- Consulta de voo
- Status do voo
- Horário de partida / chegada
- Dados das viagens
- Consulta/reserva
- Check-in digital (escopo incluído em 12/10/2026, vindo do `docs/01`)
  **(se der tempo, backlog item 11, corte de 26/10/2026)**. **Não feito
  (02/11/2026):** a API ainda não tem `POST /reservas/{id}/checkin` nem
  `GET /reservas/{id}/cartao-embarque` (área Web, Alexandre); fica como
  evolução futura.
- Cartão de embarque digital (gerado depois do check-in) **(se der tempo,
  item 11)**. Não feito, pelo mesmo motivo.
- Aviso de direitos do passageiro quando o voo fica Atrasado ou Cancelado
  (incluído em 12/10/2026, vindo do `docs/03`) **(se der tempo, item 16,
  corte de 26/10/2026)**. **Feito em 02/11/2026** (ver "Aviso de direitos e
  cultura do destino").
- Cultura do destino: texto curto sobre a cultura da cidade de destino,
  mostrado nos detalhes do voo (incluído em 12/10/2026, vindo do `docs/03`)
  **(se der tempo, backlog item 17)**. **Parte do app feita em 02/11/2026**;
  a tela do Web para escrever os textos ainda não existe.

## Tecnologias usadas no app

O app foi feito em Flutter (GOOGLE, 2026, R29), com a linguagem Dart
(GOOGLE, 2026, R30), para Android. Ele só conversa com a API REST do
projeto; não acessa o banco. As referências completas estão no
`final-document/referencias.md`, seção 5.

| Camada | Tecnologia (versão) | Para que serve no app | Referência |
|---|---|---|---|
| Framework e linguagem | Flutter 3.47.9 e Dart 3.13.7 | Telas, navegação e regras do app | R29, R30 |
| Visual | Material Design 3 | Componentes, cores e tema claro/escuro | R70 |
| Idioma | `flutter_localizations` (do Flutter) | App e calendário em português do Brasil | R71 |
| Estado | `provider` 6.1.5+1 com `ChangeNotifier` | Guarda o usuário logado e avisa as telas quando ele muda | R62, R72 |
| Comunicação com a API | `dio` 5.11.1 | Pedidos HTTPS; um interceptador renova a sessão ao receber 401 | R31 |
| Sessão (cookies) | `cookie_jar` 4.0.9 + `dio_cookie_manager` 3.5.0 | Guarda e reenvia os cookies do JWT (`access_token`, `refresh_token`) | R32, R60, R07, R08 |
| Armazenamento | `path_provider` 2.1.6 | Pasta privada do app onde ficam os cookies | R61 |
| Qualidade do código | `flutter_lints` 6.0.0 | Verificação automática (`flutter analyze`) | R63 |
| Testes | `flutter_test` (do Flutter) | 38 testes de unidade e de widget | R77 |
| Ambiente | Android Studio, Android SDK 36, emulador (API 37), NDK 28.2 | Compilar e testar o app no computador | R73 a R76 |
| Entrega | `flutter build apk --release` | Gerar o app para instalar | R78 |
| Segurança | `badCertificateCallback` só em debug; `allowBackup="false"`; `FLAG_SECURE` e chave própria no APK de entrega; ofuscação | Certificado local só no desenvolvimento; cookies fora do backup; sem captura de tela; APK assinado e com nomes escondidos | R79 a R85 |
| Regra do negócio | Resolução ANAC nº 400/2016 | Texto do aviso de direitos do passageiro | R03 |

Organização do código (convenções do `mobile/CLAUDE.md`):

```
mobile/lib/
  main.dart                 início do app, tema, idioma e troca de telas pelo login
  core/                     o que é comum a todo o app
    api/                    cliente da API (dio + cookies + refresh) e erros
    config.dart             endereço da API e aviso de dados fictícios
    formatos.dart           datas no horário de Brasília e dinheiro em reais
    widgets/                peças de tela reaproveitadas (aviso de dados fictícios)
  features/                 uma pasta por parte do app
    auth/                   login, código MFA, cadastro e sessão
    voos/                   busca, detalhe, status, aviso de direitos e cultura
    reservas/               reservar, minhas reservas e cancelar
    inicio/                 tela inicial com as abas
    sobre/                  tela "Sobre e privacidade" (LGPD)
mobile/test/                testes automáticos (38)
```

## Fluxo de navegação

Situação em 02/11/2026 (itens 5, 7, 8 e 10):

- Abrir o app -> sessão guardada? Sim: Início (aba Voos). Não: Login.
- Login -> Código de acesso (8 caracteres) -> Início.
- Login -> Criar conta -> Confirmar cadastro (código) -> Início.
- Início, aba Voos: busca (origem, destino, data) -> Detalhe e status do voo.
- Detalhe do voo -> Reservar -> forma de pagamento (fictícia) -> reserva
  confirmada (aparece em Minhas reservas).
- Início, aba Minhas reservas -> Cancelar -> confirmação -> reserva
  `Cancelada` (ou a mensagem da RN-08, quando faltam menos de 24 h).
- Sair (qualquer tela do Início) -> Login.
- No cadastro e no código, o "voltar" do Android volta para o Login.

## Autenticação

**Login (item 5, feito em 02/11/2026).** O login tem dois passos (ADR-0003).
Primeiro o passageiro informa e-mail e senha (`POST /auth/login`). Em seguida,
digita o código de 8 caracteres (letras maiúsculas e números) que recebeu por
e-mail (`POST /auth/mfa`). O campo do código usa teclado de texto e passa as
letras para maiúsculas, e a tela permite reenviar o código. A tela de login
mostra o aviso "Sistema acadêmico (PIM IV - UNIP). Todos os dados são
fictícios.". As mensagens de erro são as da API, já em português. O app é
só para passageiros: quem entra com uma conta de funcionário é desconectado
com o aviso de usar o sistema Web.

**Onde a sessão fica guardada.** Os tokens são JWT em cookies, sem header
`Authorization: Bearer` (ADR-0002). O app usa o cliente HTTP `dio` com
`dio_cookie_manager` e `cookie_jar` (`PersistCookieJar`), que guarda os
cookies em uma pasta privada do app (`getApplicationSupportDirectory`, do
`path_provider`; SEG-20). O backup automático do Android fica desligado, para
os cookies não saírem do aparelho.

**Sessão de 3 dias.** Ao abrir, o app confere se existe sessão guardada
(`GET /passageiros/me`). Quando a API responde 401, o app chama
`POST /auth/refresh` uma vez e repete o pedido. Se o refresh também falhar,
volta para o login com o aviso de sessão expirada. O botão Sair chama
`POST /auth/logout` e apaga os cookies do app, mesmo sem internet (SEG-23).

**Certificado HTTPS.** No desenvolvimento, a API usa o certificado local do
.NET, que o emulador não reconhece. O app aceita esse certificado só no modo
debug e só para `10.0.2.2` e `localhost`; a versão de entrega não tem essa
exceção (SEG-21).

**Cadastro de passageiro (item 8, feito em 02/11/2026).** A tela de login
leva para "Criar conta". Os campos são: nome completo (como no documento),
nome social (opcional, RN-20), CPF com máscara `000.000.000-00` (a API
confere só o formato e a repetição, RN-13), e-mail, senha de 14 a 64
caracteres (ADR-0002) e a repetição da senha. Não existe campo de raça,
etnia ou religião (RN-21). O app envia `POST /auth/cadastro`, que sempre
responde a mesma mensagem, exista ou não o e-mail ou o CPF, para não revelar
quem já tem conta. A conta fica `Pendente` até o segundo fator: o passageiro
digita o código de 8 caracteres recebido por e-mail
(`POST /auth/cadastro/confirmar`) e já entra logado, com o nome social na
tela quando houver. O código pode ser reenviado
(`POST /auth/codigo/reenviar` com o e-mail). O botão "voltar" do Android, no
cadastro e no código, volta para o login.

## Sincronização de dados

**Mínimo obrigatório** (backlog item 22, decidido em 12/10/2026): o app busca
os dados de novo ao abrir cada tela e quando o usuário puxa a tela para baixo
(pull-to-refresh), principalmente no status do voo.

**Feito em 02/11/2026 (voos):** a lista de voos e o detalhe do voo buscam os
dados ao abrir e ao puxar para baixo. Testado no emulador: com a tela do
SKY-1003 aberta, o status foi mudado pela API (perfil Operações, dados
fictícios) de `Atrasado` para `Embarque`, e o app mostrou o novo status
depois de puxar a tela para baixo. As datas chegam em UTC e o app mostra o
horário de Brasília.

**Feito em 02/11/2026 (reservas):** a aba Minhas reservas busca de novo
toda vez que é aberta e ao puxar para baixo; depois de reservar, o detalhe
do voo recarrega e mostra um lugar livre a menos.

## Reserva pelo app (item 10)

O passageiro reserva para si mesmo no detalhe do voo. O botão Reservar só
aparece quando o voo aceita reserva (RN-04: `Programado` ou `Atrasado`, com
partida no futuro; RN-05: com lugar livre); a API confere tudo de novo. O
passageiro escolhe a forma de pagamento (Pix, Cartão de crédito ou Cartão de
débito, todas fictícias, sem dado de cartão) e vê o valor, que é o preço
base da rota (RN-07, valor fictício). Uma segunda reserva no mesmo voo é
recusada com a mensagem da API (RN-06).

Em Minhas reservas, cada reserva mostra voo, rota, partida, valor, forma de
pagamento e status. O botão Cancelar aparece nas reservas `Confirmada`, sem
check-in e antes da partida, e pede confirmação. O prazo de 24 h (RN-08) é
conferido pela API: com menos de 24 h, o app mostra a mensagem dela, que
orienta a falar com o atendimento. Testado no emulador com a passageira
fictícia Ana Teste Souza: reserva do SKY-1002, segunda reserva recusada,
cancelamento do SKY-1006 recusado (menos de 24 h) e do SKY-1001 aceito.

**Evolução futura (não feita):** atualizar o status do voo sozinho de tempos
em tempos (ex: a cada 30 segundos na tela de detalhe) e guardar a última
consulta para ver sem internet. O mínimo do item 22 já cobre o uso do app.

## Integração com APIs

Todas com o prefixo `/api/v1` (no emulador, `https://10.0.2.2:5001/api/v1`).
Situação em 02/11/2026:

- `POST /auth/login` - 1º passo do login (e-mail e senha).
- `POST /auth/mfa` - 2º passo do login (código de 8 caracteres).
- `POST /auth/codigo/reenviar` - reenviar o código (login ou cadastro).
- `POST /auth/refresh` - renovar a sessão ao receber 401.
- `POST /auth/logout` - Sair.
- `POST /auth/cadastro` - criar a conta de passageiro (fica `Pendente`).
- `POST /auth/cadastro/confirmar` - ativar a conta com o código.
- `GET /passageiros/me` - voltar a sessão ao abrir o app (nome e nome social).
- `GET /voos` - lista de voos com filtros (origem, destino, data) e páginas.
- `GET /voos/{id}` - detalhe e status do voo (rota, aeronave, horários,
  preço, lugares livres).
- `POST /reservas` - o passageiro reserva para si (`{ vooId,
  formaPagamento }`, sem `passageiroId`: a API usa o do token).
- `GET /reservas/minhas` - lista de Minhas reservas, com páginas.
- `POST /reservas/{id}/cancelar` - cancelar a reserva (RN-08).

## Aviso de direitos e cultura do destino (itens 16 e 17)

**Aviso de direitos (item 16, RN-18), feito em 02/11/2026.** No detalhe do
voo, quando o status é `Atrasado` ou `Cancelado`, o app mostra um quadro com
os direitos do passageiro da Resolução ANAC nº 400/2016 (AGÊNCIA NACIONAL DE
AVIAÇÃO CIVIL, 2016, R03). Com atraso: comunicação a partir de 1 hora,
alimentação a partir de 2 horas, hospedagem e traslado a partir de 4 horas e,
acima de 4 horas, a escolha entre reacomodação, reembolso ou outro transporte.
Com cancelamento: a escolha entre reacomodação, reembolso ou outro transporte
e a mesma assistência enquanto espera. O texto é fixo no app; o que muda é
quando aparece. Testado no emulador com o SKY-1005 (`Cancelado`, dados
fictícios) e em testes automáticos para `Atrasado`.

**Cultura do destino (item 17, RN-19), parte do app feita em 02/11/2026.** O
detalhe do voo mostra a seção "Cultura de <cidade>" quando a API manda o
campo `culturaDestino` (`GET /voos/{id}`); sem texto, a seção não aparece. Os
textos ainda não existem: quem escreve é o Administrativo pelo Web, e as rotas
`POST`/`PUT /destinos` são "se der tempo" na API. Até lá, o app fica pronto
para mostrar o texto assim que ele for cadastrado.

## Segurança do app (SEG-20 a SEG-25)

Checklist em `docs/10-seguranca.md`, seção 3.2. Os itens correspondem às categorias
MASVS-STORAGE e MASVS-NETWORK do padrão OWASP MASVS (OWASP FOUNDATION,
2026, R81). Conferido pelo Vinícius
(3ª pessoa) em 02/11/2026, com o app pronto. Resultado para o Alexandre
(2ª pessoa) passar para a seção 5 do `docs/10` (arquivo da área Web):

| Item | Como foi conferido | Resultado |
|---|---|---|
| SEG-20 | Código: `PersistCookieJar` em `getApplicationSupportDirectory`; no emulador, a pasta `files/cookies` com permissão só do app (`drwx------`); `allowBackup="false"` no `AndroidManifest.xml` | OK |
| SEG-21 | `badCertificateCallback` só existe dentro de `if (!kDebugMode) return;` e só para `10.0.2.2` e `localhost` | OK |
| SEG-22 | Busca por senha, chave, token e URL com senha nos arquivos `.dart` | OK (nada encontrado) |
| SEG-23 | No emulador: Sair, fechar e abrir o app -> volta para o login; pasta de cookies vazia | OK |
| SEG-24 | Busca por `print(`, `debugPrint(` e `log(` em `lib/` | OK (nenhum) |
| SEG-25 | `flutter pub outdated`: `dio`, `dio_cookie_manager`, `cookie_jar`, `path_provider` e `provider` na última versão; só `cupertino_icons` (ícones) tem versão nova | OK |

### Teste pelo OWASP e correções (02/11/2026)

O app foi testado pelos 10 riscos do OWASP Mobile Top 10 (OWASP FOUNDATION,
2024, R82) e pelos 24 controles do MASVS (R81), só com testes: APK de
entrega e de desenvolvimento no emulador, contra a API local e com dados
fictícios. Nenhuma vulnerabilidade grave. No perfil básico (MAS-L1), as 4
lacunas de esforço baixo foram corrigidas no mesmo dia:

| Lacuna | Correção | Como foi conferido |
|---|---|---|
| APK de entrega assinado com a chave de debug (M7, M8) | Chave própria (RSA 2048), guardada fora do repositório; o `build.gradle.kts` lê um `key.properties` que o Git ignora e volta à chave de debug quando ele não existe (GOOGLE, 2026, R83) | `apksigner`: certificado "SkyCrew App (ficticio)" |
| Código sem ofuscação (M7) | Build de entrega com `--obfuscate --split-debug-info` (R84) | Nomes de classes do app sumiram do binário |
| Tela podia ser capturada (STORAGE-2, PLATFORM-3) | `FLAG_SECURE` no APK de entrega (R85); no de desenvolvimento a captura continua liberada para os prints do relatório | Captura do APK de entrega sai preta; o sistema marca a janela como `SECURE` |
| Sem aviso de privacidade (PRIVACY-3, M6) e e-mail do login com correção automática (PLATFORM-3) | Tela "Sobre e privacidade" (login e tela inicial) com os dados usados, os não coletados, onde ficam e os direitos da LGPD (BRASIL, 2018, R01); `autocorrect: false` no e-mail | 3 testes automáticos novos (38 no total) e emulador |

Ficam como evolução futura: fixação de certificado (NETWORK-2, faz sentido
com a API na nuvem), cookies cifrados com o Android Keystore (STORAGE-1 no
nível L2), tela "Meus dados" para editar ou excluir a conta (PRIVACY-4) e as
proteções de resistência a engenharia reversa (perfil MAS-R).
