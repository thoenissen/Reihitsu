using Microsoft.CodeAnalysis.CSharp;

namespace Reihitsu.Cli;

/// <summary>
/// The option values of one run of <see cref="FormatCommandHandler"/>
/// </summary>
/// <param name="CheckOnly">If <see langword="true"/>, only check whether files are formatted without writing changes</param>
/// <param name="DryRun">If <see langword="true"/>, show what would change without applying</param>
/// <param name="Verbose">If <see langword="true"/>, show detailed output for every file</param>
/// <param name="Force">If <see langword="true"/>, skip the confirmation prompt for large formatting runs</param>
/// <param name="Utf8Bom">If <see langword="true"/>, normalize processed files to UTF-8 with a byte order mark</param>
/// <param name="LanguageVersion">The resolved C# language version every file is parsed and formatted for</param>
/// <param name="SuppressUnsupported">If <see langword="true"/>, report a file the formatter refuses as unsupported as a warning that does not change the exit code</param>
/// <param name="MaxParallelism">Maximum number of files processed at the same time; <c>1</c> processes one file after another</param>
/// <param name="MaxLineLength">The maximum line length of every file, or <see langword="null"/> to take each file's from its nearest configuration file</param>
internal sealed record FormatCommandOptions(bool CheckOnly,
                                            bool DryRun,
                                            bool Verbose,
                                            bool Force,
                                            bool Utf8Bom,
                                            LanguageVersion LanguageVersion,
                                            bool SuppressUnsupported,
                                            int MaxParallelism,
                                            int? MaxLineLength);