# ADR 0005 - Ambiente Local com Containers e Nuvem como Evolução

**Status:** Aceito (decidido em 12/10/2026)
**Data:** 12/10/2026
**Responsável:** Vinícius (3ª pessoa) -> Decidido por Alexandre (2ª pessoa), Vinícius revisa

## Contexto

A Etapa 8 do manual ("Infraestrutura em Nuvem e DevOps") pede arquitetura em
nuvem, serviços utilizados, containers, pipeline CI/CD, monitoramento,
escalabilidade e segurança. O grupo não vai contratar um provedor de nuvem
durante o PIM: todo o desenvolvimento e a demonstração rodam no computador de
cada um. Era preciso decidir como o sistema roda agora e como a Etapa 8 fica
coberta sem implantação real em nuvem.

## Decisão

**1. Agora: tudo local, em containers (Docker Compose).**

Um arquivo `devops/docker/docker-compose.yml` sobe 4 serviços:

| Serviço | O que é | Porta local (ex) |
|---|---|---|
| `api` | `SkyCrew.Api` (ADR-0001), imagem criada por `devops/docker/Dockerfile.api` | 5001 (HTTPS) |
| `web` | `SkyCrew.Web` (Blazor), imagem criada por `devops/docker/Dockerfile.web` | 5002 (HTTPS) |
| `db` | SQL Server em container (imagem oficial da Microsoft) | 1433 |
| `mail` | Caixa de e-mail falsa (ex: smtp4dev ou Mailpit), que recebe os códigos do MFA (ADR-0003) | 25 (SMTP) e uma página web para ler os e-mails |

O app Mobile roda no emulador ou no celular e acessa a API local
(`docs/api-contract.md`, "Base URL").

**2. Feito para subir para a nuvem depois sem reescrever nada.** Regras para o
código e os containers:

- **Configuração por variável de ambiente:** string de conexão do banco,
  endereço do servidor de e-mail, chaves do JWT e do HMAC (ADR-0003) e URLs
  ficam em variáveis de ambiente, nunca no código. Na nuvem, só os valores
  mudam.
- **As mesmas imagens:** as imagens de `api` e `web` usadas localmente são as
  mesmas que iriam para a nuvem.
- **API sem estado:** a sessão fica no JWT e no banco (refresh token,
  ADR-0003), não na memória da API. Assim, dá para rodar várias cópias da API
  ao mesmo tempo (escalabilidade).
- **E-mail trocável:** a caixa falsa local vira um serviço de e-mail real só
  trocando o endereço SMTP nas variáveis.
- **Banco pelos scripts:** o banco é criado pelos scripts numerados de
  `database/migrations/` (ADR-0004), do mesmo jeito em qualquer ambiente.
- **Rota de saúde:** a API tem `GET /health` (responde se está no ar), usada
  pelo Docker localmente e pelo monitoramento na nuvem.
- **Logs na saída padrão:** a API escreve os logs na saída do container
  (`docker logs`); na nuvem, eles vão para o serviço de logs do provedor.

**3. Nuvem: arquitetura planejada, documentada na Etapa 8.** O `docs/08`
descreve como o sistema rodaria na nuvem (provedor, serviços, custos
fictícios, monitoramento, escalabilidade e segurança), como evolução futura. O
provedor usado nessa proposta é escolha do Vinícius (`docs/pendencias.md`,
item 6).

## Alternativas consideradas

- Implantar de verdade em um provedor de nuvem - descartada: custo, conta de
  estudante e configuração fora do prazo do PIM.
- Rodar tudo direto no computador, sem containers - descartada: cada pessoa
  teria que instalar SQL Server e o resto à mão, e a passagem para a nuvem
  seria mais difícil.
- Documentar só a nuvem, sem ambiente local organizado - descartada: o sistema
  precisa rodar de verdade para a demonstração e os testes.

## Consequências

- **DevOps (Vinícius):** criar o `docker-compose.yml` e os 2 Dockerfiles;
  escrever no `docs/08` a arquitetura de nuvem proposta; configurar o HTTPS
  local nos containers (certificado de desenvolvimento).
- **Web/API (Alexandre):** ler toda configuração de variáveis de ambiente;
  criar a rota `GET /health`; logs na saída padrão.
- **Banco (Isaak):** os scripts de `database/migrations/` rodam no container
  `db` em ordem numérica.
- **Mobile (Vinícius):** nada muda: o app usa a API local.
- **Relatório (Etapa 8):** mostra o ambiente local real (containers) e a
  arquitetura de nuvem planejada, explicando que o sistema já foi feito para
  essa mudança.

## Conferência com o código (02/11/2026)

Feita pelo Alexandre (2ª pessoa), no lugar do Isaak (4ª pessoa), com o Claude,
comparando este ADR com o código em `web/src/`, `mobile/` e `database/`. A
decisão foi seguida: o Docker Compose sobe `db`, `mail`, `api` e `web`, todos
com versão fixa e portas só em `127.0.0.1`; configuração por variável de
ambiente (`.env`, fora do Git), `GET /health` e logs na saída padrão
(SEG-40 a SEG-44 testados). Diferenças:

- **Caixa de e-mail (`mail`):** é o Mailpit, com SMTP na porta 1025 e a
  página de leitura em `http://localhost:8025` (não a porta 25).
- **Web:** o Blazor WebAssembly é servido por um nginx 1.30 no container,
  com HTTPS e cabeçalhos de segurança (`devops/docker/nginx-web.conf`).
- **Provedor da proposta (seção 3):** escolhido pelo Vinícius (3ª pessoa) em
  02/11/2026: Microsoft Azure. Serviços, custos fictícios e escala no
  `docs/08`.
