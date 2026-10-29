#!/usr/bin/env bash
# SkyCrew - roda os scripts do banco, na ordem, dentro do container skycrew-db.
# Sistema acadêmico (PIM IV - UNIP). Todos os dados são fictícios.
# Uso (dentro de devops/docker, com o container rodando): ./banco-inicializar.sh
set -euo pipefail
cd "$(dirname "$0")"

set -a; source .env; set +a

sqlcmd() {
  MSYS_NO_PATHCONV=1 docker exec -e SQLCMDPASSWORD="$SKYCREW_DB_SA_SENHA" skycrew-db \
    /opt/mssql-tools18/bin/sqlcmd -C -I -S localhost -U sa -b "$@"   # -I: QUOTED_IDENTIFIER ligado (exigido pelos índices filtrados)
}

sqlcmd -i /database/migrations/0001_criar_tabelas.sql
sqlcmd -i /database/migrations/0002_procedures_triggers.sql
sqlcmd -i /database/migrations/0003_usuario_aplicacao.sql -v SenhaApp="$SKYCREW_DB_APP_SENHA"
sqlcmd -i /database/seed/dados-teste.sql
echo "Banco SkyCrew pronto."
