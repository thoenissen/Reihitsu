#!/usr/bin/env bash
# Traces which top-level formatter phases change one C# file across repeated passes.
#
#   scripts/trace.sh <file> [--passes N] [--lang-version <version>] [--no-install]
#
# The input file is never modified. Paths are resolved against the caller's
# working directory, not the repository root.
set -euo pipefail

script_dir="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"

# shellcheck source=lib/dotnet-env.sh
. "$script_dir/lib/dotnet-env.sh"

install_arguments=()
trace_arguments=()

for argument in "$@"; do
    case "$argument" in
        --no-install) install_arguments+=("$argument") ;;
        *) trace_arguments+=("$argument") ;;
    esac
done

reihitsu_ensure_dotnet "${install_arguments[@]+"${install_arguments[@]}"}" --quiet

trace_app="$(reihitsu_repo_root)/scripts/trace/trace.cs"

# Build diagnostics stay out of the trace report on standard output. dotnet run prints the diagnostics of its build
# there, so the app is built on its own first, with that output on standard error, and then run without a build.
dotnet build "$trace_app" "${REIHITSU_BUILD_PROPERTIES[@]}" --verbosity quiet >&2 || exit 2

runner_exit_code=0

dotnet run "$trace_app" "${REIHITSU_BUILD_PROPERTIES[@]}" --no-build -- "${trace_arguments[@]+"${trace_arguments[@]}"}" || runner_exit_code=$?

case "$runner_exit_code" in
    0) exit 0 ;;
    11) exit 1 ;;
    2) exit 2 ;;
    *) exit 2 ;;
esac
