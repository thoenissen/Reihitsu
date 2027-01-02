using System.Collections.Generic;

using Microsoft.CodeAnalysis;

namespace Reihitsu.Analyzer.Core;

/// <summary>
/// Compares constructors by their signature, as the compiler tells two constructors of one class apart
/// </summary>
internal static class ConstructorSignatureUtilities
{
    #region Methods

    /// <summary>
    /// Determines whether two constructors both take or both lack an <c>__arglist</c> and have the same number of
    /// parameters, with the same type and the same reference kind at each position. <c>in</c> and <c>ref readonly</c> are
    /// one reference kind
    /// </summary>
    /// <param name="left">First constructor</param>
    /// <param name="right">Second constructor</param>
    /// <returns><see langword="true"/> if the signatures are the same</returns>
    internal static bool HaveSameSignature(IMethodSymbol left, IMethodSymbol right)
    {
        return left.IsVararg == right.IsVararg
               && left.Parameters.Length == right.Parameters.Length
               && left.Parameters.Zip(right.Parameters, HaveSameReferenceKindAndType).All(static areSame => areSame);
    }

    /// <summary>
    /// Determines whether two constructor parameters have the same reference kind and the same type
    /// </summary>
    /// <param name="left">First parameter</param>
    /// <param name="right">Second parameter</param>
    /// <returns><see langword="true"/> if the parameters are the same in the signature</returns>
    private static bool HaveSameReferenceKindAndType(IParameterSymbol left, IParameterSymbol right)
    {
        return GetComparedReferenceKind(left) == GetComparedReferenceKind(right)
               && AreSameType(left.Type, right.Type);
    }

    /// <summary>
    /// Gets the reference kind of a constructor parameter, with <c>in</c> in place of <c>ref readonly</c>
    /// </summary>
    /// <param name="parameter">Parameter</param>
    /// <returns>The reference kind to compare</returns>
    private static RefKind GetComparedReferenceKind(IParameterSymbol parameter)
    {
        return parameter.RefKind == RefKind.RefReadOnlyParameter ? RefKind.In : parameter.RefKind;
    }

    /// <summary>
    /// Determines whether the compiler refuses two constructors of one class that differ only in the two parameter types.
    /// No public comparison of the compiler ignores the reference kinds inside a function pointer type, so the types are
    /// compared part by part
    /// </summary>
    /// <param name="left">First type</param>
    /// <param name="right">Second type</param>
    /// <returns><see langword="true"/> if the types are the same in a signature</returns>
    private static bool AreSameType(ITypeSymbol left, ITypeSymbol right)
    {
        return (left, right) switch
               {
                   (IArrayTypeSymbol leftArray, IArrayTypeSymbol rightArray) => leftArray.Rank == rightArray.Rank
                                                                                && AreSameType(leftArray.ElementType, rightArray.ElementType),
                   (IPointerTypeSymbol leftPointer, IPointerTypeSymbol rightPointer) => AreSameType(leftPointer.PointedAtType,
                                                                                                    rightPointer.PointedAtType),
                   (
                       IFunctionPointerTypeSymbol leftPointer,
                       IFunctionPointerTypeSymbol rightPointer
                   ) => HaveSameFunctionSignature(leftPointer.Signature,
                                                  rightPointer.Signature),
                   (INamedTypeSymbol leftNamed, INamedTypeSymbol rightNamed) => AreSameNamedType(leftNamed, rightNamed),
                   _ => (IsObjectOrDynamic(left) && IsObjectOrDynamic(right))
                        || SymbolEqualityComparer.Default.Equals(left, right)
               };
    }

    /// <summary>
    /// Determines whether two named types have the same definition, type arguments, and containing types. A tuple type has the
    /// definition and the type arguments of its <c>ValueTuple</c>, so its element names do not count, and a native integer
    /// type is compared as the structure it stands for
    /// </summary>
    /// <param name="left">First type</param>
    /// <param name="right">Second type</param>
    /// <returns><see langword="true"/> if the types are the same in a signature</returns>
    private static bool AreSameNamedType(INamedTypeSymbol left, INamedTypeSymbol right)
    {
        left = left.NativeIntegerUnderlyingType ?? left;
        right = right.NativeIntegerUnderlyingType ?? right;

        return SymbolEqualityComparer.Default.Equals(left.OriginalDefinition, right.OriginalDefinition)
               && left.TypeArguments.Zip(right.TypeArguments, AreSameType).All(static areSame => areSame)
               && (left.ContainingType == null || AreSameNamedType(left.ContainingType, right.ContainingType));
    }

    /// <summary>
    /// Determines whether two function pointer signatures are the same. Inside a function pointer type only passing or
    /// returning by value differs from doing so by reference, whatever the kind of the reference
    /// </summary>
    /// <param name="left">First signature</param>
    /// <param name="right">Second signature</param>
    /// <returns><see langword="true"/> if the function pointer types are the same in a signature</returns>
    private static bool HaveSameFunctionSignature(IMethodSymbol left, IMethodSymbol right)
    {
        return left.CallingConvention == right.CallingConvention
               && new HashSet<ISymbol>(left.UnmanagedCallingConventionTypes,
                                       SymbolEqualityComparer.Default).SetEquals(right.UnmanagedCallingConventionTypes)
               && left.Parameters.Length == right.Parameters.Length
               && (left.RefKind == RefKind.None) == (right.RefKind == RefKind.None)
               && AreSameType(left.ReturnType, right.ReturnType)
               && left.Parameters.Zip(right.Parameters,
                                      static (leftParameter, rightParameter) => (leftParameter.RefKind == RefKind.None)
                                                                                == (rightParameter.RefKind == RefKind.None)
                                                                                && AreSameType(leftParameter.Type, rightParameter.Type))
                                 .All(static areSame => areSame);
    }

    /// <summary>
    /// Determines whether a type is <c>object</c> or <c>dynamic</c>
    /// </summary>
    /// <param name="type">Type</param>
    /// <returns><see langword="true"/> if the type is <c>object</c> or <c>dynamic</c></returns>
    private static bool IsObjectOrDynamic(ITypeSymbol type)
    {
        return type.SpecialType == SpecialType.System_Object || type.TypeKind == TypeKind.Dynamic;
    }

    #endregion // Methods
}