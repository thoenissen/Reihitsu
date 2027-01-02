#!/usr/bin/env bash
# Runs the Reihitsu test projects, in Release configuration unless told otherwise.
#
#   scripts/test.sh [options] [<extra dotnet test arguments>...]
#
#   --project <analyzer|formatter|core|cli|architecture|tooling|playground|selfhosting|cost|all>   default: all
#   --filter <expression>                                              focused run
#   --configuration <Release|Debug>                                    default: Release
#   --no-build                                                         reuse the previous build of that configuration
#   --no-install                                                       fail instead of installing the SDK
#
# "all" is the default run; the all) branch below defines its projects, and
# scripts/README.md, "The default test run", states what it covers and why.
#
# The default run and the analyzer and formatter selections leave out the
# tests of the "Cost" test category, the serial cost and scaling tests; "cost"
# runs only that category, in the projects that hold it. A caller's --filter is
# combined with either, so it narrows the selection instead of replacing it.
#
# Every test host runs under a hang timeout: when no test starts or finishes
# for that long, the host is ended and the run fails, whatever the hung code
# checks; scripts/README.md, "Hang timeout", states the limit and why.
#
# Each project is built first, while no other script of the same checkout builds,
# and its tests then run without a build; scripts/README.md, "Scripts that run at
# the same time". The build takes the extra arguments that are not options of the
# test run alone.
#
# Every selected project runs, even after one fails; at the end the script
# names every failing project on standard error and exits with the exit code of
# the first failing one.
#
# With REIHITSU_TIMING_LOG set, every test project run appends one line to that
# log; scripts/README.md, "The timing log", states the format.
#
# Test projects are addressed by absolute path, so the caller's working
# directory is never changed and relative arguments keep their meaning.
#
# Examples:
#   scripts/test.sh
#   scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH3204"
#   scripts/test.sh --project selfhosting
#   scripts/test.sh --project cost
set -euo pipefail

script_dir="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"

# shellcheck source=lib/dotnet-env.sh
. "$script_dir/lib/dotnet-env.sh"
# shellcheck source=lib/timing.sh
. "$script_dir/lib/timing.sh"

project="all"
filter=""
configuration="Release"
install_arguments=()
test_arguments=()

while [[ "$#" -gt 0 ]]; do
    case "$1" in
        --project)
            if [[ "$#" -lt 2 ]]; then
                echo "test.sh: --project expects a value (analyzer, formatter, core, cli, architecture, tooling, playground, selfhosting, cost, or all)." >&2
                exit 2
            fi

            project="$2"
            shift 2
            ;;
        --filter)
            if [[ "$#" -lt 2 ]]; then
                echo "test.sh: --filter expects an expression." >&2
                exit 2
            fi

            filter="$2"
            shift 2
            ;;
        --configuration)
            if [[ "$#" -lt 2 || ( "$2" != "Release" && "$2" != "Debug" ) ]]; then
                echo "test.sh: --configuration expects Release or Debug." >&2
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
            test_arguments+=("$1")
            shift
            ;;
    esac
done

declare -a projects

# The test category filter of the selection: empty, or the condition every
# project of the selection runs under.
category_filter=""
cost_exclusion="TestCategory!=Cost"

