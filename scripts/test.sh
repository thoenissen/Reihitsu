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
# The default run builds all its projects, one after another, and then runs their
# tests in two lanes at the same time; scripts/README.md, "The two lanes". Every
# other selection builds and tests one project after another.
#
# Every selected project runs, even after one fails; at the end the script
# names every failing project on standard error and exits with the exit code of
# the first failing one, both in the order of the selection. The exception is a
# default run that is stopped or whose standard output is closed; scripts/README.md,
# "The two lanes".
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

# Whether the tests of the selection run in two lanes at the same time.
two_lanes="false"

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
        two_lanes="true"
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

# Builds one test project while no other script of the checkout builds: only the
# build holds the build lock, because the tests start scripts themselves.
#
#   build_test_project <project>
#
# Exit status: that of the build.
build_test_project()
{
    reihitsu_run_build dotnet build "$1" -c "$configuration" "${REIHITSU_BUILD_PROPERTIES[@]}" --verbosity minimal "${build_arguments[@]+"${build_arguments[@]}"}"
}

# Runs the tests of one project that is built, by this script or, when the caller
# passed --no-build, before it.
#
#   run_tests <project>
#
# Exit status: that of the test run.
run_tests()
{
    local no_build_arguments=()

    if [[ "$build_project" == "true" ]]; then
        no_build_arguments=(--no-build)
    fi

    dotnet test "$1" -c "$configuration" "${REIHITSU_BUILD_PROPERTIES[@]}" --verbosity minimal "${no_build_arguments[@]+"${no_build_arguments[@]}"}" "${hang_arguments[@]}" "${filter_arguments[@]+"${filter_arguments[@]}"}" "${test_arguments[@]+"${test_arguments[@]}"}"
}

# Builds one test project, unless the caller passed --no-build, and runs its tests.
#
#   build_and_run_tests <project>
#
# Exit status: that of the build when it fails, otherwise that of the test run.
build_and_run_tests()
{
    if [[ "$build_project" == "true" ]]; then
        build_test_project "$1" || return $?
    fi

    run_tests "$1"
}

# Runs a command that tests one project and, with the timing log on, appends the
# project's line to the log.
#
#   run_logged <project name> <command> [<argument>...]
#
# Exit status: the command's.
run_logged()
{
    local project_name="$1"
    shift

    if ! reihitsu_timing_enabled; then
        "$@"

        return $?
    fi

    local status=0
    local result="success"
    local start
    start="$(reihitsu_timing_now)"

    reihitsu_timing_run_test "$@" || status=$?

    if [[ "$status" -ne 0 ]]; then
        result="failure"
    fi

    reihitsu_timing_write "$start" "test.sh" "$project_name" "$configuration" "$scope" "$result" \
                          "$REIHITSU_TIMING_PASSED" "$REIHITSU_TIMING_FAILED" "$REIHITSU_TIMING_SKIPPED"

    return "$status"
}

# Builds every selected project, one after another, and then runs their tests in
# two lanes at the same time: the analyzer tests in the first, every other project
# in the second, the tooling tests first. Every build ends before the first test
# starts, so no build replaces a file the tests of the other lane use.
#
# The output of a project is collected in a file, and this shell, never a lane,
# prints it when the project ends. So the output of two projects never mixes, a
# closed standard output ends both lanes, and a terminal that stops background
# output (stty tostop) stops no lane. Sets statuses.
run_two_lanes()
{
    local index
    local project_name
    local start
    local status
    local lanes_run
    local first_lane=()
    local second_lane=()

    run_directory="$(mktemp -d -t reihitsu-test-XXXXXX)"

    echo "test.sh: the output of each test project follows when the project ends."

    for index in "${!projects[@]}"; do
        project_name="$(basename "${projects[$index]}" .csproj)"
        echo "==> ${projects[$index]}" > "$run_directory/$index.out"

        if [[ "$build_project" == "true" ]]; then
            start="$(reihitsu_timing_now)"
            statuses[index]=0
            build_test_project "$repository_root/${projects[$index]}" >> "$run_directory/$index.out" 2> "$run_directory/$index.err" || statuses[index]=$?

            if [[ "${statuses[$index]}" -ne 0 ]]; then
                print_output "$index"

                if reihitsu_timing_enabled; then
                    reihitsu_timing_write "$start" "test.sh" "$project_name" "$configuration" "$scope" "failure" "-" "-" "-"
                fi

                continue
            fi
        fi

        # A project counts as failed until its lane records its exit code, so one that
        # a lane never reached, because the lane ended early, does not pass.
        statuses[index]=1

        case "$project_name" in
            Reihitsu.Analyzer.Test) first_lane+=("$index") ;;
            Reihitsu.Tooling.Test) second_lane=("$index" "${second_lane[@]+"${second_lane[@]}"}") ;;
            *) second_lane+=("$index") ;;
        esac
    done

    : > "$run_directory/finished"

    trap 'stop_lanes 129' HUP
    trap 'stop_lanes 130' INT
    trap 'stop_lanes 143' TERM

    # With job control, each lane is a process group of its own, which stop_lanes
    # can end together with everything the lane started.
    set -m
    run_lane "${first_lane[@]+"${first_lane[@]}"}" < /dev/null &
    run_lane "${second_lane[@]+"${second_lane[@]}"}" < /dev/null &
    set +m

    # The lanes record the projects in the order they finish. Whether a lane runs is
    # asked before the records are read, so the last record is never missed.
    lanes_run="true"

    while [[ "$lanes_run" == "true" ]]; do
        if [[ -z "$(jobs -pr)" ]]; then
            lanes_run="false"
        fi

        while read -r index status <&3; do
            statuses[index]="$status"
            print_output "$index"
        done

        if [[ "$lanes_run" == "true" ]]; then
            sleep 0.2 || true
        fi
    done 3< "$run_directory/finished"
}

