#!/usr/bin/env bash
# Guardrail do Claude Code, só neste projeto (SkyCrew). Roda antes de cada comando de
# terminal e de cada edição de arquivo do Claude. Regras: CLAUDE.md, "Git e guardrails".
#
# Comando perigoso: bloqueia (exit 2) e explica o motivo ao Claude.
# Edição de arquivo de guardrail: pede confirmação da pessoa.

entrada=$(cat)

bloquear() {
  echo "GUARDRAIL SkyCrew: bloqueado - $1." >&2
  echo "Regra no CLAUDE.md, seção 'Git e guardrails'. Se for mesmo necessário, explique à pessoa e" >&2
  echo "peça que ELA rode o comando no terminal (prefixo !). O Claude não contorna este bloqueio." >&2
  exit 2
}

ferramenta=$(printf '%s' "$entrada" | grep -oE '"tool_name"[[:space:]]*:[[:space:]]*"[^"]*"' | head -1 | sed -E 's/.*"([^"]*)"$/\1/')

case "$ferramenta" in
  Edit|Write|NotebookEdit|MultiEdit)
    caminho=$(printf '%s' "$entrada" | grep -oE '"(file_path|notebook_path)"[[:space:]]*:[[:space:]]*"[^"]*"' | head -1 | sed -E 's/.*:[[:space:]]*"([^"]*)"$/\1/' | sed 's#\\\\#/#g; s#\\#/#g')
    case "$caminho" in
      */.githooks/*|.githooks/*|*/.claude/settings*.json|.claude/settings*.json|*/.claude/guarda-comandos.sh|.claude/guarda-comandos.sh)
        printf '%s\n' '{"hookSpecificOutput":{"hookEventName":"PreToolUse","permissionDecision":"ask","permissionDecisionReason":"GUARDRAIL SkyCrew: este arquivo faz parte das regras de seguranca do projeto. So altere se a pessoa pediu explicitamente."}}'
        exit 0 ;;
    esac
    exit 0 ;;
esac

# Comando de terminal (Bash ou PowerShell): pega o campo "command" sem depender de jq
cmd=$(printf '%s' "$entrada" | tr '\n' ' ' | sed -n 's/.*"command"[[:space:]]*:[[:space:]]*"\(.*\)$/\1/p' | sed 's/","[A-Za-z_]*"[[:space:]]*:.*$//; s/"[[:space:]]*}[[:space:]]*}*[[:space:]]*$//')
[ -z "$cmd" ] && exit 0

tem() { printf '%s' "$cmd" | grep -qiE -e "$1"; }
S='[^|;&]*'   # "qualquer coisa dentro do mesmo comando"

tem "git${S}push${S}(--force|--force-with-lease|[[:space:]]-[a-zA-Z]*f\b|[[:space:]]\+[^[:space:]]+)" && bloquear "push forçado (apagaria commits de outra pessoa no GitHub)"
tem "git${S}push${S}(--delete|[[:space:]]:[^[:space:]])" && bloquear "apagar branch no GitHub"
tem '--no-verify' && bloquear "--no-verify pula os guardrails do Git"
tem "git${S}commit${S}[[:space:]]-[a-zA-Z]*n[a-zA-Z]*\b" && bloquear "commit -n pula os guardrails do Git"
tem "git${S}reset${S}--hard" && bloquear "git reset --hard descarta mudanças sem volta"
tem "git${S}clean${S}[[:space:]]-[a-zA-Z]*f" && bloquear "git clean -f apaga arquivos sem volta"
tem "git${S}branch${S}[[:space:]]-D\b" && bloquear "apagar branch sem conferir se foi juntada"
tem "core\.hooksPath[=[:space:]]+[^-[:space:]|;&]" && bloquear "mudar core.hooksPath desliga os guardrails do Git"
tem "unset${S}core\.hooksPath" && bloquear "desligar os guardrails do Git"
tem "skycrew\.frente[=[:space:]]+[^-[:space:]|;&]" && bloquear "a frente (skycrew.frente) é escolhida pela pessoa, não pelo Claude"
tem "unset${S}skycrew\.frente" && bloquear "a frente (skycrew.frente) é escolhida pela pessoa"
tem 'SKYCREW_LIBERAR' && bloquear "a liberação (SKYCREW_LIBERAR) é só da pessoa, nunca do Claude"
tem "git${S}config${S}--global" && bloquear "configuração global: tudo deste projeto fica só neste projeto (git config --local)"
tem "docker${S}compose${S}down${S}(-v\b|--volumes)" && bloquear "docker compose down -v apaga o banco"
tem "docker${S}(volume${S}(rm|prune)|system${S}prune)" && bloquear "apagar volumes do Docker apaga o banco"
tem "(rm|mv|cp|tee|chmod|truncate|Remove-Item|Move-Item|Copy-Item|Set-Content|Out-File|Add-Content|sed${S}-i)${S}(\.githooks|\.claude[/\\\\]+(settings|guarda))" && bloquear "alterar arquivo de guardrail pelo terminal (use a ferramenta de edição, que pede confirmação)"
tem ">[[:space:]]*[^&[:space:]]*(\.githooks|\.claude[/\\\\]+(settings|guarda))" && bloquear "sobrescrever arquivo de guardrail"
tem "git${S}(checkout|restore|rm)${S}(\.githooks|\.claude)" && bloquear "desfazer ou apagar arquivo de guardrail"

exit 0
