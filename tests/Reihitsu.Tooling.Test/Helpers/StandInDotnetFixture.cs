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
/// <c>dotnet run</c> builds first unless <c>--no-build</c> is passed, and with <c>--no-build</c> an app that was not built does
/// not start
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

                                        case "${1:-}" in
                                            build) starts=0 ;;
                                            run) : ;;
                                            *) builds=0 ;;
                                        esac

                                        if [[ "$builds" -eq 1 ]]; then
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

                                        if [[ "$wording" -eq 1 ]]; then echo "$STAND_IN_WORDING_PATH"; exit 0; fi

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

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the <see cref="StandInDotnetFixture"/> class
    /// </summary>
    /// <param name="isSdkInstalled">Whether the required SDK is present; otherwise the script finds only an older one</param>
    internal StandInDotnetFixture(bool isSdkInstalled)
    {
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
    internal Task<(int ExitCode, string Output, string Error)> RunAsync(string bash, string scriptName, string[] arguments, CancellationToken cancellationToken)
    {
        return RepositoryScriptRunner.RunAsync(bash, scriptName, arguments, _root.Path, _environment, cancellationToken);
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