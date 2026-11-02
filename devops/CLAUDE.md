# DevOps & Nuvem - SkyCrew

**Responsável:** Vinícius (3ª pessoa)

## Contexto

Ver `../CLAUDE.md` para o contexto geral e `../docs/08-devops-nuvem.md` para o
resumo voltado ao relatório. Guia de início do Vinícius (mobile + DevOps):
`../mobile/GUIA-VINICIUS.md`.

## Escopo desta pasta

- `docker/` - Dockerfiles e definições de containers
- `ci-cd/` - pipeline de integração e entrega contínua

## Situação (02/11/2026)

**Itens 20 (containers) e 21 (pipeline mínimo) prontos**, feitos pelo
Alexandre (2ª pessoa) com o Claude para o Vinícius focar no mobile:

- `docker/docker-compose.yml` sobe `db`, `mail`, `api` e `web`; passo a
  passo no comentário do topo do arquivo.
- `docker/Dockerfile.api`, `docker/Dockerfile.web` (nginx 1.30 com
  cabeçalhos de segurança, `nginx-web.conf`) e um `.dockerignore` para cada.
- `docker/certificado-exportar.sh`: certificado HTTPS para os containers.
- `ci-cd/pipeline.sh`: compila, testa, procura pacotes com falha, confere o
  compose e, quando o app existir, roda os testes do Flutter.
- SEG-40 a SEG-44 testados (`../docs/10-seguranca.md`, seção 5).

Proposta de nuvem escrita em 02/11/2026 no `../docs/08` (Azure: arquitetura,
serviços com custos fictícios, monitoramento, escala e segurança). Item 24
(pipeline completo) é "se der tempo".

## Dependências

- Depende das ADRs em `../architecture/decisions/` (Isaak, 4ª pessoa). Evoluir em
  paralelo conforme as decisões forem saindo, sem esperar a arquitetura
  100% fechada.

## Segurança e dados fictícios

- Verificações desta frente: `../docs/10-seguranca.md`, SEG-40 a SEG-44.
- `.env.exemplo` começa com o aviso de dados fictícios e só tem valores
  fictícios.

## Convenções

Decididas em 12/10/2026 (ADR-0005):

- **Ambiente:** tudo local em containers, com Docker Compose
  (`docker/docker-compose.yml`): `api`, `web`, `db` e `mail`.
- **Imagens:** um Dockerfile por serviço nosso (`Dockerfile.api`,
  `Dockerfile.web`); banco e e-mail com imagens prontas.
- **Configuração:** só por variável de ambiente (`.env` local, não
  compartilhado; `.env.exemplo` com valores fictícios).
- **Nuvem:** só como arquitetura planejada no `docs/08`. Provedor da
  proposta: **Azure** (Vinícius, 02/11/2026), porque a solução já é .NET +
  SQL Server e o Azure tem serviço gerenciado para cada peça (Container
  Apps, SQL Database, Communication Services, Key Vault, Monitor).
- **CI/CD:** obrigatório = script local em `ci-cd/` que compila e roda os
  testes (backlog item 21); se der tempo = criar as imagens e um arquivo de
  pipeline pronto para o repositório remoto (item 24). Ver `../docs/08`.
