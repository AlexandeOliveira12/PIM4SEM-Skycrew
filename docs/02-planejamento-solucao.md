# Planejamento da Solução Tecnológica

**Responsável:** Laura (1ª pessoa)
**Etapa do manual:** Etapa 2 - Planejamento da solução tecnológica
**Disciplina aplicada:** Empreendedorismo em TI

> **Fonte:** texto da Laura na página "Etapa 2" do Notion (12/10/2026),
> passado para a forma impessoal. Ajustes aprovados pelo Alexandre em
> 12/10/2026: inclusão do check-in digital (escopo do `docs/01`) e da seção
> "Modelo de negócio e viabilidade" (montada por Claude, com valores
> fictícios). O mesmo texto está no Notion.

## Objetivo geral do projeto

Com base nos conteúdos das disciplinas do quarto semestre de ADS, desenvolver uma
solução tecnológica completa para a SkyCrew, contemplando desde o planejamento do
negócio e o desenvolvimento das aplicações web e mobile até a definição da
infraestrutura em nuvem, gerenciamento ágil do projeto, implementação da
arquitetura de software e otimização do banco de dados.

## Objetivos específicos do projeto

- Planejar uma solução tecnológica alinhada às necessidades da SkyCrew
- Elaborar um modelo de negócio e analisar sua viabilidade
- Desenvolver aplicações web e mobile integradas
- Construir APIs e serviços para integração entre os sistemas
- Projetar uma arquitetura de software modular e orientada a objetos
- Projetar e implementar um banco de dados corporativo otimizado
- Definir uma infraestrutura baseada em computação em nuvem
- Aplicar práticas de DevOps para automação de implantação
- Utilizar metodologias ágeis para gerenciamento do projeto
- Incorporar princípios de responsabilidade social, diversidade e inclusão na solução

Fonte: página "Objetivos específicos" do Notion (copiada em 20/09/2026). Estes
objetivos alimentam a Introdução do relatório. Não confundir com a seção
"Objetivos da solução", mais abaixo, que é sobre o que o sistema entrega.

## Objetivo da etapa

Definir a solução tecnológica que será proposta para a SkyCrew, apresentando o
problema que ela resolve, seus objetivos, o público-alvo e o valor que ela
entrega.

## Problema a ser resolvido

Identificou-se que a SkyCrew, empresa de transporte aéreo de passageiros com
sede em São Paulo (SP), precisa lidar com muitas informações ao mesmo tempo:
aeronaves, rotas, voos, passageiros, reservas e funcionários. Sem um sistema
integrado, essas informações ficam difíceis de organizar e consultar.

Além disso, os passageiros dependem de um atendente para consultar voos,
verificar o status das viagens e fazer reservas, e o check-in é feito de forma
manual, o que gera filas longas e atrasos no embarque, principalmente nos
horários de pico. A empresa também precisa de mais controle sobre o acesso aos
dados administrativos e de uma visão financeira organizada, que mostre quanto
foi vendido, quanto foi recebido, quais foram os gastos e quanto sobrou depois
das despesas.

## Objetivos da solução

**Objetivo geral:** desenvolver um sistema integrado Web e Mobile que
centralize as informações da SkyCrew e dê mais autonomia aos passageiros.

**Objetivos específicos:**

- Cadastrar e gerenciar aeronaves, rotas e voos;
- Permitir que o passageiro se cadastre, consulte voos, acompanhe o status das
  viagens e faça reservas pelo aplicativo Mobile;
- Oferecer check-in digital pelo aplicativo, com cartão de embarque digital,
  para reduzir as filas e os atrasos no embarque;
- Permitir que o atendente faça reservas pelo sistema Web quando necessário;
- Controlar funcionários e o acesso às informações por meio de autenticação e
  permissões;
- Oferecer um dashboard com indicadores da operação e financeiros (vendas,
  valores recebidos, gastos e saldo após as despesas).

## Público-alvo

