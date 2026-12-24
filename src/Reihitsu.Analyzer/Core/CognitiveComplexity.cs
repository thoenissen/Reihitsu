using System.Collections.Generic;

namespace Reihitsu.Analyzer.Core;

/// <summary>
/// The cognitive complexity of a judged body, computed by <see cref="CognitiveComplexityWalker"/>
/// </summary>
internal sealed class CognitiveComplexity
{
    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="increments">Increments, in no particular order</param>
    /// <param name="hasNestedStructure">Whether a structure with a nesting increment lies in the nested part of a nesting construct other than a lambda expression or an anonymous method (RH2009-004)</param>
    internal CognitiveComplexity(IReadOnlyList<CognitiveComplexityIncrement> increments, bool hasNestedStructure)
    {
        Increments = increments;
        HasNestedStructure = hasNestedStructure;
        Total = increments.Sum(increment => increment.Points);
    }

    #endregion // Constructor

    #region Properties

    /// <summary>
    /// Increments, in no particular order
    /// </summary>
    internal IReadOnlyList<CognitiveComplexityIncrement> Increments { get; }

    /// <summary>
    /// Whether a structure with a nesting increment lies in the nested part of a nesting construct other than a lambda
    /// expression or an anonymous method (RH2009-004)
    /// </summary>
    internal bool HasNestedStructure { get; }

    /// <summary>
    /// Sum of the increments
    /// </summary>
    internal int Total { get; }

    #endregion // Properties
}