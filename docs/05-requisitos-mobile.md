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

Checklist em `docs/10-seguranca.md`, seção 3.2. Conferido pelo Vinícius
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
