# Documento Final - SkyCrew PIM IV

**Responsável:** Alexandre (2ª pessoa) monta o relatório final e escreve os
rascunhos das partes gerais (Introdução, Conclusão, Resumo/Abstract e
Referências). Cada um continua dono do conteúdo da sua etapa em `../docs/`.
Decidido em 12/10/2026 (antes era "todos juntos").
**Orientador:** Breno Oliveira (usar o nome na folha de rosto e na folha de
aprovação)

## O que entra aqui

O documento acadêmico consolidado, em formato Word (.docx), seguindo as
normas ABNT descritas no manual do PIM IV.

## Formatação exigida (ABNT / manual UNIP)

- Papel A4, margens: superior/esquerda 3,0 cm, inferior/direita 2,0 cm
- Espaçamento entre linhas: 1,5
- Fonte Arial ou Times New Roman, tamanho 12 (corpo) / 10 (citações longas e notas)
- Alinhamento justificado
- Numeração de página a partir da Introdução, canto superior direito

## Estrutura obrigatória

1. Capa
2. Resumo (150–500 palavras)
3. Abstract
4. Sumário
5. Introdução
6. Desenvolvimento (mínimo 20, máximo 30 páginas)
7. Conclusão
8. Referências (ABNT)

## Fontes de conteúdo

Este documento é montado a partir de `../docs/01-*.md` até `../docs/09-*.md`.
A Introdução e a Conclusão gerais precisam amarrar o conteúdo de todas as
etapas - não são apenas a soma dos textos individuais.

## Itens "se der tempo"

O que estiver marcado como "Se der tempo" no Product Backlog e não for feito
até 01/11 continua no relatório, descrito como **evolução futura** do sistema
(igual à nuvem, ADR-0005). Nunca descrever como pronto o que não foi feito.

## Referências

Lista com tudo o que o projeto usa ou cita, já em ABNT e com link:
`referencias.md` (criada em 26/10/2026). Cada item tem a caixa "Validado"
para quem conferir o link. No relatório entram só as obras citadas no texto,
em ordem alfabética.

## Figuras