# Runs the tests of the given projects one after another. It collects the output
# of each in the run directory and, when the project ends, records its index and
# its exit code there.
#
#   run_lane [<index in projects>...]
run_lane()
{
    local index
    local status

    for index in "$@"; do
        status=0
        run_logged "$(basename "${projects[$index]}" .csproj)" run_tests "$repository_root/${projects[$index]}" \
            >> "$run_directory/$index.out" 2>> "$run_directory/$index.err" || status=$?
        echo "$index $status" >> "$run_directory/finished"
    done
}

# Prints the collected output of one project, its heading first, each stream on the
# stream it came from. When standard output cannot be written, because its reader
# closed it, the run ends with the exit code of SIGPIPE, whether or not the caller
# ignores that signal. A closed standard error does not end the run.
#
# Each stream is printed in the background and waited for, because Bash runs a trap
# during wait but not during a foreground command: a reader that reads nothing
# would otherwise keep a signal from ending the run.
#
#   print_output <index in projects>
print_output()
{
    print_file "$run_directory/$1.out" &
    wait "$!" || stop_lanes 141
    print_file "$run_directory/$1.err" >&2 &
    wait "$!" || true
}

# Prints a file line by line with Bash alone, and ends at the first failed write.
# The cat of uutils, which Ubuntu 26.04 installs, enlarges the pipe it writes to
# up to 1 MiB, so it has written the output of a whole project and succeeded before
# a reader that closes the pipe in the middle of it can make a write fail. A last
# line without a line feed is printed as it is; Bash drops NUL characters.
#
#   print_file <file>
#
# Exit status: 0, or not 0 when a write failed: 1, or 141 when SIGPIPE, at its
# default, ends the background shell that prints.
print_file()
{
    local line

    while IFS= read -r line; do
        printf '%s\n' "$line" || return 1
    done < "$1"

    # read fails at the end of the file, and leaves in line what follows the last
    # line feed.
    printf '%s' "$line" || return 1
}

# Ends both lanes with every process they started, a print that still runs, and the
# script. What has not ended a few seconds after SIGTERM is killed.
#
#   stop_lanes <exit code>
stop_lanes()
{
    local job
    local attempt
    local targets=()

    trap '' HUP INT TERM

    # A lane is a process group, a print a single process of the script's own group.
    for job in $(jobs -pr); do
        targets+=("$job" "-$job")
    done

    if [[ "${#targets[@]}" -gt 0 ]]; then
        kill -TERM -- "${targets[@]}" 2> /dev/null || true

        # kill -0 succeeds while one of the processes or groups exists.
        for ((attempt = 0; attempt < 50; attempt++)); do
            kill -0 -- "${targets[@]}" 2> /dev/null || break
            sleep 0.1
        done

        kill -KILL -- "${targets[@]}" 2> /dev/null || true
    fi

    exit "$1"
}

# Removes the temporary directories of the run, however it ends.
remove_temporary_directories()
{
    if [[ -n "$run_directory" ]]; then
        rm -rf "$run_directory"
    fi

    if [[ -n "$artifacts_directory" ]]; then
        rm -rf "$artifacts_directory"
    fi
}

run_directory=""
artifacts_directory=""
trap remove_temporary_directories EXIT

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
    artifacts_directory="$(mktemp -d -t reihitsu-vstest-XXXXXX)"
    export VSTEST_ARTIFACTS_BASE_DIRECTORY="$artifacts_directory"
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
# the first failing project in the order of the selection, unless stop_lanes ended
# it before. The exit codes stand under the indexes of the projects.
statuses=()

if [[ "$two_lanes" == "true" ]]; then
    run_two_lanes
else
    for index in "${!projects[@]}"; do
        echo "==> ${projects[$index]}"

        statuses[index]=0
        run_logged "$(basename "${projects[$index]}" .csproj)" build_and_run_tests "$repository_root/${projects[$index]}" || statuses[index]=$?
    done
fi

failed_projects=()
first_failure_status=0

for index in "${!projects[@]}"; do
    if [[ "${statuses[$index]}" -ne 0 ]]; then
        failed_projects+=("$(basename "${projects[$index]}" .csproj)")

        if [[ "$first_failure_status" -eq 0 ]]; then
            first_failure_status="${statuses[$index]}"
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
