#!/usr/bin/env bash
# Shared .NET environment helper for the Reihitsu repository scripts.
#
# Source this file, do not execute it:
#
#   . "$(dirname "$0")/lib/dotnet-env.sh"
#   reihitsu_ensure_dotnet
#
# The helper keeps every repository script working the same way in a cloud
# sandbox without an SDK and on a machine where the SDK is preinstalled: it
# probes first and installs only when the required SDK is genuinely missing.

REIHITSU_DOTNET_CHANNEL="${REIHITSU_DOTNET_CHANNEL:-11.0}"
REIHITSU_DOTNET_MAJOR="${REIHITSU_DOTNET_MAJOR:-11}"
REIHITSU_DOTNET_ROOT="${REIHITSU_DOTNET_ROOT:-$HOME/.dotnet}"

# The Roslyn compiler comes from the Microsoft.Net.Compilers.Toolset package (Directory.Build.props), which targets
# .NET 10 and would run on an installed .NET 10 runtime. The analyzers need the .NET 11 runtime, so every script rolls
# forward to the latest installed runtime. The workflows that call dotnet directly set the same variable.
export DOTNET_ROLL_FORWARD="${DOTNET_ROLL_FORWARD:-LatestMajor}"

# Every dotnet build, run, and test of a script that builds src/Reihitsu.Cli or src/Reihitsu.Analyzer.Package passes these
# arguments. No script needs the NuGet package of either project, and a build that writes a package fails while another
# process has that file open. This is an argument and not an exported variable, so the processes a script starts, such as
# the tests, do not inherit it.
# shellcheck disable=SC2034 # used by the scripts that source this file
REIHITSU_BUILD_PROPERTIES=(-p:GenerateNuGetPackagesOnBuild=false)

# Absolute path of the repository root, derived from this file's location.
reihitsu_repo_root()
{
    local script_dir
    script_dir="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"

    cd "$script_dir/../.." && pwd
    return $?
}

# Succeeds when a dotnet on PATH reports an SDK of the required major version.
reihitsu_has_required_sdk()
{
    command -v dotnet > /dev/null 2>&1 || return 1
    dotnet --list-sdks 2> /dev/null | grep -q "^${REIHITSU_DOTNET_MAJOR}\." || return 1
}

# Adds a previously installed private SDK to PATH when one exists.
reihitsu_use_private_sdk()
{
    if [[ -x "$REIHITSU_DOTNET_ROOT/dotnet" ]]; then
        export PATH="$REIHITSU_DOTNET_ROOT:$PATH"
        export DOTNET_ROOT="$REIHITSU_DOTNET_ROOT"

        return 0
    fi

    return 1
}

# Downloads dotnet-install.sh over https only into a private temporary file and
# runs it with the given arguments; the single owner of fetching and running
# the official installer for every repository script and tool.
#
#   reihitsu_run_dotnet_install <dotnet-install.sh argument>...
#
# Exit status: 0 installed, 2 download or installation failed.
reihitsu_run_dotnet_install()
{
    local installer
    installer="$(mktemp -t dotnet-install-XXXXXX.sh)"

    if ! curl -sSL --proto '=https' --proto-redir '=https' https://dot.net/v1/dotnet-install.sh -o "$installer"; then
        rm -f "$installer"
        echo "dotnet: could not download dotnet-install.sh (no network egress?)." >&2

        return 2
    fi

    if ! bash "$installer" "$@"; then
        rm -f "$installer"
        echo "dotnet: dotnet-install.sh failed." >&2

        return 2
    fi

    rm -f "$installer"

    return 0
}

