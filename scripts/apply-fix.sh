#!/usr/bin/env bash
# Runs the code-fix surface of one diagnostic ID over a directory of fixtures, or lists its
# diagnostics without applying a fix.
#
#   scripts/apply-fix.sh <diagnostic-id> <fixture-directory> [--max-iterations N] [--lang-version <version>] [--config <file>] [--no-install]
#   scripts/apply-fix.sh --diagnostics-only <diagnostic-id> <fixture-directory> [--lang-version <version>] [--config <file>] [--no-install]
#
# Every C# file below the directory is analyzed and fixed under LF and under CRLF, and each
# arm reports a status token plus the unified diff the fix produced. With --diagnostics-only,
# each arm instead lists every diagnostic of the ID with its span and message, also for a rule
# without a code fix, and applies no fix. --config names the Reihitsu configuration file the
# rule reads; without it, no fixture has one. The fixtures are only read. Paths are resolved
# against the caller's working directory, not the repository root, so the fixture directory
# can live anywhere — a read-only workflow keeps it outside the repository and removes it
# afterwards.
#
# Exit codes: 0 every fixture reached a supported end state (including "no diagnostic" and
# "no fix offered"), 1 a fixture never stopped reporting the diagnostic, 2 the command could
# not run. The diagnostics-only listing exits with 0 or 2 only. A tool failure therefore never
# reads as a clean sweep.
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

runner_app="$(reihitsu_repo_root)/scripts/apply-fix/apply-fix.cs"

reihitsu_build_app "$runner_app" "${REIHITSU_BUILD_PROPERTIES[@]}" || exit 2

runner_exit_code=0

dotnet run "$runner_app" "${REIHITSU_BUILD_PROPERTIES[@]}" --no-build -- "${runner_arguments[@]+"${runner_arguments[@]}"}" || runner_exit_code=$?

case "$runner_exit_code" in
    0) exit 0 ;;
    11) exit 1 ;;
    2) exit 2 ;;
    *) exit 2 ;;
esac
