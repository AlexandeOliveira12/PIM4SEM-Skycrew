# Contrato de API - Web ⇄ Mobile

**Responsáveis:** Alexandre (2ª pessoa) (Web/backend) + Vinícius (3ª pessoa) (Mobile)
**Status:** Fechado e revisado em 12/10/2026. Era o marco crítico da
Sub-sprint 1.2.

> Decisões por trás deste contrato: ADR-0001 (API separada, camadas), ADR-0002
> (JWT em cookies), ADR-0003 (MFA e sessão), ADR-0004 (banco) e
> `docs/regras-de-negocio.md` (RN-01 a RN-22). Todos os exemplos são
> **fictícios**.

## Base URL

O projeto roda **só local**, sem provedor de nuvem (decidido em 12/10/2026, ver
`pendencias.md`, item 6). Sempre HTTPS (ADR-0002).

| O quê | Endereço (local) |
|---|---|
| API (`SkyCrew.Api`) | `https://localhost:5001` |
| Web (`SkyCrew.Web`) | `https://localhost:5002` |
| API vista do emulador Android | `https://10.0.2.2:5001` (no emulador, `localhost` é o próprio emulador, não o computador) |

Atenção, Mobile: o emulador não confia no certificado HTTPS de desenvolvimento
do ASP.NET Core sem configuração. Combinar com o Alexandre como instalar o
certificado no emulador.

## Regras gerais

- **Prefixo e versão:** todas as rotas começam com `/api/v1`. Mudança que
  quebra o app (tirar ou renomear campo, mudar o significado) vira `/api/v2`,
  e a `/api/v1` continua no ar até o app ser atualizado. Mudança que não
  quebra (campo novo opcional, rota nova) fica na `/api/v1`.
- **JSON:** nomes em camelCase (padrão do ASP.NET Core), ex: `cidadeOrigem`.
- **Datas:** ISO 8601 em UTC (ex fictício: `2026-10-20T13:00:00Z`). A tela
  converte para o horário de Brasília.
- **Dinheiro:** número com 2 casas decimais (ex fictício: `299.90`), igual ao
  `decimal(10,2)` do banco.
- **Nada é excluído:** não existe `DELETE`. Voo e reserva mudam de status
  (`Cancelado` / `Cancelada`); os outros cadastros são desativados com
  `PATCH .../ativo`. Listas mostram só os ativos, a não ser que a rota receba
  `?ativo=false`.
- **Editar:** `PUT` envia o objeto inteiro. Mudanças pontuais têm rota
  própria (status, ativo, cancelar, check-in).
- **Paginação** (só em voos e reservas): `?pagina=1&tamanho=20` (padrão 1 e
  20, máximo 100). A resposta vem assim:

```json
{ "itens": [ ... ], "pagina": 1, "tamanho": 20, "total": 57 }
```

- **Quem vê o quê:** toda rota confere o perfil do usuário (RN-16). As rotas
  `/me` e `/minhas` usam só o usuário do token, nunca um id enviado pelo
  cliente. Uma reserva ou um passageiro de outra pessoa responde **404** (e
  não 403), para não revelar que o registro existe.

## Autenticação

Decisão completa nos ADRs 0002 e 0003. Resumo:

- **Cookies:** `mfa_pendente` (10 min, entre a senha e o código),
  `access_token` (JWT de 15 min com `sub`, `perfil`, `exp`, `jti`) e
  `refresh_token` (valor aleatório, 3 dias, trocado a cada uso). Todos
  `Secure`, `HttpOnly`, `SameSite=Lax`. Não usar `Authorization: Bearer`.
- **Código do MFA:** 8 caracteres, letras maiúsculas e números, sem `0 O 1 I
  L` (ex fictício: `K7XM4QPR`), vale 10 min, uso único, 5 erros bloqueiam a
  conta por 15 min, até 3 reenvios.
- **Sessão:** o usuário só faz login de novo depois de sair ou de ficar mais
  de 3 dias sem usar. O cliente chama `POST /auth/refresh` quando recebe 401.