- **Passageiros:** usam o aplicativo Mobile para se cadastrar, consultar voos,
  ver o status, reservar viagens entre São Paulo e as regiões Sudeste e Sul e
  fazer o check-in;
- **Atendentes:** usam o sistema Web para auxiliar os passageiros nas reservas
  e no suporte;
- **Operações, Administrativo e TI:** usam o sistema Web para gerenciar
  aeronaves, rotas, voos, cadastros, funcionários, banco de dados e segurança;
- **Diretoria Executiva e Financeiro:** acompanham os resultados pelo
  dashboard.

## Proposta de valor

Propõe-se uma plataforma única que integra a operação interna da SkyCrew ao
passageiro. Para a empresa, ela entrega informações centralizadas, mais
controle e segurança, e uma visão clara da situação financeira. Para o
passageiro, entrega praticidade e autonomia, já que ele consulta voos,
acompanha o status, reserva e faz o check-in pelo celular, sem depender sempre
de um atendente e sem enfrentar filas no embarque.

## Benefícios esperados

**Para a empresa:**

- Informações centralizadas e mais fáceis de consultar;
- Mais controle sobre operações, cadastros, reservas e funcionários;
- Menos filas e atrasos no embarque, com o check-in feito pelo aplicativo;
- Mais segurança no acesso aos dados de passageiros, funcionários e operações;
- Visão financeira organizada para apoiar as decisões.

**Para o passageiro:**

- Consulta de voos e do status das viagens pelo aplicativo;
- Reserva feita por conta própria;
- Check-in pelo celular, com cartão de embarque digital;
- Cadastro mais seguro, com segunda etapa de validação.

## Diferenciais competitivos

- **Sistema integrado Web e Mobile**, com as informações compartilhadas entre
  empresa e passageiros;
- **Reserva por dois canais:** pelo app, direto pelo passageiro, ou pelo Web,
  com auxílio de um atendente;
- **Check-in digital:** feito pelo app, com o cartão de embarque no celular;
- **Segurança no acesso:** validação em duas etapas no cadastro Mobile e
  permissões por função para os funcionários;
- **Dashboard financeiro integrado**, que mostra de forma clara vendas,
  recebimentos, gastos e saldo.

## Modelo de negócio e viabilidade

Cobre o objetivo específico "Elaborar um modelo de negócio e analisar sua
viabilidade". **Todos os valores desta seção são fictícios**, criados só para
este trabalho acadêmico. Não são orçamentos reais.

### Modelo de negócio

O modelo segue os blocos do Business Model Canvas (quadro que resume como uma
empresa cria, entrega e captura valor):

| Bloco | SkyCrew |
|---|---|
| Segmentos de clientes | Passageiros de voos domésticos entre São Paulo e cidades do Sudeste e do Sul, que buscam preço baixo |
| Proposta de valor | Passagens acessíveis, com consulta, reserva e check-in pelo celular, sem filas e sem depender de atendente |
| Canais | Aplicativo Mobile (principal) e atendimento com reserva pelo sistema Web |
| Relacionamento com clientes | Autoatendimento pelo app, com atendimento humano como apoio |
| Fontes de receita | Venda de passagens aéreas nas rotas regionais |
| Recursos-chave | Frota de aeronaves, equipe de tripulação e atendimento, sistema Web e Mobile, banco de dados e infraestrutura em nuvem |
| Atividades-chave | Operação dos voos, venda de passagens, atendimento ao passageiro e manutenção dos sistemas |
| Parcerias-chave | Provedor de nuvem e administradoras de aeroportos |
| Estrutura de custos | Operação aérea (combustível, tripulação, taxas), equipe e infraestrutura de TI |

Por ser uma companhia de baixo custo (low-cost), a SkyCrew depende de uma
operação enxuta. O sistema reduz o trabalho manual de atendimento e de
check-in, e esse ganho ajuda a manter o preço das passagens baixo.

### Análise de viabilidade (valores fictícios)

**Investimento inicial:**