Ficam em `figuras/`. Toda figura precisa de título em cima ("Figura N -
...") e fonte embaixo ("Fonte: Elaborado pelos autores (2026)"), conforme a
ABNT.

| Arquivo | Onde entra | Título sugerido |
|---|---|---|
| `figuras/organograma-skycrew-claro.png` (usar esta; o `.svg` é a fonte editável e o `.jpeg` é o original escuro da Laura, só como referência) | Etapa 1, seção "Estrutura organizacional" | Figura 1 - Organograma da SkyCrew |

## Dados fictícios nas figuras

Todo print de tela usa só dados fictícios e leva "(dados fictícios)" na
legenda (ex: "Figura 5 - Tela de reservas (dados fictícios)"). Antes do
print, fechar abas e contas pessoais do navegador. Ver `../docs/10-seguranca.md`.

## Modelo: relatório do PIM III (só local, fora do Git)

O relatório entregue no PIM III (BusSys, empresa fictícia ViaBus, maio de
2026) está na pasta `Relatorio/` da cópia do Alexandre (2ª pessoa). **Ele
não vai para o Git:** a capa tem nome e RA do grupo e os prints têm CPFs
fora da sequência de teste. A pasta está no `.git/info/exclude` (vale só
naquela cópia). Quem precisar do arquivo pede ao Alexandre; nunca copiar
para dentro do repositório sem esse cuidado.

**Nota do PIM III: 8.** Avaliação recebida: "O trabalho tem boa
organização textual e código bem apresentado, mas a formatação é irregular.
Os títulos de seção não seguem um padrão único de fonte. As figuras, em boa
parte, não trazem a indicação de fonte, e as referências, embora citadas,
são poucas para a extensão do documento. São pontos que demandam revisão
normativa."

O que isso vira de regra no PIM IV (é onde o grupo perdeu pontos):

| Problema apontado | Regra para o PIM IV | Como conferir |
|---|---|---|
| Títulos sem padrão único de fonte | Montar o documento com os **estilos do Word** (Título 1 para capítulo, Título 2 e 3 para seções), configurados uma vez com a fonte e o tamanho do manual. Nunca formatar título à mão nem colar texto com a formatação de outro lugar (colar como "só texto") | No painel de navegação do Word, todo título aparece no nível certo; o sumário é gerado automaticamente a partir dos estilos |
| Figuras sem fonte | **Toda** figura e tabela tem título em cima ("Figura N - ...") e fonte embaixo: "Fonte: Elaborado pelos autores (2026)" para print, diagrama ou código do grupo; o autor e o ano para o que vier de fora (ex: "Fonte: OWASP Foundation (2021)") | Contar as figuras e as linhas "Fonte:": os números precisam ser iguais |
| Poucas referências para o tamanho do texto | Citar no texto, no formato autor-data, as referências do `referencias.md` (83 itens: leis, OWASP, Microsoft, Flutter, Docker, métodos). Cada capítulo de etapa cita as tecnologias e normas que usa (ex: Etapa 4 cita ASP.NET Core, Blazor, OWASP; Etapa 7 cita SQL Server e EF Core) | Toda referência da lista final aparece citada no texto, e toda citação do texto está na lista |
| Revisão normativa | Uma pessoa faz só a revisão ABNT no fim (margens, espaçamento, numeração de páginas, sumário, legendas, ordem alfabética das referências), separada da revisão do conteúdo | Checklist "Antes de enviar", abaixo |

**O que aproveitar** (a estrutura funcionou e foi aceita):

- Capa e **folha de rosto** (com o texto "Projeto Integrado Multidisciplinar
  para obtenção do título de Tecnólogo em Análise e Desenvolvimento de
  Sistemas, apresentado à Universidade Paulista - UNIP. Orientador(a): ...").
  A folha de rosto não está na lista "Estrutura obrigatória" acima, mas foi
  usada no PIM III: confirmar no manual do PIM IV.
- Introdução que termina com um parágrafo dizendo o que cada capítulo traz.
- Um capítulo por etapa (aqui: Etapas 1 a 9), cada um fechando com uma
  seção "Considerações sobre ...".
- Capítulo final de integração: como as partes se juntam, resultados x
  objetivos do negócio, **limitações** e **evolução futura** (aqui entram os
  itens "se der tempo" e os avisos por e-mail do ADR-0003, item 23).
- Tabelas de requisitos com o problema de origem de cada um, e "Fonte:
  Elaborado pelos autores (2026)" embaixo de cada tabela e figura.

**O que não repetir** (problemas achados no PIM III):

- Prints com dados que parecem reais e figura chamada "Dados reais do
  BusSys". Aqui: só dados fictícios e legenda "(dados fictícios)" (SEG-52).
- Numeração quebrada: requisitos com números diferentes em duas seções
  (RF01 era ônibus numa e motoristas na outra), Tabela 4 inexistente (pula
  da 3 para a 5), legenda de figura partida em duas linhas, sumário com
  páginas que não batem.
- Célula de tabela com texto colado de outra linha (RF09) e aspas soltas no
  Abstract.
- Referências fora da ordem alfabética, ano citado diferente do ano listado
  (Nielsen 1994 no texto, 1993 na lista) e "Fonte ... (2025)" num trabalho
  de 2026.
- Travessão longo (o traço comprido do Word) no texto: o padrão do grupo é
  o hífen (-).

## Antes de enviar

- [ ] Rodar a verificação de dados fictícios (`../docs/10-seguranca.md`, SEG-50 a SEG-52)
- [ ] Todas as referências usadas estão validadas em `referencias.md` e citadas no texto
- [ ] Checar plágio (a UNIP compara com conteúdo disponível na internet)
- [ ] Conferir se todas as partes obrigatórias do manual foram atendidas
- [ ] Conferir formatação ABNT completa
- [ ] Títulos: todos com os estilos do Word (Título 1, 2 e 3), mesma fonte e
      tamanho; sumário gerado automaticamente (nota do PIM III)
- [ ] Figuras e tabelas: todas com título em cima e "Fonte: ..." embaixo
      (nota do PIM III)
- [ ] Referências: cada capítulo cita as suas; toda citação está na lista e
      toda referência da lista está citada (nota do PIM III)
- [ ] Postar no sistema oficial da UNIP (não há meio alternativo de envio)