**Fluxo de login:**

1. `POST /api/v1/auth/login` com e-mail e senha -> 200 + cookie
   `mfa_pendente`; o código vai para o e-mail.
2. `POST /api/v1/auth/mfa` com o código -> 200 + cookies `access_token` e
   `refresh_token`.
3. Quando o `access_token` vence (401), `POST /api/v1/auth/refresh` -> cookies
   novos.
4. `POST /api/v1/auth/logout` -> cookies apagados e refresh token cancelado.

## Perfis

Siglas usadas na coluna "Quem" (RN-16): **Pas** = Passageiro, **Ate** =
Atendente, **Ope** = Operações, **Adm** = Administrativo, **Fin** =
Financeiro, **Dir** = Diretoria, **TI** = Administrador (TI). **Público** =
não exige login. **Todos** = qualquer usuário logado.

## Endpoints

Todas as rotas abaixo começam com `/api/v1`.

### Autenticação

| Método | Rota | Quem | Request | Response |
|---|---|---|---|---|
| POST | `/auth/login` | Público | `{ email, senha }` | 200 + cookie `mfa_pendente` + `{ etapa: "mfa" }` · 401 (genérico, também para conta bloqueada) |
| POST | `/auth/mfa` | Público (com `mfa_pendente`) | `{ codigo }` | 200 + cookies `access_token` e `refresh_token` + `{ id, nome, perfil }` · 401 |
| POST | `/auth/codigo/reenviar` | Público (com `mfa_pendente`) ou conta `Pendente` | `{ email }` (só na conta pendente) | 204 · 429 (passou de 3 reenvios) |
| POST | `/auth/refresh` | Público (com `refresh_token`) | - | 204 + cookies novos · 401 |
| POST | `/auth/logout` | Todos | - | 204 + cookies apagados |
| POST | `/auth/cadastro` | Público | `{ nome, nomeSocial?, cpf, email, senha }` | 202 + `{ mensagem }` (sempre a mesma, exista ou não o e-mail); conta `Pendente`, código enviado |
| POST | `/auth/cadastro/confirmar` | Público | `{ email, codigo }` | 200 + cookies de login + `{ id, nome, perfil }`; conta `Ativo` · 401 |
| POST | `/auth/primeiro-acesso` | Público | `{ email, codigo, senha }` | 200 + cookies de login; conta do funcionário `Ativo` · 401 |
| POST | `/auth/codigo` | Todos | `{ finalidade }` (`TrocarSenha` ou `TrocarEmail`) | 204; código enviado para a ação sensível |
| PUT | `/auth/senha` | Todos | `{ senhaAtual, novaSenha, codigo }` | 204 · 401 |
| PUT | `/auth/email` | Todos | `{ novoEmail, codigo }` | 204; aviso enviado ao e-mail antigo · 401 |

### Aeronaves

| Método | Rota | Quem | Request | Response |
|---|---|---|---|---|
| GET | `/aeronaves` | Ate, Ope, Adm, Dir, TI | `?ativo=` | 200 + `[ { id, prefixo, modelo, capacidade, ativo } ]` |
| GET | `/aeronaves/{id}` | Ate, Ope, Adm, Dir, TI | - | 200 + aeronave · 404 |
| POST | `/aeronaves` | Ope, TI | `{ prefixo, modelo, capacidade }` | 201 + aeronave · 409 (prefixo repetido) |
| PUT | `/aeronaves/{id}` | Ope, TI | `{ prefixo, modelo, capacidade }` | 200 + aeronave |
| PATCH | `/aeronaves/{id}/ativo` | Ope, TI | `{ ativo }` | 204 |

### Rotas

