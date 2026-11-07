# Segurança da Aplicação

**Responsável:** Alexandre (2ª pessoa) coordena e junta os resultados. Cada
frente roda as verificações dela: Web e API (Alexandre), Mobile e
infraestrutura (Vinícius), banco (Isaak). A Laura confere os dados fictícios
nos textos e nas figuras do relatório.
**Criado em:** 26/10/2026 (backlog item 25, obrigatório)
**Base:** OWASP Top 10 (2021), OWASP API Security Top 10 (2023) e OWASP
Multifactor Authentication Cheat Sheet. As medidas já decididas estão nos
ADRs 0002, 0003, 0004 e 0005 e no `docs/api-contract.md`. Este arquivo não
cria regra nova de autenticação: ele junta tudo em um lugar e diz **como
verificar** cada medida.

> **Quando verificar:** cada frente roda as verificações da parte dela assim
> que a funcionalidade fica pronta (faz parte de "pronto"). Rodada completa de
> todo o checklist em **31/10/2026**, antes da meta de 01/11. O resultado de
> cada verificação vai para a tabela "Resultados" no fim deste arquivo e vira
> texto do relatório.

---

## 1. Regra obrigatória: só dados fictícios

> ⚠️ **TODO DADO DO SISTEMA SKYCREW É FICTÍCIO.** A SkyCrew não existe.
> Nenhum nome, CPF, e-mail, telefone, prefixo de aeronave, número de voo,
> valor em reais ou senha pode ser de uma pessoa ou empresa real. Isso vale
> para o banco, os dados de teste, as telas, os prints, o relatório, os
> exemplos da API e os testes automáticos. Leis e normas citadas (LGPD,
> resoluções da ANAC, OWASP) continuam reais, porque são referências, não
> dados.

Motivo: além da regra do grupo (`CLAUDE.md`, seção "Dados fictícios"), usar
dado real em um sistema de teste é um risco de segurança e de LGPD. Um
vazamento do banco de teste não pode expor ninguém.

### Como montar cada tipo de dado

| Dado | Regra | Exemplo fictício |
|---|---|---|
| Nome de pessoa | Nome inventado com "Teste" no meio. Nunca nome de colega, professor ou famoso | `Ana Teste Souza` |
| CPF | Sequência de teste, um número por pessoa: `000.000.000-01`, `000.000.000-02`, ... até `000.000.000-99` (se precisar de mais, seguir com `000.000.001-00`). Esses números não passam na conta do dígito verificador, então **nunca** são CPF de uma pessoa real. No banco fica só com números (`00000000001`). Nunca usar gerador de CPF nem copiar CPF de documento ou da internet | `000.000.000-01` (CPF de teste) |
| E-mail | Só domínios reservados para teste (`.example`, `example.com`). Assim nenhum e-mail chega a uma pessoa real, mesmo se a caixa falsa falhar | `ana.teste@skycrew.example` |
| Telefone | DDD real, número com zeros | `(11) 90000-0001` |
| Prefixo de aeronave | `PR-SK` + 2 números. Prefixo real só tem letras, então o número garante que não é avião de verdade | `PR-SK01` (fictício) |
| Número de voo | Formato do contrato | `SKY-1001` |
| Valor em reais | Sempre com "(valor fictício)" no texto | `R$ 299,90 (valor fictício)` |
| Senha de teste | Só senhas criadas para o projeto, guardadas como hash. Nunca usar uma senha pessoal de alguém do grupo | `TesteSkyCrew@2026` (senha fictícia de teste, 17 caracteres; mínimo é 14, ADR-0002) |
| Código MFA, token | Gerados pelo sistema. Nos textos, só exemplo marcado como fictício | `K7XM4QPR` (fictício) |

### Onde o aviso tem que aparecer

- [x] **Telas do Web:** rodapé fixo em todas as páginas com o texto "Sistema
  acadêmico (PIM IV - UNIP). Todos os dados são fictícios."
