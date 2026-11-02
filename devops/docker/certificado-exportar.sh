#!/usr/bin/env bash
# SkyCrew - exporta o certificado HTTPS de desenvolvimento do .NET para a API e o
# Web em container usarem (os dois atendem em https://localhost).
# Sistema acadêmico (PIM IV - UNIP). Todos os dados são fictícios.
#
# Uso (uma vez em cada computador, dentro de devops/docker):
#   ./certificado-exportar.sh
# Antes, o certificado precisa ser confiável no seu computador:
#   dotnet dev-certs https --trust     (abre uma janela do Windows: clicar em "Sim")
#
# Os arquivos ficam FORA do repositório (pasta .skycrew/certs do seu usuário),
# porque têm a chave privada do certificado (SEG-40). Nunca copiar para o repo.
set -euo pipefail

DESTINO="${1:-$HOME/.skycrew/certs}"
mkdir -p "$DESTINO"

# Gera localhost.pem (certificado) e localhost.key (chave), sem senha.
dotnet dev-certs https --export-path "$DESTINO/localhost.pem" --format PEM --no-password

# O Docker Desktop no Windows precisa do caminho no formato C:/Users/...
if command -v cygpath >/dev/null 2>&1; then
  CAMINHO="$(cygpath -m "$DESTINO")"
else
  CAMINHO="$DESTINO"
fi

echo
echo "Certificado exportado em: $CAMINHO"
echo "Confira se o .env (nesta pasta) tem a linha:"
echo "SKYCREW_CERTS_DIR=$CAMINHO"
