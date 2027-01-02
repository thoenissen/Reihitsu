using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Reihitsu.Tooling.Test.Helpers;

/// <summary>
/// Runs a repository script that builds and starts an app against a stand-in <c>dotnet</c> and a stand-in SDK installer, so a
/// test observes which stream the output of the build, the app, and the installation reaches without building or installing
/// anything
/// </summary>
/// <remarks>
/// The stand-in keeps what decides the streams of the real <c>dotnet</c>: a build writes its diagnostics to standard output,
/// <c>dotnet run</c> and <c>dotnet test</c> build first unless <c>--no-build</c> is passed, and with <c>--no-build</c> an app
/// that was not built does not start. A build that starts while another build of the same fixture runs fails, as real builds
/// that write the same files can. The lane check's classifier reads its standard input to the end before it answers, so the
/// script that pipes the changed paths into it never meets a closed pipe; no other app and no build reads its standard input,
/// which may be open and never end
/// </remarks>
internal sealed class StandInDotnetFixture : IDisposable
{
    #region Constants

    /// <summary>
    /// The line an app prints to standard output
    /// </summary>
    internal const string AppReport = "TEXT-ONLY PROOF: stand-in report";

    /// <summary>
    /// The path the lane check's classifier names as a wording path
    /// </summary>
    internal const string WordingPath = "stand-in/Wording.resx";

    /// <summary>
    /// The line the stand-in installer prints to standard output
    /// </summary>
    internal const string InstallerOutput = "dotnet-install: stand-in installation";

    /// <summary>
    /// The stand-in <c>dotnet</c>. The file <c>sdk-version</c> next to it names the SDK it reports
    /// </summary>
    private const string DotnetScript = """
                                        #!/usr/bin/env bash
                                        case "${1:-}" in
                                            --list-sdks) echo "$(cat "$(dirname "$0")/sdk-version") [/stand-in/sdk]"; exit 0 ;;
                                            --version) cat "$(dirname "$0")/sdk-version"; exit 0 ;;
                                        esac

                                        printf '%s\n' "$*" >> "$STAND_IN_STATE/calls"

                                        app=""
                                        builds=1
                                        starts=1
                                        wording=0
                                        options=1

                                        for argument in "$@"; do
                                            if [[ "$options" -eq 1 ]]; then
                                                case "$argument" in
                                                    --) options=0 ;;
                                                    --no-build) builds=0 ;;
                                                    -*) : ;;
                                                    */scripts/*.cs|*/src/Reihitsu.Cli|*/src/Reihitsu.Cli/*.csproj) app="$(basename "$argument" .csproj)" ;;
                                                esac
                                            fi

                                            if [[ "$argument" == "--wording-paths" ]]; then wording=1; fi
                                        done

                                        hold_at()
                                        {
                                            if [[ "${STAND_IN_HOLD:-}" != "$1" ]]; then return 0; fi

                                            touch "$STAND_IN_STATE/held"

                                            while [[ -d "$STAND_IN_STATE" && ! -e "$STAND_IN_STATE/released" ]]; do sleep 0.05; done
                                        }

                                        case "${1:-}" in
                                            build) starts=0 ;;
                                            run|test) : ;;
                                            *) builds=0 ;;
                                        esac

                                        if [[ "$builds" -eq 1 ]]; then
                                            if ! mkdir "$STAND_IN_STATE/building" 2> /dev/null; then
                                                echo "stand-in dotnet: error: another build is writing the same files."

                                                exit 1
                                            fi

                                            if [[ -n "${STAND_IN_LEFTOVER:-}" ]]; then
                                                while [[ -d "$STAND_IN_STATE" ]]; do sleep 0.2; done > /dev/null 2>&1 < /dev/null &
                                            fi

                                            hold_at build
                                            sleep "${STAND_IN_BUILD_SECONDS:-0}"
                                            rmdir "$STAND_IN_STATE/building"

                                            if [[ -n "${STAND_IN_BUILD_OUTPUT:-}" ]]; then printf '%s\n' "$STAND_IN_BUILD_OUTPUT"; fi

                                            if [[ "${STAND_IN_BUILD_EXIT:-0}" -ne 0 ]]; then
                                                if [[ "$starts" -eq 1 ]]; then echo "The build failed. Fix the build errors and run again." >&2; fi

                                                exit "$STAND_IN_BUILD_EXIT"
                                            fi

                                            touch "$STAND_IN_STATE/built-$app"
                                        fi

                                        if [[ "$starts" -eq 0 ]]; then exit 0; fi

                                        if [[ "${1:-}" == "run" && ! -e "$STAND_IN_STATE/built-$app" ]]; then
                                            echo "stand-in dotnet: '$app' was started without a build." >&2

                                            exit 1
                                        fi

                                        if [[ "$app" == "lane-check.cs" ]]; then cat > /dev/null; fi

                                        if [[ "$wording" -eq 1 ]]; then echo "$STAND_IN_WORDING_PATH"; exit 0; fi

                                        hold_at app

                                        echo "$STAND_IN_APP_REPORT"

                                        exit "${STAND_IN_APP_EXIT:-0}"

                                        """;

