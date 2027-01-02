using System.IO;

using Microsoft.CodeAnalysis;

namespace Reihitsu.Formatter.Test.Helpers;

/// <summary>
/// The test host's trusted platform assemblies, which include Roslyn and Reihitsu, as paths and as metadata references.
/// This is the one owner of the host reference set for the formatter, analyzer, and self-hosting tests; ad-hoc compilations
/// and workspaces that are not built by the analyzer tests' verifier use it, while the verifier compiles against its own
/// reference assemblies instead
/// </summary>
public static class HostMetadataReferences
{
    #region Fields

    /// <summary>
    /// The host's metadata references, read once per test host on first use. Metadata references are immutable and meant
    /// to be shared across compilations, so every test reuses them instead of reading every assembly file again
    /// </summary>
    private static readonly Lazy<MetadataReference[]> _references = new(() => [.. GetPaths().Select(path => MetadataReference.CreateFromFile(path))]);

    #endregion // Fields

    #region Methods

    /// <summary>
    /// Reads the assembly paths the test host lists in <c>TRUSTED_PLATFORM_ASSEMBLIES</c>, skipping empty entries
    /// </summary>
    /// <returns>The assembly paths, or an empty array when the host lists no trusted platform assemblies</returns>
    public static string[] GetPaths()
    {
        var trustedPlatformAssemblies = AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES") as string;

        return trustedPlatformAssemblies?.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries)
                   ?? [];
    }

    /// <summary>
    /// Returns one metadata reference per assembly path <see cref="GetPaths"/> returns. Every call returns the same
    /// reference instances, created once per test host, in an array of its own, so a caller that writes into the array
    /// leaves the next caller's set unchanged
    /// </summary>
    /// <returns>The metadata references, or an empty array when the host lists no trusted platform assemblies</returns>
    public static MetadataReference[] Create()
    {
        return [.. _references.Value];
    }

    #endregion // Methods
}