| Método | Rota | Quem | Request | Response |
|---|---|---|---|---|
| GET | `/rotas` | Todos | `?ativo=` | 200 + `[ { id, cidadeOrigem, destinoId, cidadeDestino, precoBase, ativo } ]` |
| GET | `/rotas/{id}` | Todos | - | 200 + rota · 404 |
| POST | `/rotas` | Ope, TI | `{ cidadeOrigem, destinoId, precoBase }` | 201 + rota · 409 (rota repetida) |
| PUT | `/rotas/{id}` | Ope, TI | `{ cidadeOrigem, destinoId, precoBase }` | 200 + rota (reservas antigas mantêm o valor, RN-07) |
| PATCH | `/rotas/{id}/ativo` | Ope, TI | `{ ativo }` | 204 |

### Voos

| Método | Rota | Quem | Request | Response |
|---|---|---|---|---|
| GET | `/voos` | Todos | `?origem=&destino=&data=AAAA-MM-DD&status=&pagina=&tamanho=` (todos opcionais) | 200 + página de `{ id, numero, origem, destino, partida, chegada, status, lugaresDisponiveis }` |
| GET | `/voos/{id}` | Todos | - | 200 + voo com rota, aeronave e `culturaDestino` (RN-19) · 404 |
| GET | `/voos/{id}/status` | Todos | - | 200 + `{ status, partida, chegada }` (o app mostra o aviso de direitos da RN-18 quando é `Atrasado` ou `Cancelado`) |
| POST | `/voos` | Ope, TI | `{ numero, rotaId, aeronaveId, partida, chegada }` | 201 + voo `Programado` · 409 (aeronave ocupada no horário, RN-03, ou mesmo número no mesmo horário) |
| PUT | `/voos/{id}` | Ope, TI | `{ numero, rotaId, aeronaveId, partida, chegada }` | 200 + voo · 409 (voo `Concluído` ou `Cancelado`) |
| PATCH | `/voos/{id}/status` | Ope, TI | `{ status }` | 200 + voo · 409 (mudança não permitida, RN-01). `Cancelado` cancela as reservas (RN-09) |

### Tripulação do voo

| Método | Rota | Quem | Request | Response |
|---|---|---|---|---|
| GET | `/voos/{id}/tripulacao` | Ope, Adm, Dir, TI | - | 200 + `[ { funcionarioId, nome, funcao, ativo } ]` |
| POST | `/voos/{id}/tripulacao` | Ope, TI | `{ funcionarioId, funcao }` (`Piloto`, `Copiloto` ou `Comissário`) | 201 · 409 (funcionário já está no voo, RN-22) |
| PATCH | `/voos/{id}/tripulacao/{funcionarioId}/ativo` | Ope, TI | `{ ativo }` | 204 (tira ou devolve a pessoa da escala, sem excluir) |

### Passageiros

| Método | Rota | Quem | Request | Response |
|---|---|---|---|---|
| GET | `/passageiros/me` | Pas | - | 200 + `{ id, nome, nomeSocial, cpf, email }` |
| PUT | `/passageiros/me` | Pas | `{ nome, nomeSocial? }` | 200 (CPF e e-mail não mudam aqui; e-mail é em `/auth/email`) |
| GET | `/passageiros` | Ate, Adm, TI | `?cpf=&nome=&ativo=` | 200 + `[ { id, nome, nomeSocial, cpf, email, ativo } ]` |
| GET | `/passageiros/{id}` | Ate, Adm, TI | - | 200 + passageiro · 404 |
| POST | `/passageiros` | Adm, TI | `{ nome, nomeSocial?, cpf, email }` | 201 (conta `Pendente`, código enviado ao passageiro) · 409 (CPF repetido) |
| PUT | `/passageiros/{id}` | Adm, TI | `{ nome, nomeSocial? }` | 200 |
| PATCH | `/passageiros/{id}/ativo` | Adm, TI | `{ ativo }` | 204 |

### Funcionários

