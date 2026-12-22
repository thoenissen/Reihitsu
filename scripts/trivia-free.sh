#!/usr/bin/env bash
# Measures how completely the formatter decides the gaps between tokens by itself.
#
#   scripts/trivia-free.sh [<corpus-directory-or-clone-url> ...] [--no-install]
#
# For every C# file of each corpus, the file without comments is formatted (A), and its tokens,
# written again with only the separators the lexer needs, are formatted too (B); the file passes
# when A and B are the same text apart from line endings, the end of the file, and accepted gaps:
# authored wraps within 150 characters and authored blank lines between statements, switch-
# expression arms, or collection elements (scripts/README.md states the rule). The report gives
# per corpus the counts, the files left out, and the differing and the accepted gaps, grouped by
# class with counts, files, and one example each, and ends with one
# `TRIVIA-FREE: <passed> / <measured> passed (<rate> %), <accepted> accepted gaps` line over all
# corpora.
# Without a corpus, it measures src/ of the Reihitsu checkout the current directory lies in and
# https://github.com/thoenissen/Scruffy.
# A clone URL is cloned shallowly into a temporary directory, which is deleted afterwards. Paths
# resolve against the caller's working directory; the corpora are only read.
#
# Exit codes: 0 the measurement ran, whatever its pass rate; 2 the command could not run.
set -euo pipefail

script_dir="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"

# shellcheck source=lib/dotnet-env.sh
. "$script_dir/lib/dotnet-env.sh"

install_arguments=()
runner_arguments=()
positional_only=0

for argument in "$@"; do
    if [[ "$positional_only" -eq 0 && "$argument" == "--" ]]; then
        positional_only=1
        runner_arguments+=("$argument")

        continue
    fi

    if [[ "$positional_only" -eq 0 && "$argument" == "--no-install" ]]; then
        install_arguments+=("$argument")

        continue
    fi

    runner_arguments+=("$argument")
done

if ! reihitsu_ensure_dotnet "${install_arguments[@]+"${install_arguments[@]}"}" --quiet; then
    exit 2
fi

runner_app="$(reihitsu_repo_root)/scripts/trivia-free/trivia-free.cs"

reihitsu_build_app "$runner_app" "${REIHITSU_BUILD_PROPERTIES[@]}" || exit 2

runner_exit_code=0

dotnet run "$runner_app" "${REIHITSU_BUILD_PROPERTIES[@]}" --no-build -- "${runner_arguments[@]+"${runner_arguments[@]}"}" || runner_exit_code=$?

case "$runner_exit_code" in
    0) exit 0 ;;
    *) exit 2 ;;
esac