# Ensures a usable SDK is on PATH.
#
#   reihitsu_ensure_dotnet [--no-install] [--quiet]
#
# The message announcing an installation and the installer's output go to
# standard error, with and without --quiet, so they never mix into what the
# calling script reports.
#
# Exit status: 0 ready, 2 missing and not installable (or installation refused).
reihitsu_ensure_dotnet()
{
    local allow_install=1
    local quiet=0
    local argument

    for argument in "$@"; do
        case "$argument" in
            --no-install) allow_install=0 ;;
            --quiet) quiet=1 ;;
            *) : ;;
        esac
    done

    if reihitsu_has_required_sdk; then
        [[ "$quiet" -eq 1 ]] || echo "dotnet: using $(command -v dotnet) ($(dotnet --version))"

        return 0
    fi

    if reihitsu_use_private_sdk && reihitsu_has_required_sdk; then
        [[ "$quiet" -eq 1 ]] || echo "dotnet: using $REIHITSU_DOTNET_ROOT/dotnet ($(dotnet --version))"

        return 0
    fi

    if [[ "$allow_install" -eq 0 ]]; then
        echo "dotnet: no .NET ${REIHITSU_DOTNET_MAJOR} SDK found and --no-install was requested." >&2

        return 2
    fi

    echo "dotnet: no .NET ${REIHITSU_DOTNET_MAJOR} SDK found, installing channel ${REIHITSU_DOTNET_CHANNEL} into ${REIHITSU_DOTNET_ROOT}" >&2

    reihitsu_run_dotnet_install --channel "$REIHITSU_DOTNET_CHANNEL" --install-dir "$REIHITSU_DOTNET_ROOT" >&2 || return 2

    export PATH="$REIHITSU_DOTNET_ROOT:$PATH"
    export DOTNET_ROOT="$REIHITSU_DOTNET_ROOT"

    if ! reihitsu_has_required_sdk; then
        echo "dotnet: installation finished but no ${REIHITSU_DOTNET_MAJOR}.* SDK is visible." >&2

        return 2
    fi

    [[ "$quiet" -eq 1 ]] || echo "dotnet: installed $(dotnet --version) in $REIHITSU_DOTNET_ROOT"

    return 0
}

# Runs a command that builds while no other script of the same checkout builds:
# the builds share bin/ and obj/, and two that write a file there at the same
# time fail. The lock is an advisory one on the repository root directory, so it
# leaves no file behind, and the system releases it when flock ends, however it
# ends. -o keeps the lock from the command itself, so a build server that
# outlives the build does not hold it.
#
# Pass only the build: a command that also runs an app or tests would make the
# other scripts wait for them, and tests that start scripts would never end.
# Where flock does not exist, as on macOS, the command runs without the lock.
#
#   reihitsu_run_build <command> [<argument>...]
#
# Exit status: the command's.
reihitsu_run_build()
{
    if command -v flock > /dev/null 2>&1; then
        flock -o "$(reihitsu_repo_root)" "$@"
    else
        "$@"
    fi
}

# Builds the app a script starts, with everything the build prints on standard
# error. dotnet run prints the diagnostics of its own build on standard output,
# among the app's report, so a script builds its app with this function first
# and then starts it with dotnet run --no-build, passing the same properties.
#
#   reihitsu_build_app <file-based app or project> [<dotnet build argument>...]
#
# Exit status: 0 built, 2 the build failed.
reihitsu_build_app()
{
    reihitsu_run_build dotnet build "$@" --verbosity quiet >&2 || return 2
}

# Installs the .NET runtime of the given major version into REIHITSU_DOTNET_ROOT,
# next to the private SDK, for a tool that targets a runtime other than the SDK's.
# The caller decides whether installing is allowed (--no-install).
#
#   reihitsu_install_dotnet_runtime <major>
#
# Exit status: 0 installed and visible, 2 download or installation failed.
reihitsu_install_dotnet_runtime()
{
    local major="$1"

    echo "dotnet: installing the .NET ${major} runtime into ${REIHITSU_DOTNET_ROOT}"

    reihitsu_run_dotnet_install --runtime dotnet --channel "${major}.0" --install-dir "$REIHITSU_DOTNET_ROOT" || return 2

    if ! "$REIHITSU_DOTNET_ROOT/dotnet" --list-runtimes 2> /dev/null | grep -q "^Microsoft\.NETCore\.App ${major}\."; then
        echo "dotnet: installation finished but no .NET ${major} runtime is visible in ${REIHITSU_DOTNET_ROOT}." >&2

        return 2
    fi

    return 0
}
