#!/usr/bin/env bash
# Proves that a change carries no compiled behavior.
#
#   scripts/verify-text-only.sh [--base <rev>] [--head <rev>] [--exclude <path>]... [--no-install]
#
# Defaults to the merge base with origin/main and HEAD. Use `--head worktree`
# to include uncommitted changes. `--exclude <path>`, repeatable, leaves one
# repository-relative path out of the proof as if it had not changed; the
# verdict line then ends with `; excluded: <n> path(s)`. A documentation edit is a legitimate
# comment-only change: it is reported, and it never fails the proof.
#
# Exit codes: 0 proven text-only, 1 not proven, 2 tool or setup error.
#
# The single `TEXT-ONLY PROOF: …` line is the quotable evidence the squad records
# when it admits a comment-only change to the docs lane or applies a text cleanup
# after a passing audit.
set -uo pipefail

script_dir="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"

# shellcheck source=lib/dotnet-env.sh
. "$script_dir/lib/dotnet-env.sh"

install_arguments=()
proof_arguments=()

for argument in "$@"; do
    case "$argument" in
        --no-install) install_arguments+=("$argument") ;;
        *) proof_arguments+=("$argument") ;;
    esac
done

if ! reihitsu_ensure_dotnet "${install_arguments[@]+"${install_arguments[@]}"}" --quiet; then
    exit 2
fi

repository_root="$(reihitsu_repo_root)"

proof_app="$repository_root/scripts/proof/verify-text-only.cs"

reihitsu_build_app "$proof_app" || exit 2

# The tool inspects the repository this script belongs to, whatever the caller's working directory is
dotnet run "$proof_app" --no-build -- --repository "$repository_root" "${proof_arguments[@]+"${proof_arguments[@]}"}"
