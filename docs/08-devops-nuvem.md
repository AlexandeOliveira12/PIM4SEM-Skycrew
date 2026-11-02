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

**Provedor da proposta: Microsoft Azure** (decidido pelo Vinícius, 3ª
pessoa, em 02/11/2026). Motivo: a solução já usa tecnologias da Microsoft
(.NET, Blazor e SQL Server), e o Azure tem serviço gerenciado para cada uma
delas, então as mesmas imagens e o mesmo banco sobem sem reescrever o código
(MICROSOFT, 2026, R64 a R69).

| Peça | Hoje (local, Docker Compose) | Planejada (Azure, evolução futura) |
|---|---|---|
| API (.NET) | container `api` | Azure Container Apps (mesma imagem) |
| Web (Blazor) | container `web` (nginx) | Azure Container Apps (mesma imagem) |
| Imagens | criadas na máquina (`docker compose build`) | Azure Container Registry |
| Banco | container `db` (SQL Server 2022) | Azure SQL Database |
| E-mail do MFA | container `mail` (Mailpit, caixa falsa) | Azure Communication Services (Email) |
| Senhas e chaves | arquivo `.env` local | Azure Key Vault |
| Saúde e logs | `GET /health` e `docker logs` | Azure Monitor e Application Insights |
| App Mobile | emulador -> `https://10.0.2.2:5001` | celular -> endereço HTTPS público da API |

```
 Hoje (local)                              Planejada (Azure)

 App (emulador)   Navegador                App (celular)    Navegador
      |               |                         |               |
      v               v                         v               v
 +---------+    +---------+               +----------------------------+
 |   api   |<---|   web   |               | Azure Container Apps       |
 +---------+    +---------+               |   api  <---  web           |
   |     |                                +----------------------------+
   v     v                                   |        |          |
 +----+ +------+                             v        v          v
 | db | | mail |                      Azure SQL   Communication  Key Vault
 +----+ +------+                      Database    Services Email (segredos)
 (tudo no mesmo computador)            (rede privada)  + Azure Monitor (logs)
```

A troca de local para nuvem é só de configuração: as variáveis de ambiente
que hoje vêm do `.env` (conexão do banco, servidor de e-mail, chaves) passam
a vir do Key Vault, como prevê o ADR-0005.

## Serviços utilizados

> Todos os custos abaixo são **valores fictícios**, criados para o
> exercício acadêmico. Não são cotações reais do Azure.

| Serviço (Azure) | Para que serve na SkyCrew | Custo mensal |
|---|---|---|
| Azure Container Apps | Roda os containers da API e do Web, com HTTPS e escala automática | R$ 320,00 (valor fictício) |
| Azure Container Registry (plano Basic) | Guarda as imagens `skycrew-api` e `skycrew-web` criadas pelo pipeline | R$ 30,00 (valor fictício) |
| Azure SQL Database | Banco SkyCrew gerenciado (backup automático, procedures e triggers do `docs/07`) | R$ 450,00 (valor fictício) |
| Azure Communication Services (Email) | Envia os códigos do MFA e os avisos de conta no lugar do Mailpit | R$ 25,00 (valor fictício) |
| Azure Key Vault | Guarda as senhas do banco e as chaves do JWT e do HMAC | R$ 10,00 (valor fictício) |
| Azure Monitor + Application Insights | Logs, alertas e teste de disponibilidade da rota `GET /health` | R$ 90,00 (valor fictício) |
| **Total** | | **R$ 925,00 por mês (valor fictício)** |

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

**Como ficou (02/11/2026, feito pelo Alexandre, 2ª pessoa, com o Claude):**

| Serviço | Imagem | Endereço | O que faz |
|---|---|---|---|
| `db` | SQL Server 2022 CU27 (versão fixa pelo digest) | `127.0.0.1:1433` | Banco, com os dados num volume (`skycrew-dados`) |
| `mail` | Mailpit `v1.32.0` | `http://localhost:8025` | Caixa de e-mail falsa: recebe os códigos do MFA |
| `api` | `skycrew-api` (`Dockerfile.api`) | `https://localhost:5001` | API REST; espera o banco ficar pronto para subir |
| `web` | `skycrew-web` (`Dockerfile.web`, nginx 1.30) | `https://localhost:5002` | Telas do Blazor e cabeçalhos de segurança |

- **Imagens em 2 estágios:** um estágio com o SDK do .NET compila; a imagem
  final leva só o necessário para rodar (runtime do ASP.NET para a API,
  nginx para o Web). A API roda com um usuário sem privilégio de
  administrador (Microsoft, 2026, R57).
- **HTTPS:** a API e o Web usam o certificado de desenvolvimento do .NET,
  exportado para uma pasta fora do repositório pelo
  `certificado-exportar.sh` e montado só para leitura (R58).
