using System;
using System.IO;
using System.Linq;

using Microsoft.CodeAnalysis;

namespace Reihitsu.Analyzer.Test.Base;

/// <summary>
/// The metadata references of the test host's trusted platform assemblies, which include Roslyn and Reihitsu. Ad-hoc
/// compilations and workspaces that are not built by the verifier use this set; the verifier compiles against
/// <see cref="TestReferenceAssemblies"/> instead
/// </summary>
internal static class HostMetadataReferences
{
    #region Methods

    /// <summary>
    /// Creates one metadata reference per assembly the test host lists in <c>TRUSTED_PLATFORM_ASSEMBLIES</c>. The set
    /// is materialized, so a caller can hand the same reference instances to every project of one solution
    /// </summary>
    /// <returns>The metadata references, or an empty array when the host lists no trusted platform assemblies</returns>
    internal static MetadataReference[] Create()
    {
        var trustedPlatformAssemblies = AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES") as string;
        var referencePaths = trustedPlatformAssemblies?.Split(Path.PathSeparator)
                                 ?? [];

        return [.. referencePaths.Select(path => MetadataReference.CreateFromFile(path))];
    }

    #endregion // Methods
}