    /// <summary>
    /// The stand-in <c>curl</c>: it writes an installer to the file <c>-o</c> names. The installer prints a line and puts a
    /// stand-in <c>dotnet</c> that reports a .NET 11 SDK into the private SDK directory
    /// </summary>
    private const string CurlScript = """
                                      #!/usr/bin/env bash
                                      while [[ "$#" -gt 0 ]]; do
                                          if [[ "$1" == "-o" ]]; then target="$2"; fi

                                          shift
                                      done

                                      cat > "$target" <<'INSTALLER'
                                      echo "$STAND_IN_INSTALLER_OUTPUT"
                                      mkdir -p "$REIHITSU_DOTNET_ROOT"
                                      cp "$STAND_IN_BIN/dotnet" "$REIHITSU_DOTNET_ROOT/dotnet"
                                      echo "11.0.100" > "$REIHITSU_DOTNET_ROOT/sdk-version"
                                      INSTALLER

                                      """;

    #endregion // Constants

    #region Fields

    /// <summary>
    /// Temporary root holding the stand-ins, their state, and the working directory
    /// </summary>
    private readonly TemporaryDirectoryFixture _root = new();

    /// <summary>
    /// Environment of the script
    /// </summary>
    private readonly Dictionary<string, string> _environment;

    /// <summary>
    /// Full path of the file the stand-in <c>dotnet</c> records its calls in
    /// </summary>
    private readonly string _callsPath;

    /// <summary>
    /// Root of the checkout whose scripts run
    /// </summary>
    private readonly string _checkoutDirectory;

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the <see cref="StandInDotnetFixture"/> class
    /// </summary>
    /// <param name="isSdkInstalled">Whether the required SDK is present; otherwise the script finds only an older one</param>
    /// <param name="checkout">Checkout whose scripts run, or <see langword="null"/> for the repository the tests run in</param>
    internal StandInDotnetFixture(bool isSdkInstalled, ScriptCheckoutFixture checkout = null)
    {
        _checkoutDirectory = checkout?.RootDirectory ?? RepositoryPaths.FindRepositoryRoot();

        var binDirectory = Path.GetDirectoryName(CreateExecutable("dotnet", DotnetScript));
        var stateDirectory = Path.Combine(_root.Path, "state");
        var temporaryDirectory = Path.Combine(_root.Path, "tmp");

        CreateExecutable("curl", CurlScript);

        _root.CreateFile("bin/sdk-version", isSdkInstalled ? "11.0.100\n" : "10.0.100\n");
        _callsPath = Path.Combine(stateDirectory, "calls");

        Directory.CreateDirectory(stateDirectory);
        Directory.CreateDirectory(temporaryDirectory);

        _environment = new Dictionary<string, string>
                       {
                           ["PATH"] = $"{binDirectory}{Path.PathSeparator}{Environment.GetEnvironmentVariable("PATH")}",
                           ["TMPDIR"] = temporaryDirectory,
                           ["REIHITSU_DOTNET_ROOT"] = Path.Combine(_root.Path, "sdk"),
                           [TimingLogFixture.LogVariable] = null,
                           ["STAND_IN_BIN"] = binDirectory,
                           ["STAND_IN_STATE"] = stateDirectory,
                           ["STAND_IN_APP_REPORT"] = AppReport,
                           ["STAND_IN_WORDING_PATH"] = WordingPath,
                           ["STAND_IN_INSTALLER_OUTPUT"] = InstallerOutput
                       };
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Sets what every build prints to standard output, and its exit code
    /// </summary>
    /// <param name="output">Text the build prints</param>
    /// <param name="exitCode">Exit code of the build</param>
    internal void SetBuildResult(string output, int exitCode)
    {
        _environment["STAND_IN_BUILD_OUTPUT"] = output;
        _environment["STAND_IN_BUILD_EXIT"] = exitCode.ToString(System.Globalization.CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Sets the exit code of every app
    /// </summary>
    /// <param name="exitCode">Exit code</param>
    internal void SetAppExitCode(int exitCode)
    {
        _environment["STAND_IN_APP_EXIT"] = exitCode.ToString(System.Globalization.CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Sets how long every build takes
    /// </summary>
    /// <param name="seconds">Duration in seconds</param>
    internal void SetBuildDuration(double seconds)
    {
        _environment["STAND_IN_BUILD_SECONDS"] = seconds.ToString(System.Globalization.CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Makes every build start a process that outlives it, as the build servers of the SDK do. The process ends when the
    /// fixture is disposed
    /// </summary>
    internal void LeaveProcessRunningAfterBuild()
    {
        _environment["STAND_IN_LEFTOVER"] = "1";
    }

    /// <summary>
    /// Holds every build in the middle until <see cref="Release"/> is called or the fixture is disposed
    /// </summary>
    internal void HoldBuild()
    {
        _environment["STAND_IN_HOLD"] = "build";
    }

    /// <summary>
    /// Holds every app, or every test run, before it reports until <see cref="Release"/> is called or the fixture is disposed
    /// </summary>
    internal void HoldApp()
    {
        _environment["STAND_IN_HOLD"] = "app";
    }

    /// <summary>
    /// Waits until a build or an app is held
    /// </summary>
    /// <param name="cancellationToken">Token that cancels waiting</param>
    /// <returns>A task representing the asynchronous operation</returns>
    internal async Task WaitUntilHeldAsync(CancellationToken cancellationToken)
    {
        while (File.Exists(Path.Combine(_root.Path, "state", "held")) == false)
        {
            await Task.Delay(TimeSpan.FromMilliseconds(20), cancellationToken);
        }
    }

    /// <summary>
    /// Lets the held build or app continue
    /// </summary>
    internal void Release()
    {
        _root.CreateFile("state/released", string.Empty);
    }

    /// <summary>
    /// Replaces every directory of the inherited <c>PATH</c> with a directory that links its files except one. The directories
    /// keep their order, so an executable that starts the next one of its name still finds it
    /// </summary>
    /// <param name="name">Name of the executable the script does not find</param>
    internal void HideExecutable(string name)
    {
        var searchDirectories = new List<string>
                                {
                                    _environment["STAND_IN_BIN"]
                                };

        foreach (var directory in (Environment.GetEnvironmentVariable("PATH") ?? string.Empty).Split(Path.PathSeparator).Where(Directory.Exists))
        {
            var linkDirectory = Path.Combine(_root.Path, "path", searchDirectories.Count.ToString(System.Globalization.CultureInfo.InvariantCulture));

            Directory.CreateDirectory(linkDirectory);

            foreach (var file in Directory.EnumerateFiles(directory).Where(file => Path.GetFileName(file) != name))
            {
                File.CreateSymbolicLink(Path.Combine(linkDirectory, Path.GetFileName(file)), Path.GetFullPath(file));
            }

            searchDirectories.Add(linkDirectory);
        }

        _environment["PATH"] = string.Join(Path.PathSeparator, searchDirectories);
    }

    /// <summary>
    /// Reads the calls of the stand-in <c>dotnet</c>, apart from the queries for its version
    /// </summary>
    /// <returns>The text of the recorded calls, their arguments separated by spaces</returns>
    internal string ReadCalls()
    {
        return File.ReadAllText(_callsPath);
    }

    /// <summary>
    /// Runs a repository script against the stand-ins
    /// </summary>
    /// <param name="bash">Full path of the Bash executable</param>
    /// <param name="scriptName">Script file name under <c>scripts/</c></param>
    /// <param name="arguments">Arguments passed to the script</param>
    /// <param name="cancellationToken">Token that cancels waiting for the script</param>
    /// <returns>The exit code and the captured output and error text</returns>
    internal Task<(int ExitCode, string Output, string Error)> RunAsync(string bash,
                                                                        string scriptName,
                                                                        string[] arguments,
                                                                        CancellationToken cancellationToken)
    {
        return RepositoryScriptRunner.RunProcessAsync(bash,
                                                      [Path.Combine(_checkoutDirectory, "scripts", scriptName), .. arguments],
                                                      _root.Path,
                                                      _environment,
                                                      cancellationToken);
    }

    /// <summary>
    /// Writes an executable stand-in
    /// </summary>
    /// <param name="name">Name of the executable</param>
    /// <param name="script">Text of the script</param>
    /// <returns>The full path of the executable</returns>
    private string CreateExecutable(string name, string script)
    {
        var path = _root.CreateFile(Path.Combine("bin", name), script.ReplaceLineEndings("\n"));

        if (OperatingSystem.IsLinux() || OperatingSystem.IsMacOS())
        {
            File.SetUnixFileMode(path, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
        }

        return path;
    }

    #endregion // Methods

    #region IDisposable

    /// <inheritdoc/>
    public void Dispose()
    {
        _root.Dispose();
    }

    #endregion // IDisposable
}