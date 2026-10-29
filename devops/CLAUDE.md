# DevOps & Nuvem - SkyCrew

**Responsável:** Vinícius (3ª pessoa)

## Contexto

Ver `../CLAUDE.md` para o contexto geral e `../docs/08-devops-nuvem.md` para o
resumo voltado ao relatório. Guia de início do Vinícius (mobile + DevOps):
`../mobile/GUIA-VINICIUS.md`.

## Escopo desta pasta

- `docker/` - Dockerfiles e definições de containers
- `ci-cd/` - pipeline de integração e entrega contínua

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
- **Nuvem:** só como arquitetura planejada no `docs/08`. _(escrever o provedor
  escolhido para a proposta, ex: "Azure", e o motivo em uma frase)_
- **CI/CD:** obrigatório = script local em `ci-cd/` que compila e roda os
  testes (backlog item 21); se der tempo = criar as imagens e um arquivo de
  pipeline pronto para o repositório remoto (item 24). Ver `../docs/08`.