- [x] **App:** o mesmo texto na tela de login e na tela "Sobre".
- [x] **Dados de teste do banco:** comentário no topo do arquivo de carga
  (ex: `-- DADOS FICTÍCIOS: nenhum dado pertence a pessoa ou empresa real`).
- [x] **`.env.exemplo`:** só valores fictícios, com o mesmo comentário no topo.
- [ ] **Relatório:** aviso na primeira vez que aparecer dado (tabela ou
  figura), e todo print de tela com "dados fictícios" na legenda (ex:
  "Figura 5 - Tela de reservas (dados fictícios)").
- [x] **E-mails enviados pelo sistema** (código MFA): rodapé "Mensagem de
  teste do sistema acadêmico SkyCrew (fictício)".

### Verificação antes de entregar

- [x] Procurar no repo domínios de e-mail reais (`gmail`, `hotmail`,
  `outlook`, `yahoo`, `uol`, `bol`). Só pode aparecer em texto de exemplo do
  que é proibido, como esta lista.
- [x] Conferir que todo valor em reais nos `docs/` tem "(valor fictício)" ou
  um aviso no início da tabela.
- [ ] Conferir cada print do relatório: nenhum dado real visível (inclusive
  e-mail logado no navegador, nome de usuário do Windows, abas abertas).

---

## 2. O que já está decidido (resumo)

| Área | Medida | Onde está decidido |
|---|---|---|
| Transporte | HTTPS obrigatório em todo ambiente | ADR-0002, ADR-0005 |
| Sessão | JWT de 15 min em cookie `Secure`, `HttpOnly`, `SameSite=Lax`; nada de token no JavaScript nem header `Bearer` | ADR-0002 |
| Sessão | Refresh token de 3 dias, trocado a cada uso, guardado como hash e cancelado no logout | ADR-0003 |
| Login | MFA por e-mail em todo login: código de 8 caracteres, 10 min, uso único, 5 erros bloqueiam | ADR-0003 |
| Login | Resposta 401 genérica ("Credenciais inválidas."), também para conta bloqueada | Contrato, "Erros" |
| Senhas | Guardadas só como hash, com o `PasswordHasher` do ASP.NET Core (PBKDF2-HMAC-SHA512, salt aleatório, 210.000 repetições) | ADR-0002, seção "Armazenamento de senhas" |
| Permissões | Perfil checado em toda rota (RN-16); registro de outra pessoa responde 404 | Contrato, RN-16 |
| Erros | Sem stack trace e sem detalhe interno na resposta | ADR-0002, contrato |
| Banco | EF Core com consultas parametrizadas; procedures nas regras críticas; auditoria de reservas com o usuário (`SESSION_CONTEXT`) | ADR-0004, `docs/07` |
| Dados pessoais | Sem raça, etnia ou religião no banco (LGPD) | RN-21 |
| Configuração | Senhas e chaves só em variável de ambiente (`.env`, fora do repo) | ADR-0005, `devops/CLAUDE.md` |

---

## 3. Checklist de verificações

Cada linha é um teste que alguém consegue rodar em poucos minutos. "Esperado"
é o que precisa acontecer para passar. Usar só as contas e os dados fictícios
da carga de teste.

### 3.1 API e Web - Alexandre

