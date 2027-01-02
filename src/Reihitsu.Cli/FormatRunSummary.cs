namespace Reihitsu.Cli;

/// <summary>
/// The counters of one format run, aggregated over every selected file
/// </summary>
/// <param name="TotalFiles">The total number of files processed</param>
/// <param name="ChangedFiles">The number of files that were changed or need changes</param>
/// <param name="SkippedSyntaxErrors">The number of files skipped due to syntax errors</param>
/// <param name="SkippedEncoding">The number of files skipped because they could not be decoded using their detected encoding</param>
/// <param name="SkippedGenerated">The number of generated files that were skipped</param>
/// <param name="ErrorFiles">The number of files that encountered errors during processing</param>
/// <param name="SkippedUnsupported">The number of files skipped because the formatter refuses them as unsupported</param>
/// <param name="SkippedHiddenCode">The number of files skipped because they hold code that another build configuration hides</param>
internal sealed record FormatRunSummary(int TotalFiles,
                                        int ChangedFiles,
                                        int SkippedSyntaxErrors,
                                        int SkippedEncoding,
                                        int SkippedGenerated,
                                        int ErrorFiles,
                                        int SkippedUnsupported,
                                        int SkippedHiddenCode);