| Método | Rota | Quem | Request | Response |
|---|---|---|---|---|
| GET | `/funcionarios` | Adm, Dir, TI | `?cargo=&ativo=` | 200 + `[ { id, nome, cargo, matricula, perfil, ativo } ]` |
| GET | `/funcionarios/{id}` | Adm, Dir, TI | - | 200 + funcionário · 404 |
| POST | `/funcionarios` | Adm, TI | `{ nome, cargo, matricula, email, perfil }` | 201 (conta `Pendente`; o funcionário cria a senha em `/auth/primeiro-acesso`) · 409 (matrícula repetida) |
| PUT | `/funcionarios/{id}` | Adm, TI | `{ nome, cargo, matricula, perfil }` | 200 |
| PATCH | `/funcionarios/{id}/ativo` | Adm, TI | `{ ativo }` | 204 |

### Reservas

| Método | Rota | Quem | Request | Response |
|---|---|---|---|---|
| GET | `/reservas/minhas` | Pas | `?status=&pagina=&tamanho=` | 200 + página das reservas do próprio passageiro |
| GET | `/reservas` | Ate, Ope, Adm, Fin, Dir, TI | `?vooId=&passageiroId=&status=&pagina=&tamanho=` | 200 + página de `{ id, vooId, passageiroId, valor, formaPagamento, status, checkinEm }` |
| GET | `/reservas/{id}` | Pas (só a dele), Ate, Ope, Adm, Fin, Dir, TI | - | 200 + reserva · 404 (inclusive reserva de outro passageiro) |
| POST | `/reservas` | Pas, Ate, TI | `{ vooId, formaPagamento, passageiroId? }` (`passageiroId` só o atendente envia; o passageiro usa o do token) | 201 + reserva `Confirmada` · 409 (voo lotado, fechado ou reserva repetida, RN-04 a RN-06) |
| POST | `/reservas/{id}/cancelar` | Pas (só a dele), Ate, TI | - | 200 + reserva `Cancelada` · 409 (passageiro fora do prazo de 24 h ou depois do check-in; ninguém cancela depois da partida, RN-08) |
| POST | `/reservas/{id}/checkin` | Pas (só a dele), TI | - | 200 + `{ codigoEmbarque, checkinEm }` · 409 (fora da janela ou já feito, RN-10 e RN-11) |
| GET | `/reservas/{id}/cartao-embarque` | Pas (só a dele), Ate, TI | - | 200 + `{ nome, numeroVoo, origem, destino, partida, codigoEmbarque }` (nome civil, RN-20) · 404 (sem check-in) |

### Destinos (cultura, RN-19)

| Método | Rota | Quem | Request | Response |
|---|---|---|---|---|
| GET | `/destinos` | Todos | `?ativo=` | 200 + `[ { id, cidade, textoCultura, ativo } ]` |
| GET | `/destinos/{id}` | Todos | - | 200 + destino · 404 |
| POST | `/destinos` | Adm, TI | `{ cidade, textoCultura }` (até 500 caracteres) | 201 |
| PUT | `/destinos/{id}` | Adm, TI | `{ cidade, textoCultura }` | 200 |
| PATCH | `/destinos/{id}/ativo` | Adm, TI | `{ ativo }` | 204 |

### Despesas (RN-17)

| Método | Rota | Quem | Request | Response |
|---|---|---|---|---|
| GET | `/despesas` | Fin, Dir, TI | `?inicio=&fim=&categoria=&ativo=` | 200 + `[ { id, descricao, valor, data, categoria, ativo } ]` |
| GET | `/despesas/{id}` | Fin, Dir, TI | - | 200 + despesa · 404 |
| POST | `/despesas` | Fin, TI | `{ descricao, valor, data, categoria }` | 201 |
| PUT | `/despesas/{id}` | Fin, TI | `{ descricao, valor, data, categoria }` | 200 |
| PATCH | `/despesas/{id}/ativo` | Fin, TI | `{ ativo }` | 204 (despesa lançada errada sai dos totais sem ser excluída) |

### Dashboard e administração

