# Regras de Negócio - SkyCrew

**Responsável:** Laura (1ª pessoa) (regras da empresa), com validação do Isaak
(banco), do Alexandre (Web) e do Vinícius (Mobile) no que vira código.

> **Validado pelo Alexandre em 26/10/2026** (escrito por Claude em
> 12/10/2026). Todos os prazos, valores e exemplos são **fictícios** (regra
> do `CLAUDE.md`, seção "Dados fictícios"). Regras marcadas com **(se der
> tempo)** só valem se o item do backlog indicado for feito (corte de
> escopo de 26/10/2026).
>
> Cada regra tem um código (ex: RN-01) para ser citada no código, no ER, no
> contrato de API e no relatório. A linha "Impacto" diz quem precisa usar a
> regra.

## Voos

**RN-01 - Mudança de status do voo.** O status segue este caminho:

- `Programado` -> `Embarque` -> `Concluído`
- `Programado` ou `Embarque` -> `Atrasado` -> `Embarque`
- `Programado` ou `Atrasado` -> `Cancelado`
- `Concluído` e `Cancelado` são finais: depois deles o status não muda mais.

Só a equipe de Operações muda o status.
Impacto: banco (validar a mudança em procedure ou no serviço), Web (tela de
voos), Mobile (tela de status).

**RN-02 - Voo precisa de rota e aeronave.** Todo voo tem uma rota e uma
aeronave já cadastradas. O horário de chegada é sempre depois do horário de
partida.
Impacto: banco (chaves estrangeiras e `CHECK`), Web (cadastro de voos).

**RN-03 - Aeronave sem voos sobrepostos.** A mesma aeronave não pode estar em
dois voos com horários que se cruzam.
Impacto: banco (procedure de cadastro de voo), Web.

## Reservas

**RN-04 - Quando dá para reservar.** Só dá para reservar voo com status
`Programado` ou `Atrasado`, com partida no futuro.
Impacto: API (`POST /api/v1/reservas`), Web e Mobile.

**RN-05 - Limite de lugares.** O número de reservas `Confirmada` de um voo
não pode passar da capacidade da aeronave. Quando lota, a API responde
409 + `{ "mensagem": "Voo lotado." }`.
Impacto: banco (procedure de criar reserva, ex: `usp_CriarReserva`), API.

**RN-06 - Uma reserva por passageiro por voo.** O mesmo passageiro não pode
ter duas reservas `Confirmada` no mesmo voo.
Impacto: banco (índice único filtrado ou validação na procedure), API.

**RN-07 - Valor da reserva.** O valor vem de um preço base por rota, guardado
como `decimal(10,2)`. Ex (fictício): rota São Paulo -> Curitiba com preço
base de R$ 299,90 (valor fictício). O valor fica gravado na reserva no momento
da compra: se o preço da rota mudar depois, a reserva antiga não muda.
Impacto: banco (coluna `PrecoBase` em `Rota`, `docs/07`), API, Web e Mobile.

**RN-08 - Cancelamento da reserva.** (Decidido pelo Alexandre em
26/10/2026.)

- O passageiro (pelo app) cancela até 24 horas antes da partida (prazo
  fictício), desde que ainda não tenha feito o check-in.
- Depois das 24 horas, ou depois do check-in, só o atendente (pelo Web) ou o
  Administrador (TI) cancela.
- Depois da partida, ninguém cancela.
- A reserva cancelada não volta a ficar confirmada: é preciso fazer outra.

Motivo do check-in travar o cancelamento: evita um cartão de embarque de uma
reserva cancelada (o check-in abre 48 h antes e o prazo do passageiro vai até
24 h antes, então as duas janelas se cruzam).
Impacto: API, Web e Mobile.

**RN-09 - Voo cancelado cancela as reservas.** Quando um voo vira
`Cancelado`, todas as reservas `Confirmada` dele viram `Cancelada`
automaticamente.
Impacto: banco (bom candidato a trigger na tabela de voo), Mobile (avisar o
passageiro).

## Check-in e cartão de embarque