- **Saúde:** cada serviço tem uma checagem (`healthcheck`). A API só sobe
  com o banco "healthy" e o Web só sobe com a API "healthy".
- **Cabeçalhos de segurança no Web:** o nginx manda `X-Frame-Options`,
  `X-Content-Type-Options`, `Referrer-Policy` e CSP (OWASP, 2026, R59), e
  manda para `https://` quem abrir com `http://`.
- **Versões:** nenhuma imagem `latest` (SEG-44). O nginx é da linha estável
  1.30, que corrige as falhas publicadas até 02/11/2026; a 1.27 era afetada
  por 4 delas (NGINX, 2026, R56).
- **Rede:** todas as portas presas em `127.0.0.1`: só o próprio computador
  acessa.

Passo a passo para subir: comentário no topo do `docker-compose.yml`.

## Pipeline CI/CD

Escopo decidido em 12/10/2026 (`project-management/backlog.md`):

- **Obrigatório (item 21):** um script local em `devops/ci-cd/` que compila a
  API e o Web, roda os testes e para no primeiro erro. Ele é o pipeline do
  projeto enquanto o repositório remoto não sobe.
- **Se der tempo (item 24):** o mesmo passo a passo criando as imagens Docker,
  e um arquivo de pipeline pronto para o repositório remoto (ex: GitHub
  Actions), ativado quando o Alexandre subir o repositório.

**Script (02/11/2026):** `devops/ci-cd/pipeline.sh`. Roda com
`bash devops/ci-cd/pipeline.sh` e para no primeiro erro:

1. Compila a API e o Web, tratando aviso como erro.
2. Roda os testes automáticos da API (79 em 02/11/2026).
3. Procura pacotes com falha de segurança conhecida (SEG-19).
4. Confere se o `docker-compose.yml` está certo.
5. Se o app Flutter existir: `flutter analyze` e `flutter test`.
6. Com `--imagens`: cria as imagens da API e do Web.

Resultado em 02/11/2026: "PIPELINE OK" (o passo 5 foi pulado porque o app
ainda não existe).

Rodado de novo em 02/11/2026, já com o app Flutter (Vinícius, 3ª pessoa):
"PIPELINE OK", com os 79 testes da API e, no passo 5, `flutter analyze` sem
aviso e os 30 testes do app passando.

**Proposta para a nuvem (se der tempo, item 24):** o mesmo passo a passo
num pipeline do GitHub Actions que, a cada envio para a `main`, roda os
testes, cria as imagens, guarda no Azure Container Registry e atualiza o
Azure Container Apps (MICROSOFT, 2026, R64 e R65). Não foi feito: fica
como evolução futura.

## Monitoramento

- **Hoje (local):** a rota `GET /health` da API diz se ela está no ar, e o
  Docker usa essa rota para marcar o container como saudável. Os logs saem na
  saída do container (`docker logs api`).
- **Planejado (nuvem):** o serviço de monitoramento do provedor chama
  `GET /health` e avisa quando a API sai do ar; os logs vão para o serviço de
  logs do provedor. No Azure: um teste de disponibilidade do
  **Application Insights** chama `GET /health` a cada 5 minutos e o
  **Azure Monitor** manda um alerta por e-mail para a equipe de TI quando a
  API falha 2 vezes seguidas; os logs dos containers vão para o
  **Log Analytics** (parte do Azure Monitor), onde dá para pesquisar erros
  por data (MICROSOFT, 2026, R68).

## Escalabilidade

A API não guarda sessão na memória (a sessão fica no JWT e no banco,
ADR-0003). Por isso, na nuvem, dá para subir mais cópias da API quando o uso
aumentar, sem mudar o código. O banco gerenciado pode crescer de plano
conforme o volume de reservas.

Regra de escala proposta no Azure Container Apps (MICROSOFT, 2026, R64):

- **API:** no mínimo 1 cópia (para não demorar na primeira chamada) e no
  máximo 5. Sobe uma cópia a mais quando passar de 50 pedidos ao mesmo
  tempo por cópia ou quando o uso de CPU passar de 70%; volta a diminuir
  quando o uso cai.
- **Web:** no mínimo 1 e no máximo 3 cópias, pela mesma regra de pedidos
  (o Web só entrega arquivos, então precisa de menos).
- **Banco:** começa num plano pequeno do Azure SQL Database e muda de plano
  quando o uso passar de 80% por vários dias seguidos (decisão manual da TI,
  com o alerta do Azure Monitor).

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
- No Azure: os segredos ficam no **Key Vault** e a API lê os valores pela
  identidade gerenciada do Container Apps, sem senha escrita em lugar
  nenhum; o Azure SQL Database fica numa rede privada (endpoint privado),
  só acessível pela API (MICROSOFT, 2026, R66 e R67).