case "$project" in
    analyzer)
        projects=("tests/Reihitsu.Analyzer.Test/Reihitsu.Analyzer.Test.csproj")
        category_filter="$cost_exclusion"
        ;;
    formatter)
        projects=("tests/Reihitsu.Formatter.Test/Reihitsu.Formatter.Test.csproj")
        category_filter="$cost_exclusion"
        ;;
    core) projects=("tests/Reihitsu.Core.Test/Reihitsu.Core.Test.csproj") ;;
    cli) projects=("tests/Reihitsu.Cli.Test/Reihitsu.Cli.Test.csproj") ;;
    architecture) projects=("tests/Reihitsu.ArchitectureTests/Reihitsu.ArchitectureTests.csproj") ;;
    tooling) projects=("tests/Reihitsu.Tooling.Test/Reihitsu.Tooling.Test.csproj") ;;
    playground) projects=("tests/Reihitsu.Playground.Test/Reihitsu.Playground.Test.csproj") ;;
    selfhosting) projects=("tests/Reihitsu.SelfHosting.Test/Reihitsu.SelfHosting.Test.csproj") ;;
    cost)
        projects=("tests/Reihitsu.Analyzer.Test/Reihitsu.Analyzer.Test.csproj"
                  "tests/Reihitsu.Formatter.Test/Reihitsu.Formatter.Test.csproj")
        category_filter="TestCategory=Cost"
        ;;
    all)
        projects=("tests/Reihitsu.Analyzer.Test/Reihitsu.Analyzer.Test.csproj"
                  "tests/Reihitsu.Formatter.Test/Reihitsu.Formatter.Test.csproj"
                  "tests/Reihitsu.Core.Test/Reihitsu.Core.Test.csproj"
                  "tests/Reihitsu.Cli.Test/Reihitsu.Cli.Test.csproj"
                  "tests/Reihitsu.ArchitectureTests/Reihitsu.ArchitectureTests.csproj"
                  "tests/Reihitsu.Tooling.Test/Reihitsu.Tooling.Test.csproj"
                  "tests/Reihitsu.Playground.Test/Reihitsu.Playground.Test.csproj")
        category_filter="$cost_exclusion"
        ;;
    *)
        echo "test.sh: unknown --project value '$project' (use analyzer, formatter, core, cli, architecture, tooling, playground, selfhosting, cost, or all)." >&2
        exit 2
        ;;
esac

reihitsu_ensure_dotnet "${install_arguments[@]+"${install_arguments[@]}"}" --quiet

# Splits the extra arguments: the build takes every one except the options of the
# test run alone, so an MSBuild argument reaches it without being listed here.
# Behind "--" stand the run settings, which only the test run reads.
build_project="true"
build_arguments=()
argument_index=0

while [[ "$argument_index" -lt "${#test_arguments[@]}" ]]; do
    test_argument="${test_arguments[$argument_index]}"
    next_argument="${test_arguments[$((argument_index + 1))]:-}"
    argument_index=$((argument_index + 1))

    case "$test_argument" in
        --) break ;;
        --no-build) build_project="false" ;;
        --list-tests|-t)
            if [[ "$next_argument" == "text" || "$next_argument" == "json" ]]; then
                argument_index=$((argument_index + 1))
            fi
            ;;
        --settings|-s|--environment|-e|--logger|-l|--diag|-d|--collect|--results-directory|--test-adapter-path|--blame-crash-dump-type|--blame-hang-dump-type|--blame-hang-timeout)
            argument_index=$((argument_index + 1))
            ;;
        --blame|--blame-crash|--blame-crash-collect-always|--blame-hang) : ;;
        --filter[:=]*|--list-tests[:=]*|-t[:=]*|--settings[:=]*|-s[:=]*|--environment[:=]*|-e[:=]*|--logger[:=]*|-l[:=]*|--diag[:=]*|-d[:=]*|--collect[:=]*|--results-directory[:=]*|--test-adapter-path[:=]*|--blame-*[:=]*) : ;;
        *) build_arguments+=("$test_argument") ;;
    esac
done

# Builds one test project, unless the caller passed --no-build, and runs its
# tests. Only the build holds the build lock: the tests start scripts themselves.
#
#   run_test_project <project>
#
# Exit status: that of the build when it fails, otherwise that of the test run.
run_test_project()
{
    local test_project="$1"
    local no_build_arguments=()

    if [[ "$build_project" == "true" ]]; then
        reihitsu_run_build dotnet build "$test_project" -c "$configuration" "${REIHITSU_BUILD_PROPERTIES[@]}" --verbosity minimal "${build_arguments[@]+"${build_arguments[@]}"}" || return $?

        no_build_arguments=(--no-build)
    fi

    dotnet test "$test_project" -c "$configuration" "${REIHITSU_BUILD_PROPERTIES[@]}" --verbosity minimal "${no_build_arguments[@]+"${no_build_arguments[@]}"}" "${hang_arguments[@]}" "${filter_arguments[@]+"${filter_arguments[@]}"}" "${test_arguments[@]+"${test_arguments[@]}"}"
}

