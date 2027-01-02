using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Core;
using Reihitsu.Analyzer.Enumerations;

namespace Reihitsu.Analyzer.Rules.Performance;

/// <summary>
/// RH1001: Types used as dictionary keys or in hash sets must implement equality members
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH1001TypesUsedAsKeysMustImplementEqualityMembersAnalyzer : StructEqualityPerformanceAnalyzerBase
{
    #region Fields

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH1001";

    /// <summary>
    /// Relevant collection types
    /// </summary>
    private static readonly string[] _collectionTypes = [
                                                            "System.Collections.Generic.Dictionary`2",
                                                            "System.Collections.Generic.HashSet`1",
                                                            "System.Collections.Concurrent.ConcurrentDictionary`2",
                                                            "System.Collections.Immutable.ImmutableDictionary`2",
                                                            "System.Collections.Immutable.ImmutableHashSet`1",
                                                            "System.Collections.Frozen.FrozenDictionary`2",
                                                            "System.Collections.Frozen.FrozenSet`1"
                                                        ];

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH1001TypesUsedAsKeysMustImplementEqualityMembersAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Performance)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Is the type a relevant collection type?
    /// </summary>
    /// <param name="compilation">Compilation</param>
    /// <param name="genericType">Generic collection type</param>
    /// <returns>Is the type check relevant?</returns>
    private static bool IsRelevantCollectionType(Compilation compilation, INamedTypeSymbol genericType)
    {
        if (genericType.IsGenericType == false)
        {
            return false;
        }

        var unboundGenericType = genericType.ConstructUnboundGenericType();

        foreach (var collectionType in _collectionTypes)
        {
            var collectionTypeSymbol = compilation.GetTypeByMetadataName(collectionType)?.ConstructUnboundGenericType();

            if (collectionTypeSymbol != null
                && SymbolEqualityComparer.Default.Equals(unboundGenericType, collectionTypeSymbol))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Determines whether a collection type should produce the diagnostic
    /// </summary>
    /// <param name="compilation">Compilation</param>
    /// <param name="collectionType">Collection type</param>
    /// <returns><see langword="true"/> if the key is a struct without equality members</returns>
    private static bool ShouldReportDiagnostic(Compilation compilation, INamedTypeSymbol collectionType)
    {
        // Only the key position is hashed. For every recognized collection type the key is the first
        // type argument (dictionaries: key, value; sets: element), so restrict the check to index 0.
        var keyType = collectionType.TypeArguments[0];

        return LacksEqualityMembers(compilation, keyType);
    }

    /// <summary>
    /// Determines whether a type reference is the collection type being explicitly constructed
    /// </summary>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="typeReference">Collection type reference</param>
    /// <param name="collectionType">Bound collection type</param>
    /// <returns><see langword="true"/> if the type reference is the explicitly constructed type</returns>
    private static bool IsExplicitlyConstructedType(SemanticModel semanticModel, TypeSyntax typeReference, INamedTypeSymbol collectionType)
    {
        var objectCreation = typeReference.FirstAncestorOrSelf<ObjectCreationExpressionSyntax>();

        return objectCreation != null
               && objectCreation.Type.Span.Contains(typeReference.Span)
               && semanticModel.GetTypeInfo(objectCreation).Type is INamedTypeSymbol createdType
               && SymbolEqualityComparer.Default.Equals(createdType, collectionType);
    }

    /// <summary>
    /// Determines whether every object creation directly initialized through a generic type reference supplies
    /// an explicit custom equality comparer
    /// </summary>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="typeReference">Collection type reference</param>
    /// <param name="collectionType">Bound collection type</param>
    /// <returns><see langword="true"/> if all associated creations supply custom comparers</returns>
    private static bool AreInitializerCreationsUsingExplicitEqualityComparers(SemanticModel semanticModel,
                                                                              TypeSyntax typeReference,
                                                                              INamedTypeSymbol collectionType)
    {
        if (typeReference.FirstAncestorOrSelf<VariableDeclarationSyntax>() is { } variableDeclaration
            && variableDeclaration.Type.Span.Contains(typeReference.Span)
            && variableDeclaration.Variables.Count > 0)
        {
            return variableDeclaration.Variables.All(variable => HasExplicitEqualityComparerInitializer(semanticModel,
                                                                                                        variable.Initializer?.Value,
                                                                                                        collectionType));
        }

        if (typeReference.FirstAncestorOrSelf<PropertyDeclarationSyntax>() is { } propertyDeclaration
            && propertyDeclaration.Type.Span.Contains(typeReference.Span))
        {
            return HasExplicitEqualityComparerInitializer(semanticModel, propertyDeclaration.Initializer?.Value, collectionType);
        }

        if (typeReference.FirstAncestorOrSelf<CastExpressionSyntax>() is { } castExpression
            && castExpression.Type.Span.Contains(typeReference.Span))
        {
            return HasExplicitEqualityComparerInitializer(semanticModel, castExpression.Expression, collectionType);
        }

        return false;
    }

    /// <summary>
    /// Determines whether an initial value can only hold collections of the expected type created with a custom
    /// comparer: an explicit or target-typed creation or a collection expression that passes one, also converted by a
    /// cast that is not user-defined, or in every branch of a conditional or arm of a <see langword="switch"/>
    /// expression that produces a value. Parentheses, <c>!</c>, and <see langword="throw"/> branches are judged as
    /// <see cref="ValueTransparencyUtilities"/> defines their transparency
    /// </summary>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="initializer">Initializer expression</param>
    /// <param name="expectedType">Expected collection type</param>
    /// <returns><see langword="true"/> if every creation the initializer can produce receives a custom comparer</returns>
    private static bool HasExplicitEqualityComparerInitializer(SemanticModel semanticModel,
                                                               ExpressionSyntax initializer,
                                                               INamedTypeSymbol expectedType)
    {
        if (initializer == null)
        {
            return false;
        }

        switch (ValueTransparencyUtilities.SkipTransparentWrappers(initializer))
        {
            case CastExpressionSyntax castExpression when semanticModel.GetOperation(castExpression) is IConversionOperation
                                                                                                     {
                                                                                                         Conversion.IsUserDefined: false
                                                                                                     }:
                {
                    return HasExplicitEqualityComparerInitializer(semanticModel, castExpression.Expression, expectedType);
                }

            case ConditionalExpressionSyntax conditional:
                {
                    ExpressionSyntax[] branches;

                    if (semanticModel.GetConstantValue(conditional.Condition) is { HasValue: true, Value: bool conditionValue })
                    {
                        branches = [conditionValue ? conditional.WhenTrue : conditional.WhenFalse];
                    }
                    else
                    {
                        branches = [conditional.WhenTrue, conditional.WhenFalse];
                    }

                    return ValueTransparencyUtilities.DoValueBranchesSatisfy(branches,
                                                                             static branch => branch,
                                                                             branch => HasExplicitEqualityComparerInitializer(semanticModel,
                                                                                                                              branch,
                                                                                                                              expectedType));
                }

            case SwitchExpressionSyntax switchExpression:
                {
                    return ValueTransparencyUtilities.DoValueBranchesSatisfy(switchExpression.Arms.Select(static arm => arm.Expression),
                                                                             static branch => branch,
                                                                             branch => HasExplicitEqualityComparerInitializer(semanticModel,
                                                                                                                              branch,
                                                                                                                              expectedType));
                }

            case ObjectCreationExpressionSyntax { ArgumentList: not null } or ImplicitObjectCreationExpressionSyntax or CollectionExpressionSyntax:
                {
                    return HasExplicitEqualityComparer(semanticModel, initializer, expectedType);
                }

            default:
                {
                    return false;
                }
        }
    }

    /// <summary>
    /// Determines whether a creation of the expected collection type — an explicit or target-typed object creation, or
    /// a collection expression, whose <c>with(…)</c> element holds the arguments of the creation — supplies an explicit
    /// custom equality comparer
    /// </summary>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="creation">Object creation or collection expression, possibly inside transparent wrappers</param>
    /// <param name="expectedType">Expected collection type</param>
    /// <returns><see langword="true"/> if the bound constructor or builder method receives a custom comparer</returns>
    private static bool HasExplicitEqualityComparer(SemanticModel semanticModel, ExpressionSyntax creation, INamedTypeSymbol expectedType)
    {
        switch (ValueTransparencyUtilities.SkipTransparentWrappers(creation))
        {
            case BaseObjectCreationExpressionSyntax objectCreation:
                {
                    return semanticModel.GetTypeInfo(objectCreation).Type is INamedTypeSymbol createdType
                           && SymbolEqualityComparer.Default.Equals(createdType, expectedType)
                           && semanticModel.GetSymbolInfo(objectCreation).Symbol is IMethodSymbol constructor
                           && EqualityComparerArgumentUtilities.HasExplicitEqualityComparerArgument(semanticModel,
                                                                                                    objectCreation.ArgumentList,
                                                                                                    constructor.Parameters);
                }

            case CollectionExpressionSyntax collectionExpression:
                {
                    var withElement = collectionExpression.Elements.OfType<WithElementSyntax>().FirstOrDefault();

                    return withElement != null
                           && GetCollectionExpressionOperation(semanticModel,
                                                               collectionExpression) is { ConstructMethod: { } constructMethod } collectionOperation
                           && SymbolEqualityComparer.Default.Equals(collectionOperation.Type, expectedType)
                           && EqualityComparerArgumentUtilities.HasExplicitEqualityComparerArgument(semanticModel,
                                                                                                    withElement.ArgumentList,
                                                                                                    constructMethod.Parameters);
                }

            default:
                {
                    return false;
                }
        }
    }

    /// <summary>
    /// Gets the operation of a collection expression, which carries the type the expression creates also where the
    /// semantic model reports no type for its syntax, such as the operand of a cast
    /// </summary>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="collectionExpression">Collection expression</param>
    /// <returns>The collection expression operation, or <see langword="null"/> if it cannot be bound</returns>
    private static ICollectionExpressionOperation GetCollectionExpressionOperation(SemanticModel semanticModel,
                                                                                   CollectionExpressionSyntax collectionExpression)
    {
        var operation = semanticModel.GetOperation(collectionExpression);

        while (operation is IConversionOperation conversionOperation)
        {
            operation = conversionOperation.Operand;
        }

        return operation as ICollectionExpressionOperation;
    }

    /// <summary>
    /// Determines whether a target-typed creation or a collection expression is inside a collection-typed variable,
    /// property, or cast initializer whose type reference owns analysis of all initializer branches. Parentheses and
    /// <c>!</c> are passed as <see cref="ValueTransparencyUtilities"/> defines their transparency
    /// </summary>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="creation">Target-typed creation or collection expression</param>
    /// <param name="collectionType">Created collection type</param>
    /// <returns><see langword="true"/> if a target type reference owns analysis of the creation</returns>
    private static bool IsAnalyzedByTargetTypeReference(SemanticModel semanticModel, ExpressionSyntax creation, INamedTypeSymbol collectionType)
    {
        SyntaxNode current = ValueTransparencyUtilities.GetOutermostTransparentWrapper(creation);

        while (current.Parent != null)
        {
            switch (current.Parent)
            {
                case ConditionalExpressionSyntax conditional when conditional.WhenTrue == current
                                                                  || conditional.WhenFalse == current:
                    {
                        current = ValueTransparencyUtilities.GetOutermostTransparentWrapper(conditional);
                    }
                    break;

                case SwitchExpressionArmSyntax switchArm when switchArm.Expression == current:
                    {
                        current = switchArm;
                    }
                    break;

                case SwitchExpressionSyntax switchExpression when current is SwitchExpressionArmSyntax:
                    {
                        current = ValueTransparencyUtilities.GetOutermostTransparentWrapper(switchExpression);
                    }
                    break;

                case CastExpressionSyntax castExpression when castExpression.Expression == current:
                    {
                        return semanticModel.GetTypeInfo(castExpression.Type).Type is INamedTypeSymbol castType
                               && SymbolEqualityComparer.Default.Equals(castType, collectionType);
                    }

                case EqualsValueClauseSyntax equalsValue when equalsValue.Value == current:
                    {
                        var targetType = equalsValue.Parent switch
                                         {
                                             VariableDeclaratorSyntax
                                             {
                                                 Parent: VariableDeclarationSyntax variableDeclaration
                                             } => variableDeclaration.Type,
                                             PropertyDeclarationSyntax propertyDeclaration => propertyDeclaration.Type,
                                             _ => null
                                         };

                        return targetType != null
                               && semanticModel.GetTypeInfo(targetType).Type is INamedTypeSymbol targetTypeSymbol
                               && SymbolEqualityComparer.Default.Equals(targetTypeSymbol, collectionType);
                    }

                default:
                    {
                        return false;
                    }
            }
        }

        return false;
    }

    /// <summary>
    /// Gets the diagnostic location for an explicit object creation
    /// </summary>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="objectCreation">Object creation</param>
    /// <param name="collectionType">Created collection type</param>
    /// <returns>Diagnostic location</returns>
    private static Location GetObjectCreationDiagnosticLocation(SemanticModel semanticModel,
                                                                ObjectCreationExpressionSyntax objectCreation,
                                                                INamedTypeSymbol collectionType)
    {
        foreach (var node in objectCreation.Type.DescendantNodesAndSelf())
        {
            if (node is GenericNameSyntax genericName
                && semanticModel.GetSymbolInfo(genericName).Symbol is INamedTypeSymbol typeSymbol
                && SymbolEqualityComparer.Default.Equals(typeSymbol, collectionType))
            {
                return genericName.TypeArgumentList.Arguments.Count > 0
                           ? genericName.TypeArgumentList.Arguments[0].GetLocation()
                           : genericName.GetLocation();
            }
        }

        return objectCreation.Type.GetLocation();
    }

    /// <summary>
    /// Analyzing all <see cref="SyntaxKind.GenericName"/> occurrences
    /// </summary>
    /// <param name="context">Context</param>
    private void OnGenericName(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is not GenericNameSyntax genericName)
        {
            return;
        }

        if (context.SemanticModel.GetSymbolInfo(genericName, context.CancellationToken).Symbol is not INamedTypeSymbol namedTypeSymbol)
        {
            return;
        }

        if (IsRelevantCollectionType(context.Compilation, namedTypeSymbol) == false)
        {
            return;
        }

        if (genericName.FirstAncestorOrSelf<UsingDirectiveSyntax>() is { Alias: not null })
        {
            return;
        }

        if (IsExplicitlyConstructedType(context.SemanticModel, genericName, namedTypeSymbol))
        {
            return;
        }

        if (AreInitializerCreationsUsingExplicitEqualityComparers(context.SemanticModel, genericName, namedTypeSymbol))
        {
            return;
        }

        if (ShouldReportDiagnostic(context.Compilation, namedTypeSymbol))
        {
            var location = genericName.TypeArgumentList.Arguments.Count > 0
                               ? genericName.TypeArgumentList.Arguments[0].GetLocation()
                               : genericName.GetLocation();

            context.ReportDiagnostic(CreateDiagnostic(location));
        }
    }

    /// <summary>
    /// Analyzing collection type references made through aliases
    /// </summary>
    /// <param name="context">Context</param>
    private void OnIdentifierName(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is not IdentifierNameSyntax identifierName
            || identifierName.FirstAncestorOrSelf<UsingDirectiveSyntax>() != null
            || context.SemanticModel.GetAliasInfo(identifierName, context.CancellationToken)?.Target is not ITypeSymbol aliasedType)
        {
            return;
        }

        AnalyzeAliasedTypeReference(context, identifierName, aliasedType);
    }

    /// <summary>
    /// Analyzes every collection type represented by an alias use, including collections nested inside another
    /// generic type or array
    /// </summary>
    /// <param name="context">Context</param>
    /// <param name="identifierName">Alias use</param>
    /// <param name="aliasedType">Type represented by the alias</param>
    private void AnalyzeAliasedTypeReference(SyntaxNodeAnalysisContext context, IdentifierNameSyntax identifierName, ITypeSymbol aliasedType)
    {
        if (aliasedType is IArrayTypeSymbol arrayType)
        {
            AnalyzeAliasedTypeReference(context, identifierName, arrayType.ElementType);

            return;
        }

        if (aliasedType is IPointerTypeSymbol pointerType)
        {
            AnalyzeAliasedTypeReference(context, identifierName, pointerType.PointedAtType);

            return;
        }

        if (aliasedType is not INamedTypeSymbol namedType)
        {
            return;
        }

        if (IsRelevantCollectionType(context.Compilation, namedType)
            && IsExplicitlyConstructedType(context.SemanticModel, identifierName, namedType) == false
            && AreInitializerCreationsUsingExplicitEqualityComparers(context.SemanticModel, identifierName, namedType) == false
            && ShouldReportDiagnostic(context.Compilation, namedType))
        {
            context.ReportDiagnostic(CreateDiagnostic(identifierName.GetLocation()));
        }

        foreach (var typeArgument in namedType.TypeArguments)
        {
            AnalyzeAliasedTypeReference(context, identifierName, typeArgument);
        }
    }

    /// <summary>
    /// Analyzing explicit object creations, including types referenced through aliases
    /// </summary>
    /// <param name="context">Context</param>
    private void OnObjectCreation(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is not ObjectCreationExpressionSyntax objectCreation
            || context.SemanticModel.GetTypeInfo(objectCreation, context.CancellationToken).Type is not INamedTypeSymbol collectionType
            || IsRelevantCollectionType(context.Compilation, collectionType) == false
            || ShouldReportDiagnostic(context.Compilation, collectionType) == false)
        {
            return;
        }

        if (objectCreation.ArgumentList != null
            && HasExplicitEqualityComparer(context.SemanticModel, objectCreation, collectionType))
        {
            return;
        }

        context.ReportDiagnostic(CreateDiagnostic(GetObjectCreationDiagnosticLocation(context.SemanticModel, objectCreation, collectionType)));
    }

    /// <summary>
    /// Analyzing target-typed <c>new(...)</c> expressions whose target type is a checked collection type
    /// </summary>
    /// <param name="context">Context</param>
    private void OnImplicitObjectCreation(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is not ImplicitObjectCreationExpressionSyntax objectCreation
            || context.SemanticModel.GetTypeInfo(objectCreation, context.CancellationToken).Type is not INamedTypeSymbol collectionType
            || IsRelevantCollectionType(context.Compilation, collectionType) == false
            || ShouldReportDiagnostic(context.Compilation, collectionType) == false
            || IsAnalyzedByTargetTypeReference(context.SemanticModel, objectCreation, collectionType)
            || HasExplicitEqualityComparer(context.SemanticModel, objectCreation, collectionType))
        {
            return;
        }

        context.ReportDiagnostic(CreateDiagnostic(objectCreation.NewKeyword.GetLocation()));
    }

    /// <summary>
    /// Analyzing collection expressions that create a checked collection type, which name no type argument, like
    /// target-typed object creations
    /// </summary>
    /// <param name="context">Context</param>
    private void OnCollectionExpression(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is not CollectionExpressionSyntax collectionExpression
            || GetCollectionExpressionOperation(context.SemanticModel, collectionExpression)?.Type is not INamedTypeSymbol collectionType
            || IsRelevantCollectionType(context.Compilation, collectionType) == false
            || ShouldReportDiagnostic(context.Compilation, collectionType) == false
            || IsAnalyzedByTargetTypeReference(context.SemanticModel, collectionExpression, collectionType)
            || HasExplicitEqualityComparer(context.SemanticModel, collectionExpression, collectionType))
        {
            return;
        }

        context.ReportDiagnostic(CreateDiagnostic(collectionExpression.OpenBracketToken.GetLocation()));
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        context.RegisterSyntaxNodeAction(OnGenericName, SyntaxKind.GenericName);
        context.RegisterSyntaxNodeAction(OnIdentifierName, SyntaxKind.IdentifierName);
        context.RegisterSyntaxNodeAction(OnObjectCreation, SyntaxKind.ObjectCreationExpression);
        context.RegisterSyntaxNodeAction(OnImplicitObjectCreation, SyntaxKind.ImplicitObjectCreationExpression);
        context.RegisterSyntaxNodeAction(OnCollectionExpression, SyntaxKind.CollectionExpression);
    }

    #endregion // DiagnosticAnalyzer
}