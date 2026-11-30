using System.IO;

using Microsoft.CodeAnalysis.Testing;

namespace Reihitsu.Analyzer.Test.Base;

/// <summary>
/// The reference assemblies every analyzer test compiles its sources against: the .NET 11 framework, the same
/// framework the fixture tooling compiles a fixture against
/// </summary>
internal static class TestReferenceAssemblies
{
    #region Properties

    /// <summary>
    /// The reference assemblies of <c>Microsoft.NETCore.App.Ref</c> 11.0.0
    /// </summary>
    internal static ReferenceAssemblies Value { get; } = new ReferenceAssemblies("net11.0",
                                                                                 new PackageIdentity("Microsoft.NETCore.App.Ref", "11.0.0"),
                                                                                 Path.Combine("ref", "net11.0"));

    #endregion // Properties
}