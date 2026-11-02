# ADR 0003 - Método de MFA e Sessão

**Status:** Aceito (decidido em 12/10/2026)
**Data:** 12/10/2026
**Responsável:** Alexandre (2ª pessoa) + Vinícius (3ª pessoa) -> Decidido por Alexandre, Vinícius revisa

**Referência de segurança:** OWASP, *Multifactor Authentication Cheat Sheet*
(https://cheatsheetseries.owasp.org/cheatsheets/Multifactor_Authentication_Cheat_Sheet.html,
consultado em 12/10/2026). As regras marcadas com **(OWASP)** vêm dessa
referência.

## Contexto

O ADR-0002 decidiu JWT em cookies, mas deixou em aberto o segundo fator da
autenticação multifator (MFA) e como funciona a sessão depois do login. O
mesmo segundo fator também valida a conta nova do passageiro, criada pelo app
(RN-14). Sem esta decisão, o contrato de API (`docs/api-contract.md`) não
fecha, e o Web e o Mobile não conseguem fazer a tela de login.

## Decisão

### 1. Segundo fator: código enviado por e-mail

- **Formato:** 8 caracteres com letras maiúsculas e números (ex fictício:
  `K7XM4QPR`). Não usa caracteres que se confundem (`0`, `O`, `1`, `I`, `L`):
  sobram 31 símbolos, cerca de 850 bilhões de combinações. O usuário pode
  digitar em maiúsculas ou minúsculas. **(OWASP: 8 caracteres ou mais.)**
- **Geração:** gerador aleatório seguro do .NET
  (`System.Security.Cryptography.RandomNumberGenerator`), nunca `Random`.
  **(OWASP)**
- **Validade:** 10 minutos (valor fictício, RN-14). **(OWASP: vida curta.)**
- **Uso único:** o código é invalidado assim que é aceito. **(OWASP)**
- **Reenvio:** gera um código novo e invalida o anterior. No máximo 3 reenvios
  por código pedido (valor fictício). **(OWASP)**
- **Tentativas:** depois de 5 códigos errados seguidos (valor fictício), a
  conta fica `Bloqueado` por 15 minutos (RN-15). **(OWASP: limite rígido de
  tentativas.)**
- **Armazenamento:** só o hash do código, com HMAC-SHA256 e uma chave secreta
  do servidor. O código nunca aparece em log nem fica salvo em texto. **(OWASP)**
- **Envio no ambiente local:** o projeto roda só local (ver
  `docs/pendencias.md`, item 6), então os e-mails vão para uma caixa de e-mail
  falsa local, ex: smtp4dev ou Mailpit (servidor SMTP que só mostra os e-mails
  numa página, sem enviar nada de verdade). Todos os e-mails de teste são
  fictícios.

### 2. Quando o código é pedido

- **Em todo login**, para todos os perfis (passageiros e funcionários).
  **(OWASP: MFA no login e para todos os usuários, principalmente os de
  maior privilégio.)**
- **Na confirmação da conta nova** (cadastro pelo app e primeiro acesso de
  funcionário).
- **Em ações sensíveis, mesmo com a sessão aberta:** trocar a senha e trocar
  o e-mail. A sessão aberta não basta, porque pode ter sido roubada. **(OWASP)**
- **Web e Mobile pedem igual**, porque os dois usam a mesma API. **(OWASP:
  todos os caminhos de login exigem MFA, inclusive APIs e apps.)**

### 3. Sessão: o usuário só faz login de novo depois de sair

- O `access_token` (JWT) dura 15 minutos e é renovado sozinho pelo
  `refresh_token`, sem o usuário perceber (ADR-0002).
- O `refresh_token` dura 3 dias **e é trocado por um novo a cada uso**
  (rotação). Assim, quem usa o sistema pelo menos uma vez a cada 3 dias não
  precisa fazer login de novo. O login (com senha e código) só volta quando o
  usuário sai (logout) ou fica mais de 3 dias sem usar.
- O `refresh_token` é um valor aleatório de 256 bits, guardado no banco só
  como hash (tabela `RefreshToken`). No logout, ele é cancelado de verdade.
- Se um `refresh_token` já trocado ou cancelado for usado de novo (sinal de
  roubo), todos os tokens daquele usuário são cancelados e ele precisa fazer
  login de novo.
- **Só uma renovação por vez no cliente** (decidido em 12/10/2026): quando o
  `access_token` vence, a tela costuma disparar várias chamadas ao mesmo
  tempo, e todas recebem 401. O Blazor e o app Flutter fazem **uma única**
  chamada a `/auth/refresh`; as outras chamadas esperam ela terminar e são
  repetidas com o token novo. Sem isso, a segunda renovação usaria o token
  já trocado e cairia na regra acima, deslogando o usuário.

### 4. Cookies

| Cookie | O que guarda | Validade | Caminho |
|---|---|---|---|
| `mfa_pendente` | Identificador aleatório da etapa entre a senha e o código | 10 minutos | `/api/v1/auth` |
| `access_token` | JWT com `sub` (Id do usuário), `perfil`, `exp` e `jti` | 15 minutos | `/` |
| `refresh_token` | Valor aleatório (hash no banco) | 3 dias, renovado a cada uso | `/api/v1/auth` |

