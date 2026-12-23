#!/usr/bin/env bash
# Compiles a fixture file, or every C# file below a fixture directory, and prints its compiler errors.
#
#   scripts/compile-fixture.sh <fixture-file-or-directory> [--lang-version <version>] [--no-install]
#
# Each fixture is compiled on its own, as a library, under the chosen C# language version, so an
# input that has no code fix applied can be checked to compile. apply-fix.sh compiles in the same
# ad-hoc project but keeps its default output kind, a console application. The project references
# every assembly the running host was started with (the .NET 11 framework, Roslyn, and the Reihitsu
# assemblies). The analyzer tests compile against the .NET 11 reference assemblies too but reference
# neither Roslyn nor Reihitsu, so a fixture that uses a Roslyn or Reihitsu type compiles here and can
# still fail in a test.
# Errors, parse errors included, are printed one per line under the fixture's relative path;
# warnings are not printed. The fixtures are only read, and paths resolve against the caller's
# working directory.
#
# Exit codes: 0 every fixture compiles, 1 a fixture has a compile error, 2 the command could not
# run. A tool failure therefore never reads as a fixture that does not compile.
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

runner_app="$(reihitsu_repo_root)/scripts/compile-fixture/compile-fixture.cs"

reihitsu_build_app "$runner_app" "${REIHITSU_BUILD_PROPERTIES[@]}" || exit 2

runner_exit_code=0

dotnet run "$runner_app" "${REIHITSU_BUILD_PROPERTIES[@]}" --no-build -- "${runner_arguments[@]+"${runner_arguments[@]}"}" || runner_exit_code=$?

case "$runner_exit_code" in
    0) exit 0 ;;
    11) exit 1 ;;
    *) exit 2 ;;
esac
