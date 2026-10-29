# Infraestrutura em Nuvem e DevOps

**Responsável:** Vinícius (3ª pessoa)
**Etapa do manual:** Etapa 8 - Infraestrutura em Nuvem e DevOps
**Disciplina aplicada:** Cloud Computing e DevOps

> Depende das decisões registradas em `architecture/decisions/` (Isaak, 4ª pessoa).
> Não precisa esperar a arquitetura estar 100% fechada - evoluir em paralelo
> conforme as ADRs forem saindo.
>
> **Decidido em 12/10/2026 (ADR-0005):** o desenvolvimento e a demonstração
> rodam **local, em containers** (API, Web, banco e caixa de e-mail falsa). A
> nuvem é a **arquitetura planejada para o futuro**: esta etapa descreve como o
> sistema subiria para a nuvem, e o código já é feito para essa mudança.

## Arquitetura em nuvem

**Hoje (local):** o Docker Compose sobe 4 containers no computador: `api`,
`web`, `db` (SQL Server) e `mail` (caixa de e-mail falsa). O Blazor e o app
Mobile chamam a API; a API usa o banco e envia os códigos do MFA para a caixa
falsa (ADR-0005).

**Planejada (nuvem, evolução futura):** as mesmas imagens de `api` e `web`
rodam em um serviço de containers do provedor, o banco vira um SQL Server
gerenciado e a caixa falsa vira um serviço de e-mail real, só trocando as
variáveis de ambiente.

_(desenhar as duas arquiteturas (local e nuvem) lado a lado e escolher o
provedor da proposta, ex: "Azure - Web e API no Azure Container Apps, banco no
Azure SQL Database". Responsável: Vinícius)_

## Serviços utilizados

_(listar cada serviço do provedor escolhido, para que serve e o custo mensal
fictício, um por linha, ex: "serviço de containers - roda a API e o Web - R$
300,00 por mês (valor fictício)". Precisa cobrir: containers, banco
gerenciado, e-mail, logs/monitoramento e guarda de segredos)_

## Containers

Arquivos em `devops/docker/` (ADR-0005):

- `docker-compose.yml` - sobe os 4 serviços juntos (`api`, `web`, `db`,
  `mail`).
- `Dockerfile.api` e `Dockerfile.web` - criam as imagens da API e do Blazor.
- `db` e `mail` usam imagens prontas (SQL Server oficial da Microsoft e a
  caixa de e-mail falsa escolhida, ex: smtp4dev ou Mailpit).
- Toda configuração (banco, e-mail, chaves) entra por variável de ambiente.
  Os valores locais ficam em um arquivo `.env` que não é compartilhado; um
  `.env.exemplo` mostra os nomes, com valores fictícios.

## Pipeline CI/CD

Escopo decidido em 12/10/2026 (`project-management/backlog.md`):

- **Obrigatório (item 21):** um script local em `devops/ci-cd/` que compila a
  API e o Web, roda os testes e para no primeiro erro. Ele é o pipeline do
  projeto enquanto o repositório remoto não sobe.
- **Se der tempo (item 24):** o mesmo passo a passo criando as imagens Docker,
  e um arquivo de pipeline pronto para o repositório remoto (ex: GitHub
  Actions), ativado quando o Alexandre subir o repositório.

_(escrever o nome do script e o que ele faz, passo a passo, ex:
"devops/ci-cd/pipeline.ps1: dotnet build, dotnet test, flutter analyze")_

## Monitoramento

- **Hoje (local):** a rota `GET /health` da API diz se ela está no ar, e o
  Docker usa essa rota para marcar o container como saudável. Os logs saem na
  saída do container (`docker logs api`).
- **Planejado (nuvem):** o serviço de monitoramento do provedor chama
  `GET /health` e avisa quando a API sai do ar; os logs vão para o serviço de
  logs do provedor. _(escrever o nome desses serviços no provedor escolhido)_

## Escalabilidade

A API não guarda sessão na memória (a sessão fica no JWT e no banco,
ADR-0003). Por isso, na nuvem, dá para subir mais cópias da API quando o uso
aumentar, sem mudar o código. O banco gerenciado pode crescer de plano
conforme o volume de reservas. _(escrever a regra de escala proposta, ex:
"uma cópia a mais da API quando o uso de CPU passar de 70%")_

## Segurança

HTTPS obrigatório em todos os ambientes (requisito da flag `Secure` do
ADR-0002 - ver ../architecture/decisions/0002-estrategia-autenticacao-seguranca.md).
Localmente, os containers usam o certificado de desenvolvimento do ASP.NET
Core.

- Senhas, chaves do JWT e do HMAC e a string de conexão ficam fora do código
  (variáveis de ambiente; na nuvem, o serviço de segredos do provedor).
- A API conecta no banco com um usuário de permissão mínima, nunca `sa`
  (`docs/07`, "Mecanismos de segurança").
- Só a API fica exposta para o Web e o Mobile; o banco não aceita conexão de
  fora da rede dos containers (na nuvem, rede privada).
