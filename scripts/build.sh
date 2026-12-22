#!/usr/bin/env bash
# Builds the Reihitsu solution, in Release configuration unless told otherwise.
#
#   scripts/build.sh [--configuration <Release|Debug>] [--no-install] [<extra dotnet build arguments>...]
#
# The build waits while another script of the same checkout builds, and it writes
# no NuGet package; scripts/README.md, "Scripts that run at the same time".
#
# With REIHITSU_TIMING_LOG set, every build appends one line to that log;
# scripts/README.md, "The timing log", states the format.
#
# The solution is addressed by absolute path, so the caller's working directory
# is never changed and relative arguments keep their meaning.
set -euo pipefail

script_dir="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"

# shellcheck source=lib/dotnet-env.sh
. "$script_dir/lib/dotnet-env.sh"
# shellcheck source=lib/timing.sh
. "$script_dir/lib/timing.sh"

configuration="Release"
install_arguments=()
build_arguments=()

while [[ "$#" -gt 0 ]]; do
    case "$1" in
        --configuration)
            if [[ "$#" -lt 2 || ( "$2" != "Release" && "$2" != "Debug" ) ]]; then
                echo "build.sh: --configuration expects Release or Debug." >&2
                exit 2
            fi

            configuration="$2"
            shift 2
            ;;
        --no-install)
            install_arguments+=("$1")
            shift
            ;;
        *)
            build_arguments+=("$1")
            shift
            ;;
    esac
done

reihitsu_ensure_dotnet "${install_arguments[@]+"${install_arguments[@]}"}" --quiet

build_command=(reihitsu_run_build dotnet build "$(reihitsu_repo_root)/Reihitsu.sln" -c "$configuration" "${REIHITSU_BUILD_PROPERTIES[@]}" --verbosity minimal "${build_arguments[@]+"${build_arguments[@]}"}")

if ! reihitsu_timing_enabled; then
    "${build_command[@]}"
    exit $?
fi

start="$(reihitsu_timing_now)"
status=0
"${build_command[@]}" || status=$?

if [[ "$status" -eq 0 ]]; then
    result="success"
else
    result="failure"
fi

reihitsu_timing_write "$start" "build.sh" "Reihitsu.sln" "$configuration" "-" "$result" "-" "-" "-"
exit "$status"