| Método | Rota | Quem | Request | Response |
|---|---|---|---|---|
| GET | `/dashboard` | Ope, Fin, Dir, TI | `?inicio=&fim=` (padrão: mês atual) | 200 + `{ operacao: { voosDoDia, reservasPorVoo, voosAtrasadosOuCancelados, passageirosCadastrados }, financeiro: { vendas, receitas, gastos, resultado } }`. Ope recebe só `operacao`, Fin só `financeiro` (RN-16) |
| PATCH | `/usuarios/{id}/status` | TI | `{ status }` (`Ativo` ou `Bloqueado`) | 204 (desbloquear ou bloquear uma conta) |
| GET | `/health` (fora do `/api/v1`) | Público | - | 200 + `{ status: "ok" }` (usado pelo Docker e pelo monitoramento, ADR-0005) |

Exemplo fictício de resposta de `GET /api/v1/voos/42`:

```json
{
  "id": 42,
  "numero": "SKY-1001",
  "rota": { "id": 3, "cidadeOrigem": "São Paulo", "destinoId": 5, "cidadeDestino": "Curitiba", "precoBase": 299.90 },
  "aeronave": { "id": 7, "modelo": "Modelo Teste 100", "capacidade": 150 },
  "partida": "2026-10-20T13:00:00Z",
  "chegada": "2026-10-20T14:10:00Z",
  "status": "Programado",
  "lugaresDisponiveis": 37,
  "culturaDestino": "Texto fictício de teste sobre a cultura da cidade de destino."
}
```

## Escopo das rotas

Decidido em 12/10/2026 (`project-management/backlog.md`). Fazer primeiro as
rotas obrigatórias; as abaixo são **se der tempo**:

| Rotas | Item do backlog |
|---|---|
| `POST /auth/codigo`, `PUT /auth/senha`, `PUT /auth/email` | 23 |
| Todas as de `/despesas` | 19 |
| Todas as de `/voos/{id}/tripulacao` | 18 |
| `POST`, `PUT` e `PATCH .../ativo` de `/destinos` (o `GET` é obrigatório: o cadastro de rotas usa a lista de destinos) | 17 |
| `POST /reservas/{id}/checkin` e `GET /reservas/{id}/cartao-embarque` (corte de 26/10/2026) | 11 |
| `POST /passageiros`, `PUT /passageiros/{id}` e `PATCH /passageiros/{id}/ativo` (o `GET` continua obrigatório: o atendente busca o passageiro para reservar) (corte de 26/10/2026) | 13 |

No `GET /dashboard`, o obrigatório (corte de 26/10/2026) é só: `voosDoDia`,
`voosAtrasadosOuCancelados`, `vendas` e `receitas`; os outros campos podem
voltar `null` até serem feitos. No bloco `financeiro`, `gastos` e `resultado` são se der tempo (item 19). Até lá, a API
pode devolver esses dois campos como `null`.

## Notas da implementação (26/10/2026)

Detalhes que a API (`web/src/SkyCrew.Api`) definiu e que não quebram nada do
que está acima:

- **Descrição das rotas:** em desenvolvimento, `GET /openapi/v1.json` lista
  todas as rotas com os campos. Serve para o mock do app.
- **`id` do login:** o `{ id, nome, perfil }` devolvido por `/auth/mfa`,
  `/auth/cadastro/confirmar` e `/auth/primeiro-acesso` traz o Id do
  **usuário**. O `nome` é o nome social, quando houver (RN-20).
- **CPF:** a API aceita com ou sem pontos (`000.000.000-01` ou
  `00000000001`) e devolve só os números. A tela formata.
- **Reservas:** além dos campos do contrato, cada reserva traz `numeroVoo`,
  `origem`, `destino`, `partida`, `nomePassageiro`, `criadaEm` e
  `canceladaEm`, para a tela não precisar de outra chamada.
- **`POST /auth/logout`:** funciona sem login válido (basta o cookie
  `refresh_token`), para o usuário sair mesmo com o `access_token` vencido.