| Item | Cálculo (fictício) | Valor (fictício) |
|---|---|---|
| Desenvolvimento dos sistemas Web e Mobile | 4 pessoas x R$ 6.000,00 por mês x 2 meses | R$ 48.000,00 |
| Licenças e ferramentas | valor único | R$ 2.000,00 |
| Treinamento dos funcionários | valor único | R$ 4.000,00 |
| **Total** | | **R$ 54.000,00** |

**Custo mensal para manter o sistema:**

| Item | Valor por mês (fictício) |
|---|---|
| Infraestrutura em nuvem | R$ 500,00 |
| Suporte e manutenção | R$ 1.500,00 |
| **Total** | **R$ 2.000,00** |

**Ganho mensal estimado:**

| Origem do ganho | Cálculo (fictício) | Valor por mês (fictício) |
|---|---|---|
| Menos atendimentos para consulta e reserva (feitos pelo app) | 400 horas x R$ 15,00 | R$ 6.000,00 |
| Menos pessoal no balcão de check-in (check-in pelo app) | 200 horas x R$ 15,00 | R$ 3.000,00 |
| **Total** | | **R$ 9.000,00** |

**Resultado:** o ganho líquido é de R$ 7.000,00 por mês (R$ 9.000,00 de ganho
menos R$ 2.000,00 de custo), e o investimento de R$ 54.000,00 se paga em cerca
de 8 meses (R$ 54.000,00 / R$ 7.000,00 = 7,7 meses). Todos os valores são
fictícios. Como o retorno vem antes de um ano, a solução é considerada viável.

**Riscos e como reduzi-los:**

- **Poucos passageiros usarem o app:** a reserva assistida pelo Web continua
  disponível, e o app é divulgado no momento da compra.
- **Vazamento de dados:** login com segundo fator, permissões por função e
  cuidado com os dados pessoais, conforme a LGPD.
- **Custo de nuvem crescer com o uso:** o consumo é acompanhado todo mês, e o
  plano de nuvem é contratado por demanda (paga-se pelo que se usa).

## Resultado esperado

Com esta etapa, fica definida a solução tecnológica da SkyCrew: um sistema Web
e Mobile integrado, que resolve os problemas levantados, atende a cada tipo de
usuário, mostra-se viável do ponto de vista financeiro e serve de base para as
próximas etapas do projeto.

## Situação final (revisão de 07/11/2026)

Revisão final feita por Claude, a pedido do Alexandre (2ª pessoa), no lugar
da Laura (1ª pessoa). O texto acima é a **proposta** de 12/10 e foi mantido.
O que mudou depois da construção:

- **Check-in digital:** não foi feito (item 11, "se der tempo"). Os
  objetivos, benefícios e diferenciais que citam o check-in valem como
  evolução futura. No relatório, a seção 3.2 mantém o objetivo, e o capítulo
  11 explica que ele não foi entregue.
- **Dashboard financeiro:** o painel tem 4 indicadores (voos do dia, voos
  atrasados ou cancelados, vendas e receitas do período, RN-17). Gastos e
  saldo dependem do item 19 (despesas), que não foi feito.
- **Viabilidade (valores fictícios):** o ganho de R$ 3.000,00 por mês do
  balcão de check-in depende do item 11. Sem ele, o ganho líquido cai para
  R$ 4.000,00 por mês e o retorno passa de cerca de 7,7 para cerca de 13,5
  meses. O relatório v1 já explica isso na seção 3.6, mas o Resumo e a
  Conclusão ainda dizem "8 meses" (ver `Relatorio/versions/v1/REVISAO-v1.txt`,
  só na cópia do Alexandre).
- **Custo de nuvem:** a tabela acima usa R$ 500,00 por mês de
  infraestrutura, mas a proposta do Azure no `docs/08` soma R$ 925,00 por mês
  (valores fictícios). Com R$ 925,00, o custo mensal vai a R$ 2.425,00 e o
  retorno fica em cerca de 8,2 meses com o check-in e cerca de 15,1 meses
  sem ele. O grupo decide qual valor usar no relatório (ex: usar o do
  Azure, que é o planejado).
