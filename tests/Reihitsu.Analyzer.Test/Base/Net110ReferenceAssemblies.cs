using System.IO;

using Microsoft.CodeAnalysis.Testing;

namespace Reihitsu.Analyzer.Test.Base;

/// <summary>
/// The .NET 11 reference assemblies, for tests whose source calls framework members that the .NET 9 reference
/// assemblies the analyzer tests use by default do not contain, such as <c>Enumerable.LeftJoin</c> or
/// <c>Enumerable.FullJoin</c>
/// </summary>
internal static class Net110ReferenceAssemblies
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