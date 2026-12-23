using Microsoft.CodeAnalysis;

using Reihitsu.Analyzer.Enumerations;

namespace Reihitsu.Analyzer.Base;

/// <summary>
/// Base class for struct equality performance analyzers
/// </summary>
public class StructEqualityPerformanceAnalyzerBase : DiagnosticAnalyzerBase
{
    #region Constructor

    /// <inheritdoc />
    internal StructEqualityPerformanceAnalyzerBase(string diagnosticId, DiagnosticCategory category)
        : base(diagnosticId, category)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Determines whether a type lacks equality members: a struct without its own equality members, or a nullable
    /// value type or a value tuple that holds such a struct at any level of nesting (SHARED-EQUAL-001, SHARED-EQUAL-003)
    /// </summary>
    /// <param name="compilation">Compilation</param>
    /// <param name="type">Type</param>
    /// <returns><see langword="true"/> if comparing the type falls back to the default equality behavior of a struct</returns>
    protected static bool LacksEqualityMembers(Compilation compilation, ITypeSymbol type)
    {
        return type switch
               {
                   INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } nullableType => LacksEqualityMembers(compilation,
                                                                                                                                           nullableType.TypeArguments[0]),
                   INamedTypeSymbol { IsTupleType: true } tupleType => tupleType.TupleElements.Any(element => LacksEqualityMembers(compilation,
                                                                                                                                   element.Type)),
                   { TypeKind: TypeKind.Struct } => AreEqualityMembersImplemented(compilation, type) == false,
                   _ => false
               };
    }

    /// <summary>
    /// Checking of the equality members are implemented
    /// </summary>
    /// <param name="compilation">Compilation</param>
    /// <param name="type">Type</param>
    /// <returns>Are the equality members implemented?</returns>
    protected static bool AreEqualityMembersImplemented(Compilation compilation, ITypeSymbol type)
    {
        var equatableType = compilation.GetTypeByMetadataName("System.IEquatable`1")?.Construct(type);

        if (equatableType != null
            && type.AllInterfaces.Any(implementedInterface => SymbolEqualityComparer.Default.Equals(implementedInterface, equatableType)))
        {
            return true;
        }

        var hasOverrideOfEquals = false;
        var hasOverrideOfGetHashCode = false;

        foreach (var member in type.GetMembers())
        {
            if (member is IMethodSymbol method)
            {
                switch (method.Name)
                {
                    case "Equals" when method.Parameters.Length == 1
                                       && method.Parameters[0].Type.SpecialType == SpecialType.System_Object
                                       && method.IsOverride:
                        {
                            hasOverrideOfEquals = true;
                        }
                        break;

                    case "GetHashCode" when method.Parameters.Length == 0
                                            && method.IsOverride:
                        {
                            hasOverrideOfGetHashCode = true;
                        }
                        break;
                }
            }
        }

        return hasOverrideOfEquals
               && hasOverrideOfGetHashCode;
    }

    #endregion // Methods
}