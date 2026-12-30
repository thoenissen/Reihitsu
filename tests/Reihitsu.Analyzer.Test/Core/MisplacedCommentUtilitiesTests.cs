using System.Linq;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.CodeFixes.Core;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Core;

/// <summary>
/// Unit tests for <see cref="MisplacedCommentUtilities"/>
/// </summary>
[TestClass]
public class MisplacedCommentUtilitiesTests
{
    #region Tests

    /// <summary>
    /// Verifies that the list of the comment-placement rules holds every concrete rule derived from
    /// <see cref="CommentPositionAnalyzerBase"/> exactly once and nothing else, so no such rule is ignored when a fix is offered
    /// </summary>
    [TestMethod]
    [Requirement("SHARED-FIX-019")]
    public void CommentPositionRulesHoldEveryCommentPlacementRuleOnce()
    {
        var shippedRules = typeof(CommentPositionAnalyzerBase).Assembly
                                                              .GetTypes()
                                                              .Where(type => type.IsAbstract is false
                                                                             && typeof(CommentPositionAnalyzerBase).IsAssignableFrom(type))
                                                              .ToArray();
        var listedRules = MisplacedCommentUtilities.CommentPositionRules
                                                   .Select(rule => rule.GetType())
                                                   .ToArray();
        var missingRules = shippedRules.Except(listedRules).Select(type => type.Name);
        var unknownRules = listedRules.Except(shippedRules).Select(type => type.Name);
        var repeatedRules = listedRules.GroupBy(type => type)
                                       .Where(group => group.Count() > 1)
                                       .Select(group => group.Key.Name);

        Assert.AreEqual(string.Empty, string.Join(", ", missingRules), "Comment-placement rules missing from the list.");
        Assert.AreEqual(string.Empty,
                        string.Join(", ", unknownRules),
                        "Listed rules that the analyzer assembly does not ship as comment-placement rules.");
        Assert.AreEqual(string.Empty, string.Join(", ", repeatedRules), "Comment-placement rules listed more than once.");
    }

    #endregion // Tests
}