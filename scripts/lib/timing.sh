#!/usr/bin/env bash
# Timing log helper for scripts/test.sh and scripts/build.sh.
#
# Source this file, do not execute it.
#
# The log is opt-in: REIHITSU_TIMING_LOG names the file, and while it is unset or
# empty nothing is written anywhere. A relative path is resolved against the
# caller's working directory, like every other path the scripts take; the
# scripts never change directory. Every call appends one line and never
# truncates the file. scripts/README.md, "The timing log", states the format.

# Succeeds when the timing log is enabled.
reihitsu_timing_enabled()
{
    [[ -n "${REIHITSU_TIMING_LOG:-}" ]]
}

# Prints the current time as whole seconds since the epoch, and as UTC
# yyyy-MM-ddTHH:mm:ssZ, separated by a space. Whole seconds keep it portable to
# the macOS date, which has no sub-second format.
reihitsu_timing_now()
{
    date -u "+%s %Y-%m-%dT%H:%M:%SZ"
}

# Appends one line to the timing log.
#
#   reihitsu_timing_write <start "epoch iso"> <script> <project> <configuration> <scope> <result> <passed> <failed> <skipped>
#
# The duration runs from the start to the moment of the call. The role is
# SQUAD_ROLE, empty outside a squad run. A failed write is reported on standard
# error and never changes the caller's exit code.
reihitsu_timing_write()
{
    local start_epoch="${1%% *}"
    local start_iso="${1#* }"
    local end_epoch
    end_epoch="$(date -u +%s)"

    printf 'start=%s\tseconds=%s\tscript=%s\tproject=%s\tconfiguration=%s\tscope=%s\tresult=%s\tpassed=%s\tfailed=%s\tskipped=%s\trole=%s\n' \
           "$start_iso" "$((end_epoch - start_epoch))" "$2" "$3" "$4" "$5" "$6" "$7" "$8" "$9" "${SQUAD_ROLE:-}" \
        >> "$REIHITSU_TIMING_LOG" \
        || echo "timing log: could not append to '$REIHITSU_TIMING_LOG'." >&2

    return 0
}

# Runs a command with its standard output passed through line by line, and
# returns its exit code. It sets REIHITSU_TIMING_PASSED, REIHITSU_TIMING_FAILED,
# and REIHITSU_TIMING_SKIPPED to the counts of the `dotnet test` summary line
# ("Passed!  - Failed: N, Passed: N, Skipped: N, ...", whatever its indicator:
# "Passed!", "Failed!", or "Skipped!"), or each to "-" when the run printed
# none, as a test project that does not compile or a console logger of normal
# verbosity. A last line without a line feed is passed through and read like
# every other line. Standard error is not touched.
#
# A test's own output can hold a line of that shape. The run's summary starts
# in the first column and follows all test output, so the last such line counts.
# A console logger of normal or detailed verbosity ends the run with a block that
# starts with "Total tests:" instead, so that line discards every summary in
# front of it: they all came from tests. Only a run that ends with neither, as
# after a crash of the test host, can still record a line a test wrote.
#
#   reihitsu_timing_run_test <command> [<argument>...]
reihitsu_timing_run_test()
{
    local line
    local status=1
    local marker=$'\036exit='

    REIHITSU_TIMING_PASSED="-"
    REIHITSU_TIMING_FAILED="-"
    REIHITSU_TIMING_SKIPPED="-"

    # The command's exit code follows its output as a marked last line, so the
    # loop runs in this shell and needs no file and no newer Bash than 3.2.
    while IFS= read -r line; do
        if [[ "$line" == *"$marker"* ]]; then
            status="${line##*"$marker"}"
            line="${line%"$marker"*}"

            if [[ -z "$line" ]]; then
                continue
            fi
        fi

        printf '%s\n' "$line"

        if [[ "$line" =~ ^[A-Za-z]+!\ +-\ +Failed:\ *([0-9]+),\ *Passed:\ *([0-9]+),\ *Skipped:\ *([0-9]+) ]]; then
            REIHITSU_TIMING_FAILED="${BASH_REMATCH[1]}"
            REIHITSU_TIMING_PASSED="${BASH_REMATCH[2]}"
            REIHITSU_TIMING_SKIPPED="${BASH_REMATCH[3]}"
        elif [[ "$line" == "Total tests:"* ]]; then
            REIHITSU_TIMING_FAILED="-"
            REIHITSU_TIMING_PASSED="-"
            REIHITSU_TIMING_SKIPPED="-"
        fi
    done < <(if "$@"; then printf '%s0\n' "$marker"; else printf '%s%s\n' "$marker" "$?"; fi)

    return "$status"
}
