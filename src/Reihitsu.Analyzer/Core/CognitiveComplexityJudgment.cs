using Microsoft.CodeAnalysis;

namespace Reihitsu.Analyzer.Core;

/// <summary>
/// What RH2009 decides about one member it judges, reported or not
/// </summary>
internal sealed class CognitiveComplexityJudgment
{
    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="nameToken">Token that names the member</param>
    /// <param name="body">Block body, the expression of an expression body, or the value of an initializer</param>
    /// <param name="member">The judged method or local function, or <see langword="null"/> for a member that cannot be invoked</param>
    /// <param name="semanticModel">Semantic model the member was judged with</param>
    /// <param name="complexity">Cognitive complexity of the body</param>
    /// <param name="limit">Limit that applies</param>
    internal CognitiveComplexityJudgment(SyntaxToken nameToken,
                                         SyntaxNode body,
                                         IMethodSymbol member,
                                         SemanticModel semanticModel,
                                         CognitiveComplexity complexity,
                                         int limit)
    {
        NameToken = nameToken;
        Body = body;
        Member = member;
        SemanticModel = semanticModel;
        Complexity = complexity;
        Limit = limit;
    }

    #endregion // Constructor

    #region Properties

    /// <summary>
    /// Token that names the member, where RH2009 locates its diagnostic (RH2009-006)
    /// </summary>
    internal SyntaxToken NameToken { get; }

    /// <summary>
    /// Block body, the expression of an expression body, or the value of an initializer
    /// </summary>
    internal SyntaxNode Body { get; }

    /// <summary>
    /// The judged method or local function, whose invocations count as recursion, or <see langword="null"/> for a member
    /// that cannot be invoked
    /// </summary>
    internal IMethodSymbol Member { get; }

    /// <summary>
    /// Semantic model the member was judged with, whose symbols <see cref="Member"/> belongs to
    /// </summary>
    internal SemanticModel SemanticModel { get; }

    /// <summary>
    /// Cognitive complexity of the body
    /// </summary>
    internal CognitiveComplexity Complexity { get; }

    /// <summary>
    /// Limit that applies
    /// </summary>
    internal int Limit { get; }

    /// <summary>
    /// Whether the cognitive complexity exceeds the limit
    /// </summary>
    internal bool ExceedsLimit => ConfiguredLimitUtilities.ExceedsLimit(Complexity.Total, Limit);

    /// <summary>
    /// Whether RH2009 reports the member: its cognitive complexity exceeds the limit, and a structure is nested in another
    /// one (RH2009-004)
    /// </summary>
    internal bool IsReported => Complexity.HasNestedStructure && ExceedsLimit;

    #endregion // Properties
}