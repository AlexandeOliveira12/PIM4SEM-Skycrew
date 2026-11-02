# Product Backlog - SkyCrew PIM IV

**Responsável:** Laura (1ª pessoa) (mantém atualizado)

> Lista de itens de valor do produto, priorizados. Preencher e reordenar
> conforme o grupo for refinando o escopo.
>
> Este arquivo é espelho do database "Product Backlog" no Notion. O cronograma
> por sub-sprint é outra coisa: fica em `cronograma.md` (no Notion, database
> "Cronograma das Sprints").

**Escopo** (decidido em 12/10/2026, por causa do pouco tempo para o código):

- **Obrigatório** - entra na demonstração. Fazer primeiro.
- **Se der tempo** - só depois de todos os obrigatórios prontos. Se não der
  tempo, o item continua no relatório, descrito como evolução futura do
  sistema.

**Corte de 26/10/2026** (decidido pelo Alexandre, para manter a meta de
01/11 com o código ainda em 0%): os itens 11 (check-in), 13 (cadastro de
passageiros no Web) e 16 (aviso de direitos) passaram para "Se der tempo".
Os itens 14 e 15 ficaram mais simples: permissões só pelos 7 perfis fixos e
dashboard com 4 números. O item 25 (verificações de segurança) entrou como
obrigatório.

| # | Item | Frente | Escopo | Prioridade | Status |
|---|---|---|---|---|---|
| 1 | Caracterização da SkyCrew (negócio) | Docs | Obrigatório | Alta | Concluído |
| 2 | Contrato de API Web ⇄ Mobile | Docs | Obrigatório | Alta | Concluído |
| 3 | Modelo de dados inicial | Database | Obrigatório | Alta | Concluído |
| 4 | Login + autenticação MFA (Web) | Web | Obrigatório | Alta | Concluído |
| 5 | Login (Mobile) | Mobile | Obrigatório | Alta | Concluído |
| 6 | Cadastro de aeronaves/voos/rotas | Web | Obrigatório | Alta | Concluído |
| 7 | Consulta de voo e status (Mobile) | Mobile | Obrigatório | Alta | Concluído |
| 8 | Cadastro de passageiro no app, validado por segundo fator | Mobile | Obrigatório | Alta | Concluído |
| 9 | Tela de reservas (atendente reserva pelo Web) | Web | Obrigatório | Média | Concluído |
| 10 | Reserva pelo app (passageiro reserva sozinho) | Mobile | Obrigatório | Alta | Concluído |
| 11 | Check-in digital com cartão de embarque digital (app) | Mobile | Se der tempo | Baixa | A fazer |
| 12 | Consulta de voos (Web, para funcionários) | Web | Obrigatório | Média | Concluído |
| 13 | Cadastro de passageiros (Web, Administrativo) | Web | Se der tempo | Baixa | A fazer |
| 14 | Controle de funcionários com permissões pelos 7 perfis fixos (sem tela de permissões) | Web | Obrigatório | Média | Concluído |
| 15 | Dashboard simples: 4 números (voos do dia, voos atrasados/cancelados, vendas e receitas) | Web | Obrigatório | Média | Concluído |
| 16 | Aviso de direitos do passageiro em voo atrasado ou cancelado (app) | Mobile | Se der tempo | Baixa | Concluído |
| 17 | Cultura do destino nos detalhes do voo (app + edição no Web) | Mobile | Se der tempo | Baixa | Em andamento |
| 18 | Tripulação do voo (Web): escalar funcionários em cada voo | Web | Se der tempo | Baixa | A fazer |
| 19 | Dashboard financeiro: gastos, resultado e cadastro de despesas | Web | Se der tempo | Baixa | A fazer |
| 20 | Ambiente local em containers (Docker Compose: API, Web, banco e e-mail falso) | DevOps | Obrigatório | Alta | Concluído |
| 21 | Pipeline mínimo: script que compila e roda os testes | DevOps | Obrigatório | Média | Concluído |
| 22 | Sincronização mínima no app: atualizar o status ao abrir a tela e ao puxar para baixo | Mobile | Obrigatório | Média | Concluído |
| 23 | Troca de senha e de e-mail com código + avisos por e-mail de tentativa errada | Web | Se der tempo | Baixa | A fazer |
| 24 | Pipeline CI/CD completo: criar as imagens e versão pronta para o repositório remoto | DevOps | Se der tempo | Baixa | A fazer |
| 25 | Verificações de segurança da aplicação (checklist do `docs/10-seguranca.md`, inclui dados fictícios) | Web | Obrigatório | Alta | Concluído |
| ... | _(adicionar os próximos itens, um por linha, preenchendo todas as colunas: número, item, frente (Web, Mobile, Database, Docs ou DevOps), escopo (Obrigatório ou Se der tempo), prioridade (Alta, Média ou Baixa) e status ("A fazer", "Em andamento", "Em revisão" ou "Concluído"); ex: item "Controle de funcionários", frente Web, escopo Obrigatório, prioridade Média. Adicionar o mesmo item no Notion)_ | | | | |

**Partes da API que são "se der tempo"** (detalhe em `docs/api-contract.md`,
seção "Escopo das rotas"): troca de senha e de e-mail (item 23), despesas
(item 19), tripulação (item 18), edição de destinos (item 17), check-in e
cartão de embarque (item 11) e cadastro de passageiros pelo Web (item 13).