| ID | O que verificar | Como testar | Esperado |
|---|---|---|---|
| SEG-01 | HTTPS obrigatório | Abrir a API e o Web por `http://` | Redireciona para `https://` (ou recusa) |
| SEG-02 | Flags dos cookies | Navegador > DevTools > Application > Cookies, depois do login | `access_token` e `refresh_token` com `Secure`, `HttpOnly` e `SameSite=Lax` |
| SEG-03 | Rota sem login | Chamar rotas do contrato sem cookie (ex: `GET /api/v1/reservas`) | 401 em todas, menos as marcadas "Público" |
| SEG-04 | Perfil sem permissão | Logar como `Passageiro` e chamar uma rota de `Atendente` (ex: `GET /api/v1/passageiros`) | 403 |
| SEG-05 | Dado de outra pessoa (IDOR) | Logado como passageiro A, pedir `GET /api/v1/reservas/{id}` de uma reserva do passageiro B | 404 (não revela que existe) |
| SEG-06 | Força bruta na senha | Errar a senha 5 vezes seguidas | Login bloqueado por 15 min (RN), resposta 401 ou 429 genérica |
| SEG-07 | Força bruta no código MFA | Errar o código 5 vezes | Código cancelado, precisa pedir outro |
| SEG-08 | Código MFA vencido ou reusado | Usar o código depois de 10 min, ou usar o mesmo código 2 vezes | 401 |
| SEG-09 | Refresh token antigo | Guardar o `refresh_token`, renovar a sessão, depois mandar o antigo | 401 |
| SEG-10 | Logout | Fazer logout e tentar usar o `refresh_token` de antes | 401 |
| SEG-11 | SQL injection | Digitar `' OR 1=1 --` no e-mail do login e nos campos de busca | 400 ou 401; nenhum dado a mais na resposta; nenhum erro de SQL |
| SEG-12 | XSS | Cadastrar um nome `<script>alert(1)</script>` e abrir a tela que mostra esse nome | Aparece como texto. Proibido usar `MarkupString` com dado digitado pelo usuário |
| SEG-13 | Campo extra no cadastro (mass assignment) | No cadastro público, mandar também `"perfil": "Administrador"` | Campo ignorado; conta criada como `Passageiro` |
| SEG-14 | Validação no servidor | Mandar pela API (sem a tela) CPF com letras, e-mail sem `@`, valor negativo, senha com 13 caracteres | 400 com mensagem genérica |
| SEG-15 | Erro sem detalhe interno | Forçar um erro (ex: banco parado) e chamar uma rota | 500 com `{ "mensagem": "..." }`, sem stack trace |
| SEG-16 | CORS | Chamar a API com `Origin` diferente do Web | Navegador bloqueia; só a origem do Web é aceita com credenciais |
| SEG-17 | Nada sensível no log | Fazer login e ler o log da API | Sem senha, código MFA ou token no log |
| SEG-18 | Senha guardada como hash | Olhar a coluna `SenhaHash` da tabela `Usuario` e procurar `SenhaHash` nas respostas da API | Texto de 84 caracteres em base64 (formato do `PasswordHasher`); duas contas com a mesma senha têm hashes diferentes; `SenhaHash` nunca aparece na API |
| SEG-19 | Pacotes com falha conhecida | Rodar `dotnet list package --vulnerable` na API e no Web | Nenhum pacote com falha alta ou crítica |

### 3.2 Mobile - Vinícius

| ID | O que verificar | Como testar | Esperado |
|---|---|---|---|
| SEG-20 | Cookies guardados em pasta privada do app | Ver no código onde o cookie jar salva | Pasta privada do app (ex: `getApplicationSupportDirectory`), nunca armazenamento compartilhado |
| SEG-21 | Certificado HTTPS | Procurar `badCertificateCallback` no código | Só existe no modo debug (certificado local); nunca na versão de entrega |
| SEG-22 | Sem segredo no código | Procurar senha, chave ou URL com senha nos arquivos `.dart` | Nada encontrado |
| SEG-23 | Logout limpa a sessão | Fazer logout e fechar e abrir o app | Volta para o login; cookies apagados |
| SEG-24 | Nada sensível em `print`/log | Procurar `print(` e `debugPrint(` com senha, código ou cookie | Nada encontrado |
| SEG-25 | Pacotes desatualizados | Rodar `flutter pub outdated` | Sem pacote de rede ou de armazenamento muito desatualizado |

### 3.3 Banco de dados - Isaak