- **`POST /auth/codigo/reenviar`:** o corpo é opcional no login (usa o
  cookie `mfa_pendente`); na conta pendente, enviar `{ email }`.
- **Limite de pedidos:** as rotas `/auth` aceitam 20 pedidos por minuto por
  endereço IP; acima disso, 429.
- **Perfil Administrador:** só o Administrador (TI) cria, altera ou desativa
  uma conta com esse perfil. O Administrativo recebe 403.
- **Dashboard:** `?inicio=` e `?fim=` no formato `AAAA-MM-DD` (dias de
  Brasília, período de até 1 ano). `voosDoDia` é sempre o dia de hoje.

**Acréscimos de 02/11/2026** (telas do Web e bateria de testes). Nenhum
quebra o app; Vinícius (3ª pessoa) precisa só conferir:

- **Campos novos** em `GET /passageiros` e `GET /funcionarios` (e nos
  `/{id}`): `usuarioId` e `statusConta` (`Pendente`, `Ativo` ou
  `Bloqueado`). A tela de administração usa o `usuarioId` em
  `PATCH /usuarios/{id}/status`.
- **Própria conta:** `PATCH /funcionarios/{id}/ativo` na própria conta e
  `PUT /funcionarios/{id}` mudando o próprio perfil respondem 409.
- **Cabeçalhos de segurança** em toda resposta: `X-Content-Type-Options:
  nosniff`, `X-Frame-Options: DENY`, `Referrer-Policy: no-referrer` e
  `Content-Security-Policy: default-src 'none'; frame-ancestors 'none'`.

## Valores fixos

Estes valores são textos exatos, iguais na API, no banco e nas telas.

- **Status do voo:** `Programado`, `Embarque`, `Atrasado`, `Cancelado`, `Concluído`.
- **Status da reserva:** `Confirmada`, `Cancelada`. A reserva não tem assento.
- **Status da conta:** `Pendente`, `Ativo`, `Bloqueado`.
- **Perfil:** `Passageiro`, `Atendente`, `Operações`, `Administrativo`,
  `Financeiro`, `Diretoria`, `Administrador`.
- **Função na tripulação:** `Piloto`, `Copiloto`, `Comissário`.
- **Forma de pagamento (fictícios):** `Pix`, `Cartão de crédito`,
  `Cartão de débito`.
- **Finalidade do código:** `TrocarSenha`, `TrocarEmail` (as outras,
  `Login`, `Cadastro` e `PrimeiroAcesso`, são usadas só dentro da API).

## Formato de erros

Regras:

- Responder sempre com o código HTTP mais adequado: 400 (dados inválidos), 401
  (sem login ou código errado), 403 (perfil sem permissão), 404 (não existe ou
  não é seu), 409 (regra de negócio impediu), 429 (limite de tentativas ou
  reenvios), 500 (erro interno).
- O corpo é um JSON com uma mensagem genérica: `{ "mensagem": "..." }`.
- Nunca expor stack trace, texto de erro do SQL, nome de tabela, caminho de
  arquivo ou qualquer detalhe interno. O detalhe fica só no log do servidor.
- Nas mensagens de login e cadastro, não revelar se o e-mail existe.
- Nunca gravar o código do MFA, a senha ou os tokens no log (ADR-0003).

Exemplos:

- 404 + `{ "mensagem": "Voo não encontrado." }`
- 401 + `{ "mensagem": "Credenciais inválidas." }`
- 409 + `{ "mensagem": "Voo lotado." }`
- 429 + `{ "mensagem": "Muitas tentativas. Tente novamente mais tarde." }`
- 500 + `{ "mensagem": "Erro interno. Tente novamente mais tarde." }`

## Versionamento da API

A versão vai na rota (`/api/v1`). Quando uma mudança quebrar o app instalado,
cria-se a `/api/v2` e a `/api/v1` continua funcionando até o app ser
atualizado. Mudanças que não quebram (campo novo opcional, rota nova) ficam na
versão atual.
