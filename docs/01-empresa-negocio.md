# Empresa e Negócio - SkyCrew

**Responsável:** Laura (1ª pessoa)
**Etapa do manual:** Etapa 1 - Caracterização da organização

> Preencher cada seção abaixo. Este arquivo alimenta diretamente a Introdução
> e o Capítulo 1 do relatório final.
>
> Conteúdo escrito pela Laura na página "Etapa 1" do Notion em 25/09/2026 e
> copiado para aqui em 11/10/2026. A imagem do organograma foi baixada do
> Notion em 12/10/2026 para `final-document/figuras/organograma-skycrew.jpeg`
> e entra no relatório como figura, na seção "Estrutura organizacional".
>
> 12/10/2026: o "Programa de fidelidade" foi retirado do escopo a pedido do
> grupo (aqui e no Notion). Todo o resto desta página entrou no Product
> Backlog.

## Segmento de atuação

A SkyCrew é uma companhia aérea regional de baixo custo (low-cost), fictícia,
com sede em São Paulo (SP). A empresa opera rotas domésticas partindo de São
Paulo com destino a diferentes cidades das regiões Sudeste e Sul do Brasil,
priorizando preços acessíveis e operação enxuta.

Por lidar com um grande volume de informações - aeronaves, rotas, voos,
horários, passageiros, reservas e funcionários -, a SkyCrew contará com um
sistema integrado Web e Mobile. O sistema Web será utilizado pelos
funcionários e pela administração da empresa, enquanto o aplicativo Mobile
será utilizado pelos passageiros para realizar cadastro, consultar voos,
verificar status das viagens, fazer check-in e realizar reservas.

## Produtos ou serviços

- Venda de passagens aéreas entre São Paulo e cidades das regiões Sudeste e Sul.
- Check-in digital, disponível pelo aplicativo Mobile.
- Consulta de voos e status em tempo real, pelo Mobile ou Web.
- Reservas, realizadas pelo aplicativo Mobile (diretamente pelo passageiro) ou
  pelo sistema Web (com auxílio de um atendente).

## Estrutura organizacional

Figura 1 - Organograma da SkyCrew: `final-document/figuras/organograma-skycrew-claro.png` (versão clara, para impressão, refeita por Claude em 12/10/2026 a partir do original da Laura)

**Diretoria Executiva**

- **Operações** - gerenciamento de aeronaves, rotas e voos; controle de
  horários e status das viagens.
- **Atendimento ao Cliente** - atendimento aos passageiros; auxílio nas
  reservas e suporte a dúvidas.
- **Administrativo** - cadastro de passageiros; controle de funcionários.
- **Financeiro** - acompanhamento de vendas, receitas, gastos e resultado líquido.
- **Tecnologia da Informação** - manutenção dos sistemas Web e Mobile; banco
  de dados, integração entre sistemas e segurança.

## Principais processos

1. Cadastro de aeronaves - modelo, capacidade e prefixo.
2. Cadastro de rotas - origem e destino.
3. Cadastro de voos - vincula rota e aeronave a horários e status.
4. Cadastro de passageiros - com dupla validação no app Mobile para maior
   segurança.
5. Check-in e embarque - realizado pelo app, com geração de cartão de
   embarque digital.
6. Consulta de voos - disponível para passageiros (Mobile) e funcionários
   (Web).
7. Reserva de viagens - pelo Mobile (passageiro) ou Web (atendente).
8. Controle de funcionários - cadastro e permissões de acesso por função.
9. Controle financeiro - dashboard com vendas, receitas, gastos e resultado.

## Problemas identificados

- Check-in manual gera filas longas e atrasos no embarque, especialmente em
  horários de pico.
- Falta de um sistema integrado dificulta organizar e consultar dados de
  aeronaves, rotas, voos, passageiros e reservas.
- Passageiros dependem de atendente para consultar voos, verificar status e
  fazer reservas.
- Controle de acesso frágil às informações administrativas (dados de
  passageiros, funcionários e operações).
- Ausência de visão financeira organizada, dificultando saber quanto foi
  vendido, recebido, gasto e o resultado do período.

## Oportunidades de melhoria por meio da tecnologia

- Check-in digital pelo app elimina filas e agiliza o embarque.
- Sistema integrado Web/Mobile centraliza o controle de aeronaves, rotas,
  voos, passageiros e reservas.
- Autonomia ao passageiro para consultar voos, status e realizar reservas sem
  depender de atendente.
- Autenticação e permissões por função reduzem o risco de acesso indevido a
  dados sensíveis.
- Dashboard financeiro permite acompanhar vendas, receitas, gastos e
  resultado do período, facilitando a análise financeira da empresa.

## Resultado esperado

Com a implementação da solução proposta, a SkyCrew passa a ter suas
informações centralizadas em um único sistema integrado, reduzindo filas no
embarque, dando mais autonomia aos passageiros e mais controle e segurança à
operação. Isso permite compreender claramente o funcionamento do negócio e a
relevância do sistema tecnológico proposto para seu crescimento.

## Situação final (revisão de 07/11/2026)

Revisão final feita por Claude, a pedido do Alexandre (2ª pessoa), no lugar
da Laura (1ª pessoa). O texto acima é a **proposta** de 25/09 e foi mantido.
Esta seção diz o que o sistema entregou, igual ao capítulo 2 do relatório:

| Proposta | Situação final |
|---|---|
| Cadastro de aeronaves, rotas e voos | Feito (Web) |
| Cadastro de passageiros com dupla validação | Feito (app, código por e-mail) |
| Consulta de voos e status | Feito (app e Web) |
| Reserva pelo app ou pelo atendente | Feito (app e Web) |
| Controle de funcionários e permissões por função | Feito (Web, 7 perfis fixos) |
| Check-in digital com cartão de embarque | **Não feito** (item 11, "se der tempo"): evolução futura. A tabela e a procedure existem no banco |
| Controle financeiro (vendas, receitas, gastos e resultado) | **Em parte:** o painel mostra vendas e receitas do período. Gastos e resultado (item 19) ficaram para evolução futura |

No relatório, o check-in aparece nos problemas e oportunidades (é um
problema real da empresa), mas sempre como "previsto como evolução".
