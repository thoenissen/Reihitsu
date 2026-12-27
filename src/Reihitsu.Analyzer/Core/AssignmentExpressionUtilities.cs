using System.Collections.Immutable;

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Reihitsu.Analyzer.Core;

/// <summary>
/// The one owner of which syntax kinds are assignment expressions
/// </summary>
internal static class AssignmentExpressionUtilities
{
    #region Properties

    /// <summary>
    /// Every <see cref="SyntaxKind"/> that produces an <see cref="AssignmentExpressionSyntax"/>, for every rule that
    /// registers for all assignment expressions. This is the closed set
    /// <see cref="SyntaxFacts.IsAssignmentExpression(SyntaxKind)"/> defines; the test suite asserts that the list is
    /// exhaustive
    /// </summary>
    internal static ImmutableArray<SyntaxKind> AssignmentExpressionKinds { get; } = [
                                                                                        SyntaxKind.SimpleAssignmentExpression,
                                                                                        SyntaxKind.AddAssignmentExpression,
                                                                                        SyntaxKind.SubtractAssignmentExpression,
                                                                                        SyntaxKind.MultiplyAssignmentExpression,
                                                                                        SyntaxKind.DivideAssignmentExpression,
                                                                                        SyntaxKind.ModuloAssignmentExpression,
                                                                                        SyntaxKind.AndAssignmentExpression,
                                                                                        SyntaxKind.ExclusiveOrAssignmentExpression,
                                                                                        SyntaxKind.OrAssignmentExpression,
                                                                                        SyntaxKind.LeftShiftAssignmentExpression,
                                                                                        SyntaxKind.RightShiftAssignmentExpression,
                                                                                        SyntaxKind.UnsignedRightShiftAssignmentExpression,
                                                                                        SyntaxKind.CoalesceAssignmentExpression
                                                                                    ];

    #endregion // Properties
}