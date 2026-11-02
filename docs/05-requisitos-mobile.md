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
  **(se der tempo, backlog item 11, corte de 26/10/2026)**
- Cartão de embarque digital (gerado depois do check-in) **(se der tempo,
  item 11)**
- Aviso de direitos do passageiro quando o voo fica Atrasado ou Cancelado
  (incluído em 12/10/2026, vindo do `docs/03`) **(se der tempo, item 16,
  corte de 26/10/2026)**
- Cultura do destino: texto curto sobre a cultura da cidade de destino,
  mostrado nos detalhes do voo (incluído em 12/10/2026, vindo do `docs/03`)
  **(se der tempo, backlog item 17)**

## Fluxo de navegação

_(mostrar o caminho do usuário entre as telas do app, um passo por linha ou em
um diagrama, ex: "Login -> Consulta de voo -> Status do voo")_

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

**Cadastro de passageiro (item 8).** _(escrever quando a tela ficar pronta:
os campos, o código de confirmação e as respostas genéricas da API, ex:
"nome, nome social opcional (RN-20), CPF, e-mail e senha; depois o código
de 8 caracteres em `POST /auth/cadastro/confirmar`")_

## Sincronização de dados

**Mínimo obrigatório** (backlog item 22, decidido em 12/10/2026): o app busca
os dados de novo ao abrir cada tela e quando o usuário puxa a tela para baixo
(pull-to-refresh), principalmente no status do voo.

_(escrever as melhorias, se der tempo, ex: "atualiza o status do voo a cada 30
segundos" ou "guarda a última consulta para ver sem internet")_

## Integração com APIs

_(listar as rotas da API que o app usa e para que cada uma serve, uma por linha,
ex: "GET /api/v1/voos/{id}/status - mostra o status na tela de status do voo".
Ver docs/api-contract.md)_
