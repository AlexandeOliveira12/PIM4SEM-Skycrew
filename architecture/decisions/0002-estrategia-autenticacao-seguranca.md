# ADR 0002 - Autenticação e Segurança

**Status:** Aceito (decidido em 20/09/2026)
**Data:** 20/09/2026
**Responsável:** Isaak (4ª pessoa) -> Feito por Alexandre

## Contexto

O sistema precisa de um mecanismo de autenticação compartilhado entre Web
(Blazor) e Mobile (Flutter), consumindo a mesma API. A escolha precisa ser
decidida cedo porque afeta o contrato de API (docs/api-contract.md) e como
Alexandre (Web) e Vinícius (Mobile) implementam login e chamadas autenticadas.

## Decisão

- **JWT Assinado via server-side** para autenticação entre cliente e API.
- **Cookies** com as flags de segurança habilitadas:
  - `Secure=True` (só trafega em HTTPS)
  - `HttpOnly=True` (não acessível via JavaScript, mitiga XSS)
  - `SameSite=Lax`
- **Padrão único:** Web e Mobile usam o mesmo mecanismo (JWT em cookie). Não
  usar o header `Authorization: Bearer` em nenhum cliente.
- **Cookies no app** (decidido pelo Vinícius, 3ª pessoa, em 02/11/2026): o
  cliente HTTP `dio` com o `dio_cookie_manager` guarda e reenvia os cookies
  sozinho, e o `cookie_jar` (`PersistCookieJar`) salva os cookies na pasta
  privada do app (`getApplicationSupportDirectory`, do `path_provider`),
  que outro app não lê (SEG-20). O backup automático do Android fica
  desligado (`allowBackup="false"`), para os cookies não irem para a nuvem
  do Google. No logout, todos os cookies do app são apagados, mesmo sem
  internet (SEG-23). Referências: R31, R32, R60 e R61.
- **Validade:** o JWT dura 15 minutos. O refresh token (que renova o login sem
  pedir a senha de novo) dura 3 dias.
- **Refresh token, nome dos cookies e MFA:** decididos no ADR-0003 (12/10/2026):
  refresh token aleatório guardado como hash no banco, trocado a cada uso e
  cancelado no logout; cookies `mfa_pendente`, `access_token` e
  `refresh_token`.
- **Cadastro de passageiro:** o app cria a conta por um endpoint público. A conta
  só é ativada depois da validação por segundo fator, sempre.
- **Erros:** a API nunca devolve stack trace nem detalhe interno ao cliente. O
  formato está em `docs/api-contract.md`.

## Armazenamento de senhas

**Decidido em 26/10/2026 pelo Alexandre.** Base: OWASP Password Storage
Cheat Sheet.

### O que é

A senha nunca é guardada. O banco guarda só um **hash**: um texto calculado a
partir da senha, que não dá para transformar de volta na senha. No login, a
API calcula o hash da senha digitada do mesmo jeito e compara.

Para isso, a API usa a classe `PasswordHasher<Usuario>`, do próprio ASP.NET
Core (namespace `Microsoft.AspNetCore.Identity`). Ela já vem com o ASP.NET
Core, então não precisa instalar pacote de fora nem usar o resto do ASP.NET
Core Identity (as telas e tabelas do Identity não são usadas; a tabela é a
nossa `Usuario`).

### Como ela protege

- **Algoritmo PBKDF2 com HMAC-SHA512.** É um algoritmo feito para senhas:
  ele repete o cálculo muitas vezes de propósito, para deixar lento quem
  tentar adivinhar senhas em massa a partir de um banco vazado.
- **210.000 repetições** (valor recomendado pelo OWASP para PBKDF2-HMAC-SHA512).
  O padrão da classe é 100.000; a API configura o valor maior (código
  abaixo).
- **Salt aleatório de 16 bytes por senha.** O salt é um valor sorteado que
  entra no cálculo. Por isso, duas pessoas com a mesma senha têm hashes
  diferentes, e tabelas prontas de senhas comuns não funcionam.
- **Comparação segura.** `VerifyHashedPassword` compara em tempo constante
  (não dá para descobrir a senha medindo quanto tempo a resposta demora).

### O que fica gravado em `Usuario.SenhaHash`

Um texto em base64 com 84 caracteres (cabe no `nvarchar(256)` do
`docs/07`). Dentro dele vão, em ordem: a versão do formato, o algoritmo, o
número de repetições, o tamanho do salt, o salt e o hash (32 bytes). Como o
número de repetições fica gravado junto, dá para aumentar esse número no
futuro sem quebrar as senhas antigas.

### Como usar no código

```csharp
// Program.cs da API
builder.Services.Configure<PasswordHasherOptions>(o => o.IterationCount = 210_000);
builder.Services.AddSingleton<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();

// Criar ou trocar a senha (cadastro, primeiro acesso, troca de senha)
usuario.DefinirSenhaHash(_hasher.HashPassword(usuario, senhaDigitada));

// Login
var resultado = _hasher.VerifyHashedPassword(usuario, usuario.SenhaHash, senhaDigitada);
if (resultado == PasswordVerificationResult.Failed)
{
    // 401 genérico ("Credenciais inválidas.") e conta 1 tentativa errada (RN-15)
}
if (resultado == PasswordVerificationResult.SuccessRehashNeeded)
{
    // hash antigo (ex: menos repetições): gerar um novo e salvar
    usuario.DefinirSenhaHash(_hasher.HashPassword(usuario, senhaDigitada));
}
```