**RN-10 - Janela do check-in (se der tempo, item 11).** O check-in abre 48
horas antes da partida e fecha 1 hora antes (prazos fictícios; mantidos pelo
Alexandre em 26/10/2026).
Impacto: API (rota de check-in), Mobile.

**RN-11 - Quem pode fazer check-in (se der tempo, item 11).** Só reservas `Confirmada`, de voos que
não estão `Cancelado` nem `Concluído`. Cada reserva faz check-in uma vez só.
Impacto: banco, API, Mobile.

**RN-12 - Cartão de embarque (se der tempo, item 11).** Depois do check-in, o sistema gera um código
de embarque único (ex fictício: `SKY-7F3K9Q`). O cartão mostra: nome do
passageiro, número do voo, origem e destino, data e hora de partida e o
código. O código pode virar um QR code na tela do app.
Impacto: banco (colunas `CheckinEm` e `CodigoEmbarque` em `Reserva`,
`docs/07`), Mobile (tela do cartão).

## Informação ao passageiro

**RN-18 - Aviso de direitos do passageiro (se der tempo, item 16).** Quando um voo fica `Atrasado`
ou `Cancelado`, o app mostra um aviso com os direitos do passageiro previstos
na Resolução ANAC 400/2016 (lei real, não é dado fictício):

- a partir de 1 hora de atraso: facilidades de comunicação (ex: internet,
  ligações);
- a partir de 2 horas: alimentação;
- a partir de 4 horas: hospedagem (se precisar passar a noite) e traslado;
- atraso de mais de 4 horas ou cancelamento: o passageiro escolhe entre
  reacomodação em outro voo, reembolso ou outra forma de transporte.

O texto do aviso é fixo no app. O que muda é quando ele aparece (depende do
status do voo).
Impacto: Mobile (tela de status do voo), API (o status já vem de
`GET /api/v1/voos/{id}/status`).

**RN-19 - Cultura do destino (se der tempo, item 17).** Cada cidade de destino tem um texto curto
(até 500 caracteres) sobre a sua cultura, incluindo a herança afro-brasileira
e indígena da região. O app mostra o texto nos detalhes do voo. Quem escreve
e atualiza os textos é o Administrativo, pelo Web. Os fatos culturais citados
precisam ser reais e ter fonte (como as leis), não são dados fictícios.
Impacto: banco (coluna `TextoCultura` em `Destino`, `docs/07`),
Web (tela para editar o texto), Mobile (detalhes do voo).

## Passageiros e contas

**RN-13 - Dados únicos.** CPF e e-mail não podem se repetir entre
passageiros. Nos testes, usar só CPFs de teste em sequência
(`000.000.000-01`, `000.000.000-02`...; regra de 26/10/2026). Como esses
números não passam no dígito verificador, o sistema confere só o formato
(11 números) e se o CPF já existe. Conferir o dígito verificador fica como
evolução futura. Impacto: banco (índices únicos), API (cadastro).

**RN-14 - Conta pendente até o segundo fator.** A conta criada pelo app fica
"pendente" e não consegue fazer login nem reservar até validar o segundo
fator. O código do segundo fator tem 8 caracteres (letras e números), vai
por e-mail e vale 10 minutos (prazo fictício; mantido pelo Alexandre em
26/10/2026). Detalhes no ADR-0003.
Impacto: banco (estado da conta), API (`POST /api/v1/auth/cadastro`), Mobile.

**RN-15 - Bloqueio por tentativas.** Depois de 5 senhas erradas seguidas, ou
5 códigos do segundo fator errados seguidos (números fictícios), o login fica
bloqueado por 15 minutos (mantido pelo Alexandre em 26/10/2026). No banco, é
a coluna `Usuario.BloqueadoAte`; o `Status = Bloqueado` fica só para o
bloqueio feito pelo Administrador (TI).
Impacto: API, Web e Mobile (mensagem genérica, sem dizer se o e-mail existe).