Todos com `Secure`, `HttpOnly` e `SameSite=Lax` (ADR-0002).

### 5. Avisos ao usuário

- Quando alguém erra o código ou a conta é bloqueada, o usuário recebe um
  e-mail com a data, a hora e o dispositivo (navegador ou app) da tentativa,
  sugerindo trocar a senha se não foi ele. **(OWASP)**
- Quando o e-mail da conta é trocado, o e-mail antigo recebe um aviso.
  **(OWASP: avisar por outro canal quando um fator muda.)**
- As mensagens de erro de login são sempre genéricas e não dizem se o e-mail
  existe (`docs/api-contract.md`, "Formato de erros").

### 6. Recuperação de acesso

Se o usuário perder o acesso ao e-mail, a recuperação é um processo da empresa,
fora do sistema: o Atendimento confere a identidade da pessoa com um documento,
e o Administrador (TI) troca o e-mail da conta. **(OWASP: recuperação com
verificação rigorosa de identidade, sem criar um atalho para pular o MFA.)**

## Alternativas consideradas

- App autenticador (TOTP) - descartado: o cadastro precisaria de uma etapa com
  QR code, o passageiro teria que instalar outro app, e o código não prova que
  o e-mail é dele.
- SMS - descartado: cada mensagem custa dinheiro, e a OWASP desaconselha SMS
  para sistemas com dados pessoais.
- Código de 6 números - descartado: a OWASP recomenda 8 caracteres ou mais.
- "Lembrar este dispositivo" (pedir o código só em dispositivo novo) -
  descartado: com o refresh token renovado a cada uso, o usuário já quase não
  faz login, e pedir sempre é mais simples e mais seguro.
- Refresh token como JWT - descartado: um JWT não pode ser cancelado no
  logout antes de vencer.

## Riscos aceitos

- **O e-mail é um fator fraco:** a OWASP avisa que o código por e-mail é tão
  seguro quanto a conta de e-mail do usuário. O risco foi aceito por ser o
  método mais simples nas duas plataformas e o único que também valida o
  cadastro. Evolução futura: app autenticador (TOTP) ou passkeys (FIDO2).

## Consequências

- **Web/API (Alexandre):** rotas de autenticação em `docs/api-contract.md`;
  geração e hash do código, rotação do refresh token e envio de e-mail para a
  caixa falsa local.
- **Mobile (Vinícius):** telas de login, código e confirmação de conta; o
  cliente HTTP guarda e reenvia os cookies (pacote ainda a escolher, ADR-0002)
  e faz só uma renovação por vez (ex: um interceptador do `dio` com uma trava
  que segura as outras chamadas enquanto o refresh acontece).
- **Web (Alexandre):** no Blazor, o mesmo controle de uma renovação por vez,
  num `DelegatingHandler` do `HttpClient`.
- **Banco (Isaak):** tabelas `RefreshToken` (UsuarioId, TokenHash, CriadoEm,
  ExpiraEm, RevogadoEm, SubstituidoPorId) e `CodigoVerificacao` (UsuarioId,
  CodigoHash, Finalidade, ExpiraEm, Tentativas, Reenvios, UsadoEm); a
  `Finalidade` é um destes valores: `Login`, `Cadastro`, `PrimeiroAcesso`,
  `TrocarSenha`, `TrocarEmail`.
- **DevOps (Vinícius):** subir a caixa de e-mail falsa local junto com a API e
  o banco.
- **Relatório:** este ADR cobre a parte de MFA e segurança das Etapas 4 e 5,
  com a OWASP nas Referências.

## Conferência com o código (02/11/2026)

Feita pelo Alexandre (2ª pessoa), no lugar do Isaak (4ª pessoa), com o Claude,
comparando este ADR com o código em `web/src/`, `mobile/` e `database/`. As
regras do código e da sessão foram seguidas e testadas (SEG-06 a SEG-10):
código de 8 caracteres com 31 símbolos gerado pelo `RandomNumberGenerator`,
hash HMAC-SHA256, 10 minutos, uso único, até 3 reenvios, rotação do
`refresh_token` e cancelamento de todos os tokens quando um antigo é usado de
novo, e uma renovação por vez no Web (`ApiCredenciaisHandler`) e no app
(interceptador do `dio`). Diferenças:

- **Bloqueio por tentativas (seção 1):** é temporário. Depois de 5 senhas ou
  5 códigos errados, o campo `Usuario.BloqueadoAte` recebe agora + 15 minutos
  e o `Status` continua `Ativo`. O status `Bloqueado` é só o bloqueio manual
  feito pelo Administrador (tela Administração).
- **Avisos por e-mail (seção 5) e código nas ações sensíveis (seção 2): não
  foram feitos.** O aviso de código errado ou conta bloqueada, o aviso ao
  e-mail antigo e o código para trocar senha ou e-mail são do item 23 do
  backlog ("se der tempo"). No relatório, entram como evolução futura. As
  mensagens genéricas de erro foram feitas.
- **Caixa de e-mail falsa:** foi escolhido o Mailpit (`v1.32.0`); o smtp4dev
  não é usado.
- **Mobile:** o pacote foi escolhido pelo Vinícius (3ª pessoa) em 02/11/2026:
  `dio` + `dio_cookie_manager` + `cookie_jar` (ADR-0002).
