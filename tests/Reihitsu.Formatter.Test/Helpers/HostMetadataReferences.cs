using System;
using System.IO;
using System.Linq;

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
    /// Creates one metadata reference per assembly path <see cref="GetPaths"/> returns. The set is materialized, so a
    /// caller can hand the same reference instances to every project of one solution
    /// </summary>
    /// <returns>The metadata references, or an empty array when the host lists no trusted platform assemblies</returns>
    public static MetadataReference[] Create()
    {
        return [.. GetPaths().Select(path => MetadataReference.CreateFromFile(path))];
    }

    #endregion // Methods
}