**RN-20 - Nome social.** O cadastro de passageiro tem um campo opcional de
nome social. Quando preenchido, o app e as telas do atendimento mostram o nome
social. O nome civil continua obrigatório e é o que vai na passagem, conforme
o documento de identificação. Ex (fictício): nome civil "Passageiro Teste da
Silva", nome social "Ana Teste".
Impacto: banco (coluna opcional `NomeSocial` em `Passageiro`), API
(cadastro e dados do passageiro), Web e Mobile.

**RN-21 - Sem dados sensíveis de diversidade.** O sistema não guarda raça,
etnia, religião nem origem de passageiros ou funcionários. Esses dados são
sensíveis pela LGPD e não são necessários para a viagem. Ações de
diversidade (registro de ocorrências de discriminação, campanhas em datas
comemorativas) são processos da empresa, fora do sistema (ver `docs/03`).
Impacto: banco (nenhuma coluna desse tipo), Web e Mobile (nenhum campo desse
tipo nas telas).

**RN-22 - Tripulação do voo (se der tempo, item 18).** Cada voo tem a sua tripulação, registrada na
tabela `Tripulacao`. A função de cada pessoa no voo é um destes valores:
`Piloto`, `Copiloto`, `Comissário` (lista sugerida, o grupo pode ajustar). O
mesmo funcionário não pode aparecer duas vezes no mesmo voo. Só a equipe de
Operações monta a tripulação.
Impacto: banco (tabela `Tripulacao` + índice único em `VooId, FuncionarioId`),
Web (tela "Tripulação do voo", Product Backlog item 18).

## Permissões por função

**RN-16 - Quem acessa o quê.** Cada usuário tem um perfil, e o perfil decide
o que ele vê e faz. "Ver" = só consulta; "Editar" = criar, alterar e cancelar.

| Módulo | Passageiro (app) | Atendente | Operações | Administrativo | Financeiro | Diretoria | Administrador (TI) |
|---|---|---|---|---|---|---|---|
| Aeronaves, rotas e voos | Ver (só voos) | Ver | Editar | Ver | - | Ver | Editar |
| Tripulação do voo | - | - | Editar | Ver | - | Ver | Editar |
| Status do voo | Ver | Ver | Editar | Ver | - | Ver | Editar |
| Reservas | Editar (só as dele) | Editar | Ver | Ver | Ver | Ver | Editar |
| Check-in | Editar (só o dele) | Ver | Ver | - | - | - | Editar |
| Passageiros | Editar (só o dele) | Ver | - | Editar | - | - | Editar |
| Funcionários e perfis | - | - | - | Editar | - | Ver | Editar |
| Despesas | - | - | - | - | Editar | Ver | Editar |
| Dashboard | - | - | Ver (operação) | - | Ver (financeiro) | Ver (tudo) | Ver (tudo) |

As linhas de módulos "se der tempo" (tripulação, check-in, despesas e
cadastro de passageiro pelo Administrativo) só valem se o item for feito.

Impacto: banco (coluna `Perfil` em `Usuario`, `docs/07`), API (cada rota
checa o perfil), Web (o menu mostra só o que o perfil pode usar).

## Dashboard financeiro

**RN-17 - Como cada número é calculado.** Obrigatório (item 15): voos do
dia, voos atrasados ou cancelados, vendas e receitas. Gastos e resultado são
se der tempo (item 19).

- **Vendas do período:** quantidade de reservas `Confirmada` criadas no
  período.
- **Receitas:** soma do valor das reservas `Confirmada` criadas no período.
  Reserva cancelada não conta.
- **Gastos:** soma das despesas lançadas pelo Financeiro no período (ex
  fictício: "Combustível - R$ 18.500,00 (valor fictício)").
- **Resultado:** receitas menos gastos.
- **Período padrão:** o mês atual. O usuário pode escolher outro intervalo de
  datas.

- **Voos do dia:** voos com partida no dia de hoje (horário de Brasília).
- **Voos atrasados ou cancelados:** voos com partida no período e status
  `Atrasado` ou `Cancelado`.

Impacto: banco (procedure `usp_ObterDashboard` e índices por data), API
(`GET /api/v1/dashboard`), Web.
