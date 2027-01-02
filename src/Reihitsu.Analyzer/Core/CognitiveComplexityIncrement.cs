using Microsoft.CodeAnalysis;

namespace Reihitsu.Analyzer.Core;

/// <summary>
/// One increment of a cognitive complexity (RH2009-003)
/// </summary>
internal sealed class CognitiveComplexityIncrement
{
    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="token">Token the increment is for</param>
    /// <param name="nestingLevel">Nesting level that the increment adds to its 1, or 0 for an increment without nesting points</param>
    internal CognitiveComplexityIncrement(SyntaxToken token, int nestingLevel)
    {
        Token = token;
        NestingLevel = nestingLevel;
    }

    #endregion // Constructor

    #region Properties

    /// <summary>
    /// Token the increment is for: the keyword of a statement, a <c>switch</c> expression, or a <c>catch</c> or <c>else</c>
    /// clause, the <c>?</c> of a conditional expression, the operator that starts a sequence, or the name of the called
    /// method for recursion
    /// </summary>
    internal SyntaxToken Token { get; }

    /// <summary>
    /// Nesting level that the increment adds to its 1, or 0 for an increment without nesting points
    /// </summary>
    internal int NestingLevel { get; }

    /// <summary>
    /// Points the increment adds to the cognitive complexity
    /// </summary>
    internal int Points => 1 + NestingLevel;

    #endregion // Properties
}