#!/usr/bin/env bash
# Guardrails do repositório SkyCrew (PIM IV - UNIP). Valem só para este projeto.
# Regras completas: CLAUDE.md, seção "Git e guardrails".
#
# Uso:
#   bash .githooks/guardrails.sh verificar   confere se as regras estão ligadas e audita os últimos commits
#   bash .githooks/guardrails.sh commit      chamado pelo hook pre-commit
#   bash .githooks/guardrails.sh push        chamado pelo hook pre-push (lê a entrada do Git)
#
# Liberação: só a PESSOA, nunca o Claude, roda no terminal "SKYCREW_LIBERAR=1 git push"
# quando uma mudança fora da área dela foi combinada com o grupo. Segredos e push
# forçado não têm liberação.

set -u
RAIZ=$(git rev-parse --show-toplevel 2>/dev/null) || { echo "guardrails: fora de um repositório git"; exit 1; }
cd "$RAIZ" || exit 1

ZERO=0000000000000000000000000000000000000000
FRENTES_VALIDAS="web mobile banco negocio"
LIMITE_BYTES=5242880   # 5 MB
LIBERADO=0
[ "${SKYCREW_LIBERAR:-}" = "1" ] && LIBERADO=1

erros=0
avisos=0
falha() { echo "  [BLOQUEADO] $*"; erros=$((erros + 1)); }
aviso() { echo "  [AVISO] $*"; avisos=$((avisos + 1)); }
ok()    { echo "  [OK] $*"; }
# Bloqueia, a não ser que a pessoa tenha liberado (SKYCREW_LIBERAR=1)
liberavel() {
  if [ "$LIBERADO" = "1" ]; then
    echo "  [LIBERADO PELA PESSOA] $*"
    avisos=$((avisos + 1))
  else
    falha "$*"
  fi
}

# De quem é cada caminho. Mesma tabela do CLAUDE.md ("Git e guardrails").
area_de() {
  case "$1" in
    CLAUDE.md|.githooks/*|.claude/*|.gitignore|.gitattributes|.github/*) echo protegido ;;
    LOG.md|README.md|LER-IMPORTANTE.md|docs/pendencias.md|docs/api-contract.md|docs/regras-de-negocio.md|project-management/*|final-document/referencias.md) echo compartilhado ;;
    web/*|docs/04-*|docs/10-*|final-document/*) echo web ;;
    mobile/*|devops/*|docs/05-*|docs/08-*) echo mobile ;;
    database/*|architecture/*|docs/06-*|docs/07-*) echo banco ;;
    docs/01-*|docs/02-*|docs/03-*|docs/09-*) echo negocio ;;
    *) echo sem-dono ;;
  esac
}

# Arquivos que nunca entram no Git
arquivo_proibido() {
  case "$1" in
    *.env.exemplo) return 1 ;;
    .env|*/.env|*.env.*|*.pfx|*.p12|*.pem|*.key|*.jks|*.keystore|*secrets.json|*id_rsa*|PadroesCodigoNET/*) return 0 ;;
  esac
  return 1
}

# Esconde parte do valor achado (a saída pode ir para o contexto do Claude)
mascarar() { sed -E 's/^(...)[^@]*@/\1***@/; s/^([0-9]{3})\.[0-9]{3}\.[0-9]{3}-/\1.***.***-/'; }

# Lê um diff unificado no stdin e procura segredos e dados pessoais nas linhas adicionadas
checar_segredos() {
  local rot="$1" linhas achado
  linhas=$(grep -E '^\+' | grep -vE '^\+\+\+ ' | cut -c2-)
  [ -z "$linhas" ] && return 0

  achado=$(printf '%s\n' "$linhas" | grep -E -e '-----BEGIN [A-Z ]*PRIVATE KEY-----' \
    -e 'ghp_[A-Za-z0-9]{30,}' -e 'github_pat_[A-Za-z0-9_]{30,}' -e 'AKIA[0-9A-Z]{16}' -e 'sk-[A-Za-z0-9_-]{20,}' | head -1)
  [ -n "$achado" ] && falha "$rot: parece chave ou token real"

  achado=$(printf '%s\n' "$linhas" | grep -oE '[A-Za-z0-9._%+-]+@[A-Za-z0-9-]+(\.[A-Za-z0-9-]+)+' \
    | grep -viE '\.example$|@anthropic\.com$|@github\.com$|noreply' | sort -u | head -3 | mascarar | tr '\n' ' ')
  [ -n "$achado" ] && falha "$rot: e-mail que não é fictício (usar o domínio .example): $achado"

  achado=$(printf '%s\n' "$linhas" | grep -oE '(^|[^0-9])[0-9]{3}\.[0-9]{3}\.[0-9]{3}-[0-9]{2}' \
    | grep -oE '[0-9]{3}\.[0-9]{3}\.[0-9]{3}-[0-9]{2}' | grep -v '^000\.000\.' | sort -u | head -3 | mascarar | tr '\n' ' ')
  [ -n "$achado" ] && falha "$rot: CPF que não é de teste (usar 000.000.000-NN): $achado"

  # telefone de teste permitido: (11) 90000-0001 (docs/10-seguranca.md, seção 1)
  achado=$(printf '%s\n' "$linhas" | grep -E '\(?[1-9][0-9]\)?[[:space:]]?9[0-9]{4}-[0-9]{4}' | grep -vE '9000[0-9]-[0-9]{4}' | head -1)
  [ -n "$achado" ] && falha "$rot: parece telefone celular real"

  achado=$(printf '%s\n' "$linhas" | grep -iE 'password=[^;<$"{}[:space:]]{4,}' | grep -viE 'password=(ficticia|<)' | head -1)
  [ -n "$achado" ] && falha "$rot: senha escrita numa string de conexão"

  achado=$(printf '%s\n' "$linhas" | grep -E '^[[:space:]]*[A-Z0-9_]*(SENHA|PASSWORD|SECRET|CHAVE|TOKEN|API_KEY)[A-Z0-9_]*=[^[:space:]]+' \
    | grep -vE '=(TrocarEsta|\$|<|"?\$\{)' | head -1)
  [ -n "$achado" ] && falha "$rot: variável de senha/chave com valor (só o .env.exemplo, com valor TrocarEsta...)"

  achado=$(printf '%s\n' "$linhas" | grep -E '(Jwt|Mfa)(:|__)(Chave|ChaveHmac)"?[[:space:]]+"?[A-Za-z0-9+/=]{24,}' | head -1)
  [ -n "$achado" ] && falha "$rot: chave da API (Jwt/Mfa) escrita no arquivo"
  return 0
}

# Confere um commit: arquivos proibidos, área, migrations e segredos
checar_commit() {
  local c="$1" frente="$2" st cam cam2 area resumo
  resumo=$(git log -1 --format='%h "%s"' "$c")
  while IFS=$'\t' read -r st cam cam2; do
    [ -z "$st" ] && continue
    [ -n "${cam2:-}" ] && cam="$cam2"   # renomeado: vale o caminho novo
    if arquivo_proibido "$cam"; then falha "$resumo: arquivo proibido no Git: $cam"; continue; fi
    case "$cam" in
      database/migrations/*)
        case "$st" in A) ;; *) liberavel "$resumo: altera migration já aplicada ($cam). Criar uma nova 000N_..." ;; esac ;;
    esac
    area=$(area_de "$cam")
    case "$area" in
      protegido)     liberavel "$resumo: altera arquivo de regra ($cam)" ;;
      sem-dono)      liberavel "$resumo: arquivo fora das pastas combinadas ($cam)" ;;
      compartilhado) aviso "$resumo: arquivo compartilhado ($cam). Conferir se não apagou nada de outra pessoa." ;;
      "$frente")     ;;
      *)             liberavel "$resumo: $cam é da frente '$area', não da sua ('$frente')" ;;
    esac
  done < <(git diff-tree --no-commit-id -r -M --name-status "$c")
  # "< <(...)" e não "|": com pipe a função roda num subprocesso e o bloqueio não conta
  checar_segredos "$resumo" < <(git show --format= -U0 "$c" -- . ':(exclude).githooks' ':(exclude).claude')
}

frente_configurada() {
  local f
  f=$(git config --local --get skycrew.frente 2>/dev/null || true)
  case " $FRENTES_VALIDAS " in *" $f "*) [ -n "$f" ] && { echo "$f"; return 0; } ;; esac
  return 1
}

modo_commit() {
  echo "guardrails (commit):"
  local cam tam
  while IFS= read -r cam; do
    [ -z "$cam" ] && continue
    arquivo_proibido "$cam" && falha "arquivo proibido no Git: $cam (tirar com: git restore --staged \"$cam\")"
    tam=$(git cat-file -s ":$cam" 2>/dev/null || echo 0)
    [ "$tam" -gt "$LIMITE_BYTES" ] && falha "arquivo maior que 5 MB: $cam"
  done < <(git diff --cached --name-only --diff-filter=ACMR)
  checar_segredos "commit" < <(git diff --cached -U0 -- . ':(exclude).githooks' ':(exclude).claude')
  if [ "$erros" -gt 0 ]; then
    echo "Commit bloqueado ($erros problema(s)). Segredo e dado pessoal não têm liberação: tirar do arquivo."
    exit 1
  fi
  ok "nenhum segredo ou arquivo proibido"
}

modo_push() {
  echo "guardrails (push):"
  local frente lref lsha rref rsha commits c
  if ! frente=$(frente_configurada); then
    falha "frente não configurada. A pessoa roda uma vez: git config --local skycrew.frente <web|mobile|banco|negocio>"
    exit 1
  fi
  echo "  frente desta cópia: $frente"
  while read -r lref lsha rref rsha; do
    [ -z "${lref:-}" ] && continue
    if [ "$lsha" = "$ZERO" ]; then
      liberavel "apagar a branch remota $rref"
      continue
    fi
    if [ "$rsha" = "$ZERO" ]; then
      commits=$(git rev-list --no-merges "$lsha" --not --remotes=origin)
    else
      if ! git cat-file -e "$rsha" 2>/dev/null; then
        falha "$rref tem commits que você ainda não tem. Rodar: git pull --rebase (nunca push forçado)"
        continue
      fi
      if ! git merge-base --is-ancestor "$rsha" "$lsha"; then
        falha "push forçado em $rref: apagaria commits do GitHub. Sem liberação."
        continue
      fi
      commits=$(git rev-list --no-merges "$rsha..$lsha")
    fi
    for c in $commits; do checar_commit "$c" "$frente"; done
  done
  if [ "$erros" -gt 0 ]; then
    echo "Push bloqueado ($erros problema(s))."
    echo "Se a mudança fora da sua área foi combinada com o grupo, a PESSOA (não o Claude) roda: SKYCREW_LIBERAR=1 git push"
    echo "e registra no LOG.md. Segredo, dado pessoal e push forçado não têm liberação."
    exit 1
  fi
  ok "push liberado ($avisos aviso(s))"
}

modo_verificar() {
  echo "=== Guardrails SkyCrew: verificação ==="
  local f hp frente atras c areas linha
  hp=$(git config --local --get core.hooksPath 2>/dev/null || true)
  if [ "$hp" = ".githooks" ]; then ok "hooks do Git ligados (core.hooksPath=.githooks)"
  else falha "hooks do Git DESLIGADOS. A pessoa roda: git config --local core.hooksPath .githooks"; fi

  for f in .githooks/pre-commit .githooks/pre-push .githooks/guardrails.sh .claude/settings.json .claude/guarda-comandos.sh; do
    [ -f "$f" ] || falha "arquivo de guardrail sumiu: $f"
  done
  if [ -f .claude/settings.json ]; then
    grep -q 'guarda-comandos.sh' .claude/settings.json && grep -q 'guardrails.sh' .claude/settings.json \
      && ok "hooks do Claude Code configurados (.claude/settings.json)" \
      || falha ".claude/settings.json sem os hooks de guardrail"
  fi

  if frente=$(frente_configurada); then ok "frente desta cópia: $frente"
  else falha "frente não configurada. A pessoa roda: git config --local skycrew.frente <web|mobile|banco|negocio>"; fi

  if grep -qx '\.env' .gitignore 2>/dev/null && grep -qx '!\.env\.exemplo' .gitignore; then ok ".gitignore protege o .env"
  else falha ".gitignore não protege mais o .env"; fi
  f=$(git ls-files | while IFS= read -r x; do arquivo_proibido "$x" && echo "$x"; done | head -3)
  [ -n "$f" ] && falha "arquivo proibido dentro do Git: $f"

  f=$(git status --porcelain -- .githooks .claude CLAUDE.md .gitignore .gitattributes 2>/dev/null)
  [ -n "$f" ] && aviso "arquivos de regra com mudança local ainda não enviada: $(echo $f)"

  if timeout 20 git fetch -q origin 2>/dev/null; then
    if ! git diff --quiet origin/main -- .githooks .claude .gitignore 2>/dev/null; then
      aviso "seus guardrails estão diferentes dos da main no GitHub (git diff origin/main -- .githooks .claude)"
    fi
    atras=$(git rev-list --count HEAD..origin/main 2>/dev/null || echo 0)
    [ "$atras" -gt 0 ] && aviso "sua cópia está $atras commit(s) atrás da main. Rodar: git pull --rebase"
    f=$(git reflog show --date=short --format='%gd %gs' refs/remotes/origin/main 2>/dev/null | grep 'forced-update' | head -3)
    [ -n "$f" ] && falha "a main do GitHub já recebeu PUSH FORÇADO (commits podem ter sumido): $f"

    echo "--- Últimos commits da main (auditoria) ---"
    local problemas_antes=$((erros + avisos))
    for c in $(git rev-list --no-merges -15 origin/main); do
      linha=$(git log -1 --date=short --format='%h %ad %an: %s' "$c")
      areas=$(git diff-tree --no-commit-id -r --name-only "$c" | while IFS= read -r x; do area_de "$x"; done | sort -u | tr '\n' ' ')
      case " $areas " in *" protegido "*) aviso "$linha -> mexeu em arquivo de regra (conferir se foi combinado no LOG.md)" ;; esac
      git diff-tree --no-commit-id -r --name-status "$c" | grep -qE $'^[MDR][0-9]*\tdatabase/migrations/' \
        && aviso "$linha -> alterou migration já aplicada"
      git diff-tree --no-commit-id -r --name-only "$c" | while IFS= read -r x; do arquivo_proibido "$x" && echo "$x"; done | grep -q . \
        && falha "$linha -> enviou arquivo proibido (.env, chave...)"
      local n
      n=$(printf '%s\n' $areas | grep -cvE '^(protegido|compartilhado|sem-dono)$')
      [ "$n" -gt 1 ] && aviso "$linha -> mexeu em mais de uma frente: $areas"
      checar_segredos "$linha" < <(git show --format= -U0 "$c" -- . ':(exclude).githooks' ':(exclude).claude')
    done
    [ $((erros + avisos)) -eq "$problemas_antes" ] && ok "últimos 15 commits sem nada estranho"
  else
    aviso "sem acesso ao GitHub agora: auditoria dos commits não rodou"
  fi

  echo "=== Resultado: $erros falha(s), $avisos aviso(s) ==="
  echo "Claude: mostre este resultado à pessoa no começo da sessão. Com falha, não fazer commit nem push"
  echo "até resolver. Nunca usar SKYCREW_LIBERAR, --no-verify, push forçado nem mudar core.hooksPath."
  return 0
}

case "${1:-}" in
  commit)    modo_commit ;;
  push)      modo_push ;;
  verificar) modo_verificar ;;
  *) echo "uso: bash .githooks/guardrails.sh <verificar|commit|push>"; exit 2 ;;
esac