| ID | O que verificar | Como testar | Esperado |
|---|---|---|---|
| SEG-30 | Usuário da aplicação com pouca permissão | Ver as permissões do login que a API usa | Só leitura, escrita e `EXECUTE` nas procedures; nunca `sa`, `sysadmin` ou `db_owner` |
| SEG-31 | Procedures sem SQL montado por texto | Ler as procedures `usp_` | Nenhum `EXEC(@sql)` com texto vindo do usuário |
| SEG-32 | Auditoria de reservas | Criar e cancelar uma reserva | `ReservaLog` grava a mudança com o `UsuarioId` certo |
| SEG-33 | Sem dados proibidos (RN-21) | Ler o `schema.sql` | Nenhuma coluna de raça, etnia, religião ou origem |
| SEG-34 | Carga de teste fictícia | Ler o arquivo de dados de teste | Aviso de dados fictícios no topo; e-mails só `.example`; nomes com "Teste"; CPFs só da sequência `000000000NN` |

### 3.4 Infraestrutura - Vinícius

| ID | O que verificar | Como testar | Esperado |
|---|---|---|---|
| SEG-40 | `.env` fora do repo | Ver o `.gitignore` | `.env` ignorado; só o `.env.exemplo` existe no repo |
| SEG-41 | Senha do banco forte e só no `.env` | Procurar a senha do `sa` no `docker-compose.yml` | Vem de variável (`${...}`), não escrita no arquivo |
| SEG-42 | Banco não aberto para a rede | Ver as portas do `db` no `docker-compose.yml` | Porta presa em `127.0.0.1` (ex: `127.0.0.1:1433:1433`) ou sem porta publicada |
| SEG-43 | E-mail não sai da máquina | Fazer um login e ver a caixa falsa | O código chega só na caixa falsa local (`mail`) |
| SEG-44 | Versão fixa das imagens | Ler o `docker-compose.yml` | Toda imagem com a versão exata na tag; nenhuma com `latest` |

### 3.5 Dados fictícios - todos

| ID | O que verificar | Como testar | Esperado |
|---|---|---|---|
| SEG-50 | E-mails reais no repo | Buscar `gmail`, `hotmail`, `outlook`, `yahoo`, `uol`, `bol` em todos os arquivos, inclusive no `LOG.md` | Nenhum, fora a lista de proibidos deste arquivo. Nenhum dado pessoal de quem participa do projeto (só nome e papel) |
| SEG-51 | Aviso nas telas | Abrir o Web e o app | Aviso "Todos os dados são fictícios" visível (seção 1) |
| SEG-52 | Prints do relatório | Revisar cada figura | Só dados fictícios; legenda com "(dados fictícios)" |

---

## 4. Fora do escopo (evolução futura)

Entram no relatório como evolução futura, não como feito:

- Teste de invasão feito por profissional (pentest).
- Varredura automática com ferramenta (ex: OWASP ZAP) no pipeline.
- Limite de requisições por IP em todas as rotas (o obrigatório é só o limite
  de tentativas de login e de código).
- Firewall de aplicação (WAF) e proteções da nuvem planejada (ADR-0005).

---

## 5. Resultados

Preencher na rodada de 31/10/2026 (e quando cada frente testar a sua parte).
Uma linha por verificação.