# On glibc, the test host keeps the native memory it frees in malloc's arenas,
# so the analyzer test host grows to about 9 GiB over a whole-project run and a
# small machine kills it. A fixed mmap threshold returns large blocks to the
# system when they are freed, and two arenas bound what the small ones keep.
# The setting reaches the test host and the processes it starts, through a run
# setting, not the build or dotnet test itself, and a caller's own
# GLIBC_TUNABLES wins; scripts/README.md, "Test-host memory", has the
# measurements.
if [[ "$(uname -s)" == "Linux" && -z "${GLIBC_TUNABLES+set}" ]]; then
    test_host_setting="RunConfiguration.EnvironmentVariables.GLIBC_TUNABLES=glibc.malloc.mmap_threshold=131072:glibc.malloc.arena_max=2"
    has_run_settings_separator="false"

    for test_argument in "${test_arguments[@]+"${test_arguments[@]}"}"; do
        if [[ "$test_argument" == "--" ]]; then
            has_run_settings_separator="true"
        fi
    done

    if [[ "$has_run_settings_separator" == "false" ]]; then
        test_arguments+=("--")
    fi

    test_arguments+=("$test_host_setting")
fi

# On Linux, dotnet test creates the private directory it hands vstest.console
# in VSTEST_ARTIFACTS_DIRECTORY under /run/user/<uid>. Where that directory is
# missing, as in containers and CI agents without a login session, it sets no
# variable, and vstest.console prints a warning that blames an outdated
# Microsoft.NET.Test.Sdk reference after every project. A private base
# directory for the run avoids that; a caller's own
# VSTEST_ARTIFACTS_BASE_DIRECTORY wins; scripts/README.md, "Test artifacts
# directory", has the details.
if [[ "$(uname -s)" == "Linux" && -z "${VSTEST_ARTIFACTS_BASE_DIRECTORY+set}" && ! -d "/run/user/$(id -u)" ]]; then
    VSTEST_ARTIFACTS_BASE_DIRECTORY="$(mktemp -d -t reihitsu-vstest-XXXXXX)"
    export VSTEST_ARTIFACTS_BASE_DIRECTORY
    trap 'rm -rf "$VSTEST_ARTIFACTS_BASE_DIRECTORY"' EXIT
fi

repository_root="$(reihitsu_repo_root)"

# The limit is the blame collector's inactivity time, so it bounds a hang, not
# a run. No dump is written, so the run needs no dump tool and leaves no large
# file behind.
hang_arguments=(--blame-hang-timeout 10min --blame-hang-dump-type none)

# The scope records the caller's filter only: a run that the category filter
# alone narrows is still the full run of its selection.
if [[ -n "$filter" ]]; then
    scope="focused"
else
    scope="full"
fi

if [[ -n "$filter" && -n "$category_filter" ]]; then
    filter_arguments=(--filter "($filter)&$category_filter")
elif [[ -n "$filter" ]]; then
    filter_arguments=(--filter "$filter")
elif [[ -n "$category_filter" ]]; then
    filter_arguments=(--filter "$category_filter")
else
    filter_arguments=()
fi

# Every selected project runs, even after one fails, so a run reports every
# failing project at once; the script exits at the end with the exit code of
# the first failing project in run order.
failed_projects=()
first_failure_status=0

for test_project in "${projects[@]}"; do
    echo "==> $test_project"

    test_command=(run_test_project "$repository_root/$test_project")
    project_name="$(basename "$test_project" .csproj)"
    status=0

    if reihitsu_timing_enabled; then
        start="$(reihitsu_timing_now)"
        reihitsu_timing_run_test "${test_command[@]}" || status=$?

        if [[ "$status" -eq 0 ]]; then
            result="success"
        else
            result="failure"
        fi

        reihitsu_timing_write "$start" "test.sh" "$project_name" "$configuration" "$scope" "$result" \
                              "$REIHITSU_TIMING_PASSED" "$REIHITSU_TIMING_FAILED" "$REIHITSU_TIMING_SKIPPED"
    else
        "${test_command[@]}" || status=$?
    fi

    if [[ "$status" -ne 0 ]]; then
        failed_projects+=("$project_name")

        if [[ "$first_failure_status" -eq 0 ]]; then
            first_failure_status="$status"
        fi
    fi
done

if [[ "${#failed_projects[@]}" -gt 0 ]]; then
    echo "test.sh: ${#failed_projects[@]} of ${#projects[@]} test project(s) failed:" >&2

    for failed_project in "${failed_projects[@]}"; do
        echo "  $failed_project" >&2
    done

    exit "$first_failure_status"
fi