### Regras

- Só a camada Services (ex: `AuthService`) chama o `PasswordHasher`. O
  Repository só lê e grava a coluna.
- `SenhaHash` nunca sai da API: nenhum objeto de resposta tem esse campo.
- A senha digitada nunca vai para log, mensagem de erro ou banco (ADR-0003).
- Nada de hash feito no SQL (ex: `HASHBYTES`) nem algoritmo escrito à mão.
- **Usuários de teste:** o hash é gerado pela própria API, ao carregar os
  dados de teste em modo de desenvolvimento, ou gerado uma vez com o
  `PasswordHasher` e colado no SQL de carga. A senha de teste é fictícia (ex:
  `TesteSkyCrew@2026`, senha fictícia de teste com 17 caracteres) e fica anotada só no
  `.env.exemplo` ou no `docs/10-seguranca.md`, nunca em tela.
- **Regra de senha** (decidida pelo Alexandre em 26/10/2026): mínimo de 14
  e máximo de 64 caracteres. Aceita qualquer caractere, inclusive espaço e
  acento. Não obriga maiúscula, número ou símbolo (recomendação do OWASP
  Authentication Cheat Sheet). Quem confere é a API (resposta 400 com
  `{ "mensagem": "A senha precisa ter de 14 a 64 caracteres." }`); o Web e o
  app mostram a mesma regra no formulário. Vale para `/auth/cadastro`,
  `/auth/primeiro-acesso` e `/auth/senha`.
- Verificação: `docs/10-seguranca.md`, SEG-14 (tamanho da senha) e SEG-18 (hash).

### Alternativas descartadas

- **SHA-256 simples (com ou sem salt):** rápido demais. Um banco vazado
  seria quebrado em pouco tempo.
- **bcrypt ou Argon2 com pacote de fora:** também são seguros, mas exigem um
  pacote a mais. O `PasswordHasher` já vem no ASP.NET Core, o OWASP aceita o
  PBKDF2, e o projeto já usa .NET em tudo.
- **ASP.NET Core Identity completo:** traz tabelas e telas próprias que não
  batem com o modelo do `docs/07` nem com o MFA do ADR-0003.

## Alternativas consideradas

- Cookies no Web e `Authorization: Bearer` no Mobile - descartado: seriam dois
  mecanismos de autenticação para manter e testar. Decisão: padronizar em um só.
- `Authorization: Bearer` para todos - descartado: o Web perderia a proteção do
  `HttpOnly`.
- Sessão tradicional no servidor - descartada: a API passaria a guardar
  estado, o que contraria o ADR-0005 (API sem estado e escalável).
- OAuth com provedor externo (ex: login com Google) - descartado: depende de
  serviço de fora (o projeto é todo local), não faz o cadastro próprio com CPF
  e é complexo demais para o prazo.

## Consequências

- O contrato de API (docs/api-contract.md) precisa detalhar o fluxo de login
  e como o token/cookie é entregue e renovado.
- Web (Alexandre) precisa configurar o cliente HTTP para lidar com cookies
  HttpOnly corretamente.
- Mobile (Vinícius) precisa configurar o cliente HTTP do Flutter para guardar e
  reenviar os cookies, já que o app não é um navegador e isso não vem pronto.
  No app, `HttpOnly` e `SameSite` não têm efeito (são proteções de navegador). A
  proteção vem do HTTPS (`Secure`) e do armazenamento privado do app.
- DevOps (Vinícius) precisa garantir HTTPS obrigatório em todo ambiente
  (Secure só funciona sobre HTTPS).

## Conferência com o código (02/11/2026)

Feita pelo Alexandre (2ª pessoa), no lugar do Isaak (4ª pessoa), com o Claude,
comparando este ADR com o código em `web/src/`, `mobile/` e `database/`. A
decisão foi seguida (cookies `Secure`, `HttpOnly` e `SameSite=Lax`, nada de
`Bearer`, `PasswordHasher` com 210.000 repetições, SEG-02, SEG-03 e SEG-18
testados). Diferenças de texto:

- **Exemplo de código corrigido acima:** desde 27/10/2026 (ajuste aos padrões
  de PANET) a entidade `Usuario` tem `private set`, então o hash é gravado
  pelo método `usuario.DefinirSenhaHash(...)`, e não mais por
  `usuario.SenhaHash = ...`. O `PasswordHasher` é registrado com
  `AddSingleton` (não guarda nada entre um uso e outro), e não `AddScoped`.
- **`/auth/senha`:** citada na regra de senha, é do item 23 do backlog
  ("se der tempo") e ainda não existe. Hoje a regra de 14 a 64 caracteres vale
  para `/auth/cadastro` e `/auth/primeiro-acesso`.
