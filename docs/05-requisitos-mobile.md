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

_(escrever como o login e o cadastro funcionam no app e onde o token fica
guardado, ex: "login com e-mail e senha; cookies guardados pelo cliente HTTP em
pasta privada do app". O token é JWT em cookies, sem header Bearer. Ver o
ADR-0002; o fluxo de login com código de 8 caracteres por e-mail e a sessão de
3 dias renovada a cada uso estão no ADR-0003 e no contrato, seção
"Autenticação")_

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
