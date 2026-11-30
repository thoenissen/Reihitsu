using System;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;

namespace Reihitsu.Analyzer.Test.Base;

/// <summary>
/// Declares the runtime support types of a C# union declaration, <c>IUnion</c> and <c>UnionAttribute</c>, in an assembly
/// a test can reference, outside the test's own source, where no rule reports them. The .NET 11 reference assemblies the
/// analyzer tests compile against declare both types themselves, so a union compiles without this reference as well
/// </summary>
internal static class UnionSupport
{
    #region Constants

    /// <summary>
    /// Source of the runtime support types the compiler requires for a union declaration
    /// </summary>
    private const string SupportSource = """
                                         namespace System.Runtime.CompilerServices
                                         {
                                             public interface IUnion
                                             {
                                                 object Value { get; }
                                             }

                                             [AttributeUsage(AttributeTargets.Struct | AttributeTargets.Class)]
                                             public sealed class UnionAttribute : Attribute
                                             {
                                             }
                                         }
                                         """;

    #endregion // Constants

    #region Fields

    /// <summary>
    /// Compiled support assembly, shared by every test
    /// </summary>
    private static readonly Lazy<Task<MetadataReference>> _reference = new(() => CompiledAssemblyReference.CreateAsync("UnionSupport", SupportSource));

    #endregion // Fields

    #region Methods

    /// <summary>
    /// Returns the support assembly as a metadata reference
    /// </summary>
    /// <returns>Metadata reference to the support assembly</returns>
    internal static Task<MetadataReference> GetReferenceAsync()
    {
        return _reference.Value;
    }

    /// <summary>
    /// Returns the support assembly as a metadata reference, for configuration that cannot await, such as a
    /// <see cref="FixAllScenario"/>
    /// </summary>
    /// <returns>Metadata reference to the support assembly</returns>
    internal static MetadataReference GetReference()
    {
        return _reference.Value.GetAwaiter().GetResult();
    }

    #endregion // Methods
}