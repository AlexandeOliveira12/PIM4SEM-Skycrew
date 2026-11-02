#!/usr/bin/env bash
# SkyCrew - pipeline mínimo (backlog item 21, docs/08 "Pipeline CI/CD").
# Sistema acadêmico (PIM IV - UNIP). Todos os dados são fictícios.
#
# Compila, testa e confere o projeto inteiro. Para no primeiro erro.
# Uso (de qualquer pasta): bash devops/ci-cd/pipeline.sh
# Opcional: bash devops/ci-cd/pipeline.sh --imagens   (também cria as imagens Docker)
#
# Atenção: com a API ou o Web rodando por "dotnet run", a compilação falha
# (o Windows trava os arquivos). Parar antes, ou usar a versão em Docker.
set -euo pipefail

RAIZ="$(cd "$(dirname "$0")/../.." && pwd)"
cd "$RAIZ"
SOLUCAO="web/src/SkyCrew.sln"
passo() { echo; echo "==== $1"; }

passo "1/6 Compilar a API e o Web"
dotnet build "$SOLUCAO" -c Release --nologo -warnaserror

passo "2/6 Testes automáticos da API"
dotnet test "$SOLUCAO" -c Release --no-build --nologo

passo "3/6 Pacotes com falha de segurança conhecida (SEG-19)"
RELATORIO="$(dotnet list "$SOLUCAO" package --vulnerable --include-transitive --format json)"
if echo "$RELATORIO" | grep -q '"vulnerabilities"'; then
  echo "$RELATORIO"
  echo "FALHOU: há pacote com falha conhecida. Atualizar o pacote antes de seguir."
  exit 1
fi
echo "Nenhum pacote com falha conhecida."

passo "4/6 Arquivo do Docker Compose"
# Usa o .env.exemplo (valores fictícios) só para conferir se o arquivo está certo.
docker compose -f devops/docker/docker-compose.yml --env-file devops/docker/.env.exemplo config --quiet
echo "docker-compose.yml válido."

passo "5/6 App mobile (Flutter)"
if [ -f mobile/pubspec.yaml ] && command -v flutter >/dev/null 2>&1; then
  (cd mobile && flutter pub get && flutter analyze && flutter test)
else
  echo "Pulado: o app Flutter ainda não existe em mobile/ ou o Flutter não está instalado."
fi

passo "6/6 Imagens Docker"
if [ "${1:-}" = "--imagens" ]; then
  docker compose -f devops/docker/docker-compose.yml --env-file devops/docker/.env.exemplo build api web
else
  echo "Pulado (usar --imagens para criar as imagens da API e do Web)."
fi

echo
echo "PIPELINE OK"