| ID | Data | Quem testou | Passou? | Observação ou correção feita |
|---|---|---|---|---|
| SEG-01 | 02/11/2026 | Claude, a pedido do Alexandre | Sim | `http://localhost:5000` redireciona (307) para `https://` |
| SEG-02 | 02/11/2026 | Claude, a pedido do Alexandre | Sim | No navegador, `document.cookie` vem vazio depois do login: os tokens são `HttpOnly`. O Web guarda só `{ id, nome, perfil }` |
| SEG-03 | 02/11/2026 | Claude, a pedido do Alexandre | Sim | Sem cookie: 401. Token mandado no header `Authorization: Bearer`: 401 |
| SEG-04 | 02/11/2026 | Claude, a pedido do Alexandre | Sim | Matriz com os 7 perfis: 57 conferências, todas com o código esperado (403 onde o contrato não deixa). Perfil falsificado no `localStorage` abre só a "casca" da tela; a API recusa tudo (403) |
| SEG-05 | 02/11/2026 | Claude, a pedido do Alexandre | Sim | Passageiro pedindo ou cancelando reserva de outro: 404. `passageiroId` mandado pelo passageiro é ignorado |
| SEG-06 | 02/11/2026 | Claude, a pedido do Alexandre | Sim | Passageiro descartável fictício (Helena Teste Prado, 000.000.000-11): 5 senhas erradas dão 401; a 6ª, com a senha certa, também dá 401 "Credenciais inválidas.", a mesma resposta de um e-mail que não existe. No banco, `BloqueadoAte` = agora + 15 min (RN-15). Obs: na 1ª tentativa os pedidos bateram no limite de 20 por minuto do `/auth` (429) e o teste foi refeito depois de 1 minuto |
| SEG-07 | 02/11/2026 | Claude, a pedido do Alexandre | Sim | Passageiro descartável fictício (Igor Teste Lima, 000.000.000-12): 5 códigos errados dão 401; depois disso o código certo dá 401 "Código inválido ou vencido." e o login com a senha certa também é recusado (bloqueio de 15 min no banco) |
| SEG-08 | 02/11/2026 | Claude, a pedido do Alexandre | Sim | Reuso: o mesmo código com o mesmo desafio (`mfa_pendente`) dá 200 na 1ª vez e 401 na 2ª. Vencimento (10 min): coberto pelo teste automático `EntidadesTests` (código válido aos 9 min e recusado aos 10) |
| SEG-09 | 02/11/2026 | Claude, a pedido do Alexandre | Sim | Renovar a sessão troca o `refresh_token` (204). Mandar o antigo depois: 401 "Sessão encerrada.". E o reuso do antigo derruba também o novo (401), a proteção contra roubo de sessão do ADR-0003 |
| SEG-10 | 02/11/2026 | Claude, a pedido do Alexandre | Sim | Logout 204; o `refresh_token` de antes do logout dá 401 |
| SEG-11 | 02/11/2026 | Claude, a pedido do Alexandre | Sim | `' OR 1=1 --` na busca devolve lista vazia; `'; DROP TABLE Voo;--` no filtro não faz nada |
| SEG-12 | 02/11/2026 | Claude, a pedido do Alexandre | Sim | Modelo de aeronave com `<img src=x onerror=...>` aparece como texto; nada executa |
| SEG-13 | 02/11/2026 | Claude, a pedido do Alexandre | Sim | `PUT /funcionarios` com `email` e `usuarioId` a mais: campos ignorados |
| SEG-14 | 02/11/2026 | Claude, a pedido do Alexandre | Sim | 400 para modelo com 61 caracteres, capacidade 1001, página com 1000 itens, status ou forma de pagamento inventados, chegada antes da partida, senha de 13 caracteres. **Defeito achado e corrigido:** num computador em português o limite do preço base (`99999999.99`) não era lido e a criação de rota dava 500; corrigido na API e no Web, com teste automático |
| SEG-15 | 02/11/2026 | Claude, a pedido do Alexandre | Sim | O 500 do defeito acima veio só com `{ "mensagem": "Erro interno..." }`, sem detalhe |
| SEG-16 | 02/11/2026 | Claude, a pedido do Alexandre | Sim | Origem estranha: sem `Access-Control-Allow-Origin`. Origem do Web: aceita |
| SEG-17 | 02/11/2026 | Claude, a pedido do Alexandre | Sim | Log da API sem a senha de teste e sem token JWT |
| SEG-18 | 02/11/2026 | Claude, a pedido do Alexandre | Sim | Coluna `SenhaHash`: 84 caracteres no formato do `PasswordHasher`; as 14 contas do banco local (todas com a mesma senha fictícia de teste) têm hashes diferentes (salt aleatório). `GET /passageiros/me` e `GET /passageiros` (atendente) não trazem nenhum campo de senha ou hash |
| SEG-19 | 02/11/2026 | Claude, a pedido do Alexandre | Sim | `dotnet list package --vulnerable` no Web: nenhum |
| SEG-20 | 02/11/2026 | Vinícius (3ª pessoa) | Sim | `PersistCookieJar` em `getApplicationSupportDirectory`; no emulador, pasta `files/cookies` só do app (`drwx------`); `allowBackup="false"` no `AndroidManifest.xml` |
| SEG-21 | 02/11/2026 | Vinícius (3ª pessoa) | Sim | `badCertificateCallback` só no modo debug e só para `10.0.2.2` e `localhost` (conferido também na revisão do código de 02/11) |
| SEG-22 | 02/11/2026 | Vinícius (3ª pessoa) | Sim | Nenhuma senha, chave, token ou URL com senha nos arquivos `.dart`. A chave de assinatura do APK (`.jks` e `key.properties`) fica fora do Git |
| SEG-23 | 02/11/2026 | Vinícius (3ª pessoa) | Sim | No emulador: Sair, fechar e abrir o app volta para o login; pasta de cookies vazia. Sem internet, os cookies são apagados do mesmo jeito |
| SEG-24 | 02/11/2026 | Vinícius (3ª pessoa) | Sim | Nenhum `print(`, `debugPrint(` ou `log(` em `lib/` |
| SEG-25 | 02/11/2026 | Vinícius (3ª pessoa) | Sim | `flutter pub outdated`: pacotes de rede e de armazenamento na última versão; só `cupertino_icons` (ícones) tem versão nova |
| Extra (app) | 02/11/2026 | Vinícius (3ª pessoa) | Sim, depois da correção | Teste pelo OWASP Mobile Top 10 e MASVS, sem falha grave. 4 lacunas corrigidas: APK de entrega com chave própria, ofuscação, `FLAG_SECURE` no APK de entrega e tela "Sobre e privacidade" (LGPD). Detalhe no `docs/05`, seção "Teste pelo OWASP e correções" |
| Extra | 02/11/2026 | Claude, a pedido do Alexandre | Sim, depois da correção | **Achado:** o Administrador conseguia desativar a própria conta ou rebaixar o próprio perfil e ficar trancado fora. Corrigido: a API responde 409 e o Web esconde o botão |
| Extra | 02/11/2026 | Claude, a pedido do Alexandre | Sim | Limite de login: na 21ª tentativa em 1 minuto, 429 com mensagem genérica |
| Extra | 02/11/2026 | Claude, a pedido do Alexandre | Sim | Cabeçalhos de segurança (`X-Frame-Options`, `X-Content-Type-Options`, `Referrer-Policy`, CSP): na API (`Program.cs`, com teste) e no Web em container (`nginx-web.conf`) |
| SEG-40 | 02/11/2026 | Claude, a pedido do Alexandre | Sim | `.env` no `.gitignore`; no repo só o `.env.exemplo`, com valores fictícios. Certificado exportado fora do repo |
| SEG-41 | 02/11/2026 | Claude, a pedido do Alexandre | Sim | Senhas e chaves no `docker-compose.yml` só como `${...}`; o compose para com mensagem se faltar alguma |
| SEG-42 | 02/11/2026 | Claude, a pedido do Alexandre | Sim | Portas de `db`, `mail`, `api` e `web` presas em `127.0.0.1` |
| SEG-43 | 02/11/2026 | Claude, a pedido do Alexandre | Sim | Login com a API em container: o código chegou só no Mailpit local |
| SEG-44 | 02/11/2026 | Claude, a pedido do Alexandre | Sim, depois da correção | **Achado:** o banco e o Mailpit usavam `latest`. Corrigido: SQL Server 2022 CU27 fixo pelo digest, Mailpit `v1.32.0`, nginx `1.30` (a 1.27 tinha 4 falhas publicadas) |
| SEG-30 | 02/11/2026 | Claude, a pedido do Alexandre | Sim | O login `skycrew_app` (usado pela API) tem só `db_datareader`, `db_datawriter`, `EXECUTE` e `CONNECT`; `DELETE` negado no esquema; não é `sysadmin` nem `db_owner` |
| SEG-31 | 02/11/2026 | Claude, a pedido do Alexandre | Sim | Nas 6 procedures `usp_` (`0002_procedures_triggers.sql`): nenhum `EXEC(...)` nem `sp_executesql` |
| SEG-32 | 02/11/2026 | Claude, a pedido do Alexandre | Sim | Reserva no SKY-1009 criada e cancelada pelo app (API) com a passageira fictícia Helena: o `ReservaLog` gravou "Criada" e "Cancelada" com `UsuarioId` 3001, que é a conta dela |
| SEG-33 | 02/11/2026 | Claude, a pedido do Alexandre | Sim | `schema.sql` e `0001_criar_tabelas.sql` sem coluna de raça, etnia, religião ou origem étnica (RN-21) |
| SEG-34 | 02/11/2026 | Claude, a pedido do Alexandre | Sim | `dados-teste.sql`: aviso de dados fictícios na 1ª linha; todos os e-mails `.example`; todos os nomes de pessoa com "Teste"; CPFs `00000000001` a `00000000004` |
| SEG-50 | 02/11/2026 | Claude, a pedido do Alexandre | Sim | Busca em todos os arquivos do Git: nenhum e-mail fora de `.example`/`example.com` (só a lista de proibidos deste arquivo), nenhum CPF fora da sequência de teste, nenhum dado pessoal de quem participa do projeto. Valores em reais nos `docs/`: todos com "(fictício)" no texto ou no cabeçalho da tabela |
| SEG-51 | 02/11/2026 | Claude, a pedido do Alexandre | Sim | Web: aviso no rodapé dos 2 layouts (`MainLayout` e `LayoutSimples`). App: telas de login, cadastro, código e "Sobre e privacidade". E-mail do código MFA: mesmo aviso no fim da mensagem |
| SEG-52 | - | Alexandre, na montagem do relatório | Pendente | Ainda não há prints de tela no relatório (só o organograma). Conferir cada print quando ele entrar: só dados fictícios, legenda com "(dados fictícios)", sem e-mail do navegador, usuário do Windows ou abas abertas |
| SEG-01 a 19 (Docker) | 02/11/2026 | Claude, a pedido do Alexandre | Sim | Bateria de 84 conferências repetida com a API e o Web em container: 84 OK |
| Extra | 02/11/2026 | Claude, a pedido do Alexandre | Limite conhecido | Conta bloqueada perde a renovação e o login na hora, mas o token de acesso que já tinha vale até vencer (até 15 min, ADR-0003). Texto da tela corrigido para não prometer "na hora" |

## 6. Onde entra no relatório

Decidido pelo Alexandre (2ª pessoa) em 07/11/2026, conforme o relatório v1:

- **Web e API:** seção **5.4 "Segurança"**, no fim da Etapa 4 (capítulo 5),
  com a tabela resumida das principais verificações (HTTPS, cookies, perfis,
  IDOR, força bruta, reuso de token, injeção, campo extra, erro sem detalhe,
  limite de tentativas e pacotes) e os cabeçalhos de segurança. A
  autenticação fica na seção 5.3.
- **App:** seção **6.6 "Segurança do aplicativo"** (OWASP Mobile Top 10 e
  MASVS, e as 4 lacunas corrigidas).
- **Banco:** seção **8.6 "Mecanismos de segurança"** (usuário
  `skycrew_app`, `DELETE` negado, hashes).
- **Limite conhecido** (token de acesso válido até 15 min depois do
  bloqueio): seção 11.3, em limitações e evolução futura.
- **Prints (SEG-52):** a v1 ainda não tem prints das telas. Pendente para a
  v2, sempre com dados fictícios e a legenda "(dados fictícios)".

Lista completa dos SEG (seções 2 a 5 deste arquivo) fica só no repo, não
entra inteira no relatório.
