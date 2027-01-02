namespace Reihitsu.Cli;

/// <summary>
/// What the configuration files say about one selected file
/// </summary>
/// <param name="MaximumLineLength">The maximum line length of the file, or <see langword="null"/> to pass the formatter none (CLI-025, CLI-026)</param>
/// <param name="GeneratedCode">The value of <c>generated_code</c>, or <see langword="null"/> when the setting does not decide (CLI-028, SHARED-GEN-003)</param>
internal readonly record struct FileSettings(int? MaximumLineLength, bool? GeneratedCode);