using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

using Reihitsu.Cli.Abstractions;
using Reihitsu.Formatter;
using Reihitsu.Formatter.Data.Enumerations;

namespace Reihitsu.Cli;

/// <summary>
/// Handles the format command execution
/// </summary>
internal sealed class FormatCommandHandler
{
    #region Constants

    /// <summary>
    /// Maximum number of files a formatting run may write without confirmation (or --force)
    /// </summary>
    internal const int LargeRunConfirmationThreshold = 25;

    #endregion // Constants

    #region Fields

    /// <summary>
    /// UTF-8 encoding with a byte order mark used when encoding normalization is enabled
    /// </summary>
    private static readonly UTF8Encoding _utf8BomEncoding = new(encoderShouldEmitUTF8Identifier: true);

    /// <summary>
    /// Paths passed to the format command
    /// </summary>
    private readonly string[] _paths;

    /// <summary>
    /// Indicates whether the command should only check formatting
    /// </summary>
    private readonly bool _checkOnly;

    /// <summary>
    /// Indicates whether the command should report changes without writing them
    /// </summary>
    private readonly bool _dryRun;

    /// <summary>
    /// Indicates whether verbose output is enabled
    /// </summary>
    private readonly bool _verbose;

    /// <summary>
    /// Indicates whether the confirmation prompt for large formatting runs is skipped
    /// </summary>
    private readonly bool _force;

    /// <summary>
    /// Indicates whether processed files should be normalized to UTF-8 with a byte order mark
    /// </summary>
    private readonly bool _utf8Bom;

    /// <summary>
    /// Indicates whether a file the formatter refuses as unsupported is reported as a warning that does not change the exit
    /// code, instead of an error
    /// </summary>
    private readonly bool _suppressUnsupported;

    /// <summary>
    /// Maximum number of files processed at the same time
    /// </summary>
    private readonly int _maxParallelism;

    /// <summary>
    /// The maximum line length of every file given with --max-line-length, or <see langword="null"/> when each file takes the
    /// one of its nearest configuration file (CLI-025, CLI-026)
    /// </summary>
    private readonly int? _maxLineLength;

    /// <summary>
    /// Parse options carrying the resolved C# language version, so parsing and formatting target the same version
    /// </summary>
    private readonly CSharpParseOptions _parseOptions;

    /// <summary>
    /// File-system abstraction used by the command
    /// </summary>
    private readonly IFileSystem _fileSystem;

    /// <summary>
    /// Console abstraction used for command output
    /// </summary>
    private readonly IConsoleOutput _console;

    /// <summary>
    /// Console abstraction used for reading confirmation input
    /// </summary>
    private readonly IConsoleInput _consoleInput;

    /// <summary>
    /// Source formatter used to process C# files
    /// </summary>
    private readonly ISourceFormatter _formatter;

    /// <summary>
    /// Diff generator used in dry-run mode
    /// </summary>
    private readonly IDiffGenerator _diffGenerator;

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the <see cref="FormatCommandHandler"/> class
    /// </summary>
    /// <param name="paths">One or more file or directory paths to process</param>
    /// <param name="options">The option values</param>
    /// <param name="dependencies">The command dependencies</param>
    public FormatCommandHandler(string[] paths, FormatCommandOptions options, FormatCommandDependencies dependencies)
    {
        ArgumentNullException.ThrowIfNull(paths);
        ArgumentNullException.ThrowIfNull(options);
        ArgumentOutOfRangeException.ThrowIfLessThan(options.MaxParallelism, 1);
        ArgumentNullException.ThrowIfNull(dependencies);
        ArgumentNullException.ThrowIfNull(dependencies.FileSystem);
        ArgumentNullException.ThrowIfNull(dependencies.Console);
        ArgumentNullException.ThrowIfNull(dependencies.ConsoleInput);
        ArgumentNullException.ThrowIfNull(dependencies.Formatter);
        ArgumentNullException.ThrowIfNull(dependencies.DiffGenerator);

        _paths = paths;
        _checkOnly = options.CheckOnly;
        _dryRun = options.DryRun;
        _verbose = options.Verbose;
        _force = options.Force;
        _utf8Bom = options.Utf8Bom;
        _suppressUnsupported = options.SuppressUnsupported;
        _maxParallelism = options.MaxParallelism;
        _maxLineLength = options.MaxLineLength;
        _parseOptions = CSharpParseOptions.Default.WithLanguageVersion(options.LanguageVersion);
        _fileSystem = dependencies.FileSystem;
        _console = dependencies.Console;
        _consoleInput = dependencies.ConsoleInput;
        _formatter = dependencies.Formatter;
        _diffGenerator = dependencies.DiffGenerator;
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Executes the format command
    /// </summary>
    /// <param name="cancellationToken">A token to monitor for cancellation requests</param>
    /// <returns>Exit code: 0 = success, 1 = formatting needed (--check/--dry-run), 2 = error</returns>
    public async Task<int> ExecuteAsync(CancellationToken cancellationToken)
    {
        var missingPath = Array.Find(_paths, path => _fileSystem.FileExists(path) == false && _fileSystem.DirectoryExists(path) == false);

        if (missingPath != null)
        {
            _console.WriteErrorLine($"Path not found: {missingPath}");

            return ExitCodes.Error;
        }

        var files = FileSelection.CollectFiles(_paths, _fileSystem);

        if (files.Count == 0)
        {
            _console.WriteLine("No .cs files found.");

            return ExitCodes.Success;
        }

        var settings = await GetFileSettingsAsync(files, cancellationToken).ConfigureAwait(false);

        if (settings == null)
        {
            return ExitCodes.Error;
        }

        var confirmationExitCode = await ConfirmLargeRunIfRequiredAsync(files, settings, cancellationToken).ConfigureAwait(false);

        if (confirmationExitCode != null)
        {
            return confirmationExitCode.Value;
        }

        var summary = await ProcessFilesAsync(files, settings, cancellationToken).ConfigureAwait(false);

        PrintSummary(summary);

        // A file the formatter refuses is one the tool could not do its job on, unless the run reports it as a warning (CLI-017)
        if (summary.ErrorFiles > 0
            || (summary.SkippedUnsupported > 0 && _suppressUnsupported == false))
        {
            return ExitCodes.Error;
        }

        if ((_checkOnly || _dryRun) && summary.ChangedFiles > 0)
        {
            return ExitCodes.FormattingNeeded;
        }

        return ExitCodes.Success;
    }

    /// <summary>
    /// Determines whether an encoding represents UTF-8 with a byte order mark
    /// </summary>
    /// <param name="encoding">The encoding to inspect</param>
    /// <returns><see langword="true"/> if the encoding is UTF-8 and emits the expected byte order mark; otherwise, <see langword="false"/></returns>
    private static bool IsUtf8WithBom(Encoding encoding)
    {
        return encoding.CodePage == _utf8BomEncoding.CodePage
               && encoding.GetPreamble().AsSpan().SequenceEqual(_utf8BomEncoding.GetPreamble());
    }

    /// <summary>
    /// Gets the settings of every selected file: its maximum line length, which --max-line-length replaces (CLI-025, CLI-026),
    /// and its <c>generated_code</c> setting (CLI-028). When a configuration file has a problem that stops the run, the problems
    /// are written to standard error before any selected file is read (CLI-027, CLI-029)
    /// </summary>
    /// <param name="files">The selected files</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests</param>
    /// <returns>The settings of each file, or <see langword="null"/> when the run stops</returns>
    private async Task<IReadOnlyDictionary<string, FileSettings>> GetFileSettingsAsync(List<string> files, CancellationToken cancellationToken)
    {
        var (errorLines, settings) = await FileSettingsLookup.CheckAsync(files, _maxLineLength, _fileSystem, cancellationToken).ConfigureAwait(false);

        if (errorLines.Count == 0)
        {
            return settings;
        }

        foreach (var errorLine in errorLines)
        {
            _console.WriteErrorLine(errorLine);
        }

        return null;
    }

    /// <summary>
    /// Processes the collected files, up to <see cref="_maxParallelism"/> of them at the same time, writes the lines of every
    /// file in selection order as soon as every file selected before it has finished, and aggregates the result counters
    /// (CLI-022)
    /// </summary>
    /// <param name="files">Files to process</param>
    /// <param name="settings">The settings of each file</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The aggregate file-processing counters</returns>
    /// <remarks>
    /// When the run is canceled, or a file's processing is canceled, no further file is started; the files in progress run
    /// to their end, the lines of every finished file are written in selection order, also behind an unfinished file, and the
    /// cancellation is rethrown without counters. In write mode, no file's read runs while a write is in progress, so a file
    /// reached through two selected paths is never read while the other path's write has truncated it (CLI-022); formatting
    /// stays parallel
    /// </remarks>
    private async Task<FormatRunSummary> ProcessFilesAsync(List<string> files,
                                                           IReadOnlyDictionary<string, FileSettings> settings,
                                                           CancellationToken cancellationToken)
    {
        var outputs = new BufferedConsoleOutput[files.Count];
        var results = new FileProcessResult?[files.Count];
        var outputGate = new object();
        var nextToWrite = 0;
        var tasks = new List<Task>(files.Count);
        ExceptionDispatchInfo cancellation = null;

        using (SemaphoreSlim slots = new(_maxParallelism, _maxParallelism), fileAccess = _checkOnly || _dryRun ? null : new(1, 1))
        {
            for (var index = 0; index < files.Count; index++)
            {
                try
                {
                    await slots.WaitAsync(cancellationToken).ConfigureAwait(false);
                }
                catch (OperationCanceledException)
                {
                    break;
                }

                // A file whose processing was canceled stops the run like the run's own cancellation: no further file starts
                if (Volatile.Read(ref cancellation) != null)
                {
                    slots.Release();

                    break;
                }

                var fileIndex = index;

                outputs[fileIndex] = new BufferedConsoleOutput();

                tasks.Add(Task.Run(async () =>
                                   {
                                       try
                                       {
                                           var result = await ProcessSelectedFileAsync(files[fileIndex],
                                                                                       settings[files[fileIndex]],
                                                                                       outputs[fileIndex],
                                                                                       fileAccess,
                                                                                       cancellationToken).ConfigureAwait(false);

                                           lock (outputGate)
                                           {
                                               results[fileIndex] = result;

                                               while (nextToWrite < files.Count
                                                      && results[nextToWrite] != null)
                                               {
                                                   outputs[nextToWrite].FlushTo(_console);
                                                   nextToWrite++;
                                               }
                                           }
                                       }
                                       catch (OperationCanceledException ex)
                                       {
                                           Interlocked.CompareExchange(ref cancellation, ExceptionDispatchInfo.Capture(ex), null);
                                       }
                                       finally
                                       {
                                           slots.Release();
                                       }
                                   },
                                   CancellationToken.None));
            }

            await Task.WhenAll(tasks).ConfigureAwait(false);
        }

        return FinishRun(outputs, results, nextToWrite, cancellation, cancellationToken);
    }

    /// <summary>
    /// Finishes a run whose files have all ended: when the run or a file's processing was canceled, writes the lines of every
    /// finished file not written yet, in selection order, and rethrows the cancellation; otherwise aggregates the result
    /// counters of every file (CLI-022)
    /// </summary>
    /// <param name="outputs">The output of every started file, by selection index</param>
    /// <param name="results">The result of every finished file, by selection index</param>
    /// <param name="nextToWrite">Selection index of the first file whose lines are not written yet</param>
    /// <param name="cancellation">The cancellation of a file's processing, or <see langword="null"/></param>
    /// <param name="cancellationToken">Cancellation token of the run</param>
    /// <returns>The aggregate file-processing counters</returns>
    private FormatRunSummary FinishRun(BufferedConsoleOutput[] outputs,
                                       FileProcessResult?[] results,
                                       int nextToWrite,
                                       ExceptionDispatchInfo cancellation,
                                       CancellationToken cancellationToken)
    {
        if (cancellation != null
            || cancellationToken.IsCancellationRequested)
        {
            // Every finished file is named, also when a file selected before it is unfinished (CLI-022)
            for (var index = nextToWrite; index < results.Length; index++)
            {
                if (results[index] != null)
                {
                    outputs[index].FlushTo(_console);
                }
            }

            cancellation?.Throw();
            cancellationToken.ThrowIfCancellationRequested();
        }

        var totalFiles = 0;
        var changedFiles = 0;
        var skippedSyntaxErrors = 0;
        var skippedEncoding = 0;
        var skippedGenerated = 0;
        var errorFiles = 0;
        var skippedUnsupported = 0;
        var skippedHiddenCode = 0;

        foreach (var result in results)
        {
            var value = result.GetValueOrDefault();

            totalFiles += value.SkippedGeneratedCount == 0 ? 1 : 0;
            changedFiles += value.ChangedFileCount;
            skippedSyntaxErrors += value.SkippedSyntaxErrorCount;
            skippedEncoding += value.SkippedEncodingCount;
            skippedGenerated += value.SkippedGeneratedCount;
            errorFiles += value.ErrorFileCount;
            skippedUnsupported += value.SkippedUnsupportedCount;
            skippedHiddenCode += value.SkippedHiddenCodeCount;
        }

        return new FormatRunSummary(totalFiles,
                                    changedFiles,
                                    skippedSyntaxErrors,
                                    skippedEncoding,
                                    skippedGenerated,
                                    errorFiles,
                                    skippedUnsupported,
                                    skippedHiddenCode);
    }

    /// <summary>
    /// Processes one selected file: a file generated by its setting or its name is skipped without being read; every other file is processed
    /// by <see cref="ProcessFileAsync"/>
    /// </summary>
    /// <param name="filePath">The file path to process</param>
    /// <param name="settings">The settings of the file</param>
    /// <param name="console">The output that collects the file's lines</param>
    /// <param name="fileAccess">The gate every read and write of the run takes in write mode; <see langword="null"/> when nothing is written</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests</param>
    /// <returns>The processing counters for the file</returns>
    private async Task<FileProcessResult> ProcessSelectedFileAsync(string filePath,
                                                                   FileSettings settings,
                                                                   BufferedConsoleOutput console,
                                                                   SemaphoreSlim fileAccess,
                                                                   CancellationToken cancellationToken)
    {
        if (FileSelection.IsGeneratedFile(filePath, settings.GeneratedCode))
        {
            if (_verbose)
            {
                console.WriteLine($"Skipped (generated): {filePath}");
            }

            return FileProcessResult.SkippedGenerated;
        }

        return await ProcessFileAsync(filePath, settings, console, fileAccess, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Determines whether a parsed file is skipped before formatting, for the reason the formatter's
    /// <see cref="ReihitsuFormatter.GetDocumentSkipReason(SyntaxTree, bool, CancellationToken)"/> gives: it holds syntax errors, it is generated by its header, or
    /// it holds code hidden in another build configuration, the first of these that applies. A skipped file is named in verbose
    /// mode. Every reason is listed, so a reason added later throws here until the command names it, instead of being reported
    /// as an unchanged file
    /// </summary>
    /// <param name="filePath">The file path</param>
    /// <param name="syntaxTree">The parsed file</param>
    /// <param name="isNotGenerated">Whether the file's setting states that it is not generated, so that its header does not count (SHARED-GEN-003)</param>
    /// <param name="console">The output that collects the file's lines</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests</param>
    /// <returns>The processing counters of the skipped file, or <see langword="null"/> when the file is formatted</returns>
    private FileProcessResult? GetSkipResult(string filePath,
                                             SyntaxTree syntaxTree,
                                             bool isNotGenerated,
                                             BufferedConsoleOutput console,
                                             CancellationToken cancellationToken)
    {
        // The formatter leaves such a file as written; it is named as skipped, by the formatter's own definition and order, so
        // that the user learns why a file that may need formatting was left alone (CLI-008, CLI-021)
        var reason = ReihitsuFormatter.GetDocumentSkipReason(syntaxTree, isNotGenerated, cancellationToken);

        switch (reason)
        {
            case DocumentSkipReason.SyntaxErrors:
                return NameSkippedFile(filePath, console, "syntax errors", FileProcessResult.SkippedSyntaxError);

            case DocumentSkipReason.Generated:
                return NameSkippedFile(filePath, console, "generated", FileProcessResult.SkippedGenerated);

            case DocumentSkipReason.HiddenCode:
                return NameSkippedFile(filePath, console, "code hidden in another build configuration", FileProcessResult.SkippedHiddenCode);

            case DocumentSkipReason.None:
                return null;

            default:
                throw new UnreachableException($"The format command does not handle the document skip reason '{reason}'.");
        }
    }

    /// <summary>
    /// Names a file skipped before formatting in verbose mode
    /// </summary>
    /// <param name="filePath">The file path</param>
    /// <param name="console">The output that collects the file's lines</param>
    /// <param name="reason">The reason named in parentheses</param>
    /// <param name="result">The processing counters of the skipped file</param>
    /// <returns>The processing counters of the skipped file</returns>
    private FileProcessResult NameSkippedFile(string filePath, BufferedConsoleOutput console, string reason, FileProcessResult result)
    {
        if (_verbose)
        {
            console.WriteLine($"Skipped ({reason}): {filePath}");
        }

        return result;
    }

    /// <summary>
    /// Processes a single file and returns aggregate counters for summary reporting
    /// </summary>
    /// <param name="filePath">The file path to process</param>
    /// <param name="settings">The settings of the file</param>
    /// <param name="console">The output that collects the file's lines</param>
    /// <param name="fileAccess">The gate every read and write of the run takes in write mode; <see langword="null"/> when nothing is written</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests</param>
    /// <returns>The processing counters for the file</returns>
    private async Task<FileProcessResult> ProcessFileAsync(string filePath,
                                                           FileSettings settings,
                                                           BufferedConsoleOutput console,
                                                           SemaphoreSlim fileAccess,
                                                           CancellationToken cancellationToken)
    {
        try
        {
            var fileRead = await ReadFileAsync(filePath, fileAccess, cancellationToken).ConfigureAwait(false);
            var originalContent = fileRead.Content;
            var syntaxTree = CSharpSyntaxTree.ParseText(originalContent, _parseOptions, filePath, cancellationToken: cancellationToken);
            var isNotGenerated = settings.GeneratedCode == false;
            var skipResult = GetSkipResult(filePath, syntaxTree, isNotGenerated, console, cancellationToken);

            if (skipResult != null)
            {
                return skipResult.Value;
            }

            var formattingResult = isNotGenerated
                                       ? _formatter.FormatNotGeneratedSyntaxTree(syntaxTree, settings.MaximumLineLength, cancellationToken)
                                       : _formatter.FormatSyntaxTree(syntaxTree, settings.MaximumLineLength, cancellationToken);

            if (formattingResult.Unsupported != null)
            {
                ReportUnsupported(filePath, formattingResult.Unsupported, console);

                return FileProcessResult.SkippedUnsupported;
            }

            var formattedContent = (await formattingResult.Output.GetTextAsync(cancellationToken).ConfigureAwait(false)).ToString();
            var hasContentChanges = string.Equals(originalContent, formattedContent, StringComparison.Ordinal) == false;
            var hasEncodingChanges = _utf8Bom && IsUtf8WithBom(fileRead.Encoding) == false;

            if (hasContentChanges == false && hasEncodingChanges == false)
            {
                if (_verbose)
                {
                    console.WriteLine($"Unchanged: {filePath}");
                }

                return FileProcessResult.NoChange;
            }

            await HandleChangedFileAsync(filePath,
                                         originalContent,
                                         formattedContent,
                                         fileRead.Encoding,
                                         console,
                                         fileAccess,
                                         cancellationToken).ConfigureAwait(false);

            return FileProcessResult.Changed;
        }
        catch (OperationCanceledException)
        {
            // Cancellation is not a per-file error: let it propagate so the run starts no further file.
            throw;
        }
        catch (DecoderFallbackException)
        {
            console.WriteErrorLine($"Skipped (could not decode): {filePath}");

            return FileProcessResult.SkippedEncoding;
        }
        catch (Exception ex)
        {
            console.WriteErrorLine($"Error processing {filePath}: {ex.Message}");

            return FileProcessResult.Error;
        }
    }

    /// <summary>
    /// Reads a file; in write mode it takes the run's file-access gate, so the read never sees a file another selected path
    /// is writing
    /// </summary>
    /// <param name="filePath">The file path to read</param>
    /// <param name="fileAccess">The gate every read and write of the run takes in write mode; <see langword="null"/> when nothing is written</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests</param>
    /// <returns>The file's content and detected encoding</returns>
    private async Task<FileReadResult> ReadFileAsync(string filePath, SemaphoreSlim fileAccess, CancellationToken cancellationToken)
    {
        if (fileAccess == null)
        {
            return await _fileSystem.ReadFileAsync(filePath, cancellationToken).ConfigureAwait(false);
        }

        await fileAccess.WaitAsync(cancellationToken).ConfigureAwait(false);

        try
        {
            return await _fileSystem.ReadFileAsync(filePath, cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            fileAccess.Release();
        }
    }

    /// <summary>
    /// Reports a file the formatter refuses as unsupported on standard error, as an error, or as a warning with
    /// <c>--suppress-unsupported</c>, with the one-based line and column of the shape's first character (CLI-019, CLI-020)
    /// </summary>
    /// <param name="filePath">The file path</param>
    /// <param name="unsupported">The shape the formatter refuses the file for</param>
    /// <param name="console">The output that collects the file's lines</param>
    private void ReportUnsupported(string filePath, UnsupportedSyntax unsupported, BufferedConsoleOutput console)
    {
        var severity = _suppressUnsupported ? "warning" : "error";
        var start = unsupported.Location.GetLineSpan().StartLinePosition;

        console.WriteErrorLine($"{severity}: {filePath}({start.Line + 1},{start.Character + 1}): unsupported syntax: {unsupported.Reason}. The file was left unchanged.");
    }

    /// <summary>
    /// Handles output and optional writing for a changed file; a write is not started once the run is canceled, and a write
    /// that has started is not interrupted, so a canceled run never leaves a truncated file (CLI-022). A write holds the run's
    /// file-access gate, so no read of the run sees the file while it is truncated
    /// </summary>
    /// <param name="filePath">The file path</param>
    /// <param name="originalContent">The original file content</param>
    /// <param name="formattedContent">The formatted file content</param>
    /// <param name="originalEncoding">The encoding detected while reading the original file</param>
    /// <param name="console">The output that collects the file's lines</param>
    /// <param name="fileAccess">The gate every read and write of the run takes in write mode; <see langword="null"/> when nothing is written</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests before the write starts</param>
    /// <returns>A task that completes when file handling is finished</returns>
    private async Task HandleChangedFileAsync(string filePath,
                                              string originalContent,
                                              string formattedContent,
                                              Encoding originalEncoding,
                                              BufferedConsoleOutput console,
                                              SemaphoreSlim fileAccess,
                                              CancellationToken cancellationToken)
    {
        if (_checkOnly)
        {
            console.WriteLine($"Not formatted: {filePath}");

            return;
        }

        if (_dryRun)
        {
            console.WriteLine($"Would format: {filePath}");

            if (string.Equals(originalContent, formattedContent, StringComparison.Ordinal) == false)
            {
                console.WriteLine(_diffGenerator.Generate(filePath, originalContent, formattedContent));
            }

            return;
        }

        var outputEncoding = _utf8Bom ? _utf8BomEncoding : originalEncoding;

        await fileAccess.WaitAsync(cancellationToken).ConfigureAwait(false);

        try
        {
            cancellationToken.ThrowIfCancellationRequested();

            await _fileSystem.WriteAllTextAsync(filePath, formattedContent, outputEncoding)
                             .ConfigureAwait(false);
        }
        finally
        {
            fileAccess.Release();
        }

        console.WriteLine($"Formatted: {filePath}");
    }

    /// <summary>
    /// Determines whether a file is marked as auto-generated for large-run planning
    /// </summary>
    /// <param name="filePath">The file path to inspect</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests</param>
    /// <returns>A task containing <see langword="true"/> when the file is marked as auto-generated; otherwise, <see langword="false"/></returns>
    private async Task<bool> IsAutoGeneratedFileAsync(string filePath, CancellationToken cancellationToken)
    {
        try
        {
            var sourceHeader = await _fileSystem.ReadSourceHeaderAsync(filePath, cancellationToken).ConfigureAwait(false);
            var syntaxTree = CSharpSyntaxTree.ParseText(sourceHeader, path: filePath, cancellationToken: cancellationToken);

            return _formatter.IsAutoGeneratedSource(syntaxTree, cancellationToken);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception)
        {
            // Planning must not replace the normal per-file error and encoding handling. A file that cannot be
            // inspected remains a confirmation candidate and is processed through the usual path after confirmation.
            return false;
        }
    }

    /// <summary>
    /// Asks the user to confirm the run when it would write more than <see cref="LargeRunConfirmationThreshold"/> files that are
    /// not generated by their setting, their name, or their header (CLI-018)
    /// </summary>
    /// <param name="files">The collected file paths</param>
    /// <param name="settings">The settings of each file</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests</param>
    /// <returns>A task containing the exit code to return when the run must not continue; otherwise, <see langword="null"/></returns>
    private async Task<int?> ConfirmLargeRunIfRequiredAsync(List<string> files,
                                                            IReadOnlyDictionary<string, FileSettings> settings,
                                                            CancellationToken cancellationToken)
    {
        // Only the real formatting path writes files; --check and --dry-run never need confirmation.
        if (_checkOnly || _dryRun || _force)
        {
            return null;
        }

        var candidateFiles = files.Where(filePath => FileSelection.IsGeneratedFile(filePath, settings[filePath].GeneratedCode) == false).ToArray();

        if (candidateFiles.Length <= LargeRunConfirmationThreshold)
        {
            return null;
        }

        var fileCount = 0;

        foreach (var filePath in candidateFiles)
        {
            if (settings[filePath].GeneratedCode == false
                || await IsAutoGeneratedFileAsync(filePath, cancellationToken).ConfigureAwait(false) == false)
            {
                fileCount++;
            }
        }

        if (fileCount <= LargeRunConfirmationThreshold)
        {
            return null;
        }

        if (_consoleInput.IsInteractive == false)
        {
            _console.WriteErrorLine($"This run would format {fileCount} file(s), but standard input is not interactive, so the confirmation prompt cannot be answered. Use --force to format without confirmation.");

            return ExitCodes.Error;
        }

        _console.WriteLine($"This run will format {fileCount} file(s). Continue? [y/N]");

        var answer = _consoleInput.ReadLine()?.Trim();

        if (string.Equals(answer, "y", StringComparison.OrdinalIgnoreCase)
            || string.Equals(answer, "yes", StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        _console.WriteLine("Formatting aborted. No files were changed.");

        return ExitCodes.Success;
    }

    /// <summary>
    /// Prints a summary of the formatting operation to the console
    /// </summary>
    /// <param name="summary">The counters of the run</param>
    private void PrintSummary(FormatRunSummary summary)
    {
        _console.WriteLine(string.Empty);

        if (_checkOnly)
        {
            _console.WriteLine($"{summary.ChangedFiles} of {summary.TotalFiles} file(s) need formatting.");
        }
        else if (_dryRun)
        {
            _console.WriteLine($"{summary.ChangedFiles} of {summary.TotalFiles} file(s) would be formatted.");
        }
        else
        {
            _console.WriteLine($"Formatted {summary.ChangedFiles} of {summary.TotalFiles} file(s).");
        }

        if (summary.SkippedGenerated > 0)
        {
            _console.WriteLine($"Skipped {summary.SkippedGenerated} generated file(s).");
        }

        if (summary.SkippedSyntaxErrors > 0)
        {
            _console.WriteLine($"Skipped {summary.SkippedSyntaxErrors} file(s) with syntax errors.");
        }

        if (summary.SkippedHiddenCode > 0)
        {
            _console.WriteLine($"Skipped {summary.SkippedHiddenCode} file(s) with code hidden in another build configuration.");
        }

        if (summary.SkippedUnsupported > 0)
        {
            _console.WriteLine($"Skipped {summary.SkippedUnsupported} file(s) with unsupported syntax.");
        }

        if (summary.SkippedEncoding > 0)
        {
            _console.WriteLine($"Skipped {summary.SkippedEncoding} file(s) that could not be decoded.");
        }

        if (summary.ErrorFiles > 0)
        {
            _console.WriteLine($"{summary.ErrorFiles} file(s) encountered errors.");
        }
    }

    #endregion // Methods
}