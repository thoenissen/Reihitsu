using System.Threading;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Reihitsu.Core.Test;

/// <summary>
/// Contains unit tests for <see cref="DocumentingCommentUtilities"/>
/// </summary>
[TestClass]
public class DocumentingCommentUtilitiesTests
{
    #region Tests

    /// <summary>
    /// Verifies that a comment that the compiler reads as a documentation comment while it parses them is one, and that the
    /// verdict is the same when the compiler does not parse them
    /// </summary>
    /// <param name="comment">Comment</param>
    /// <param name="expected">Whether the comment is a documentation comment</param>
    [TestMethod]
    [Requirement("SHARED-COMMENT-001")]
    [DataRow("/** x */", true)]
    [DataRow("/**x*/", true)]
    [DataRow("/** x **/", true)]
    [DataRow("/**\n x */", true)]
    [DataRow("/// x", true)]
    public void IsDocumentationCommentReturnsTrueForDocumentationCommentsInEveryDocumentationMode(string comment, bool expected)
    {
        AssertVerdictFollowsTheCompiler(comment, expected);
    }

    /// <summary>
    /// Verifies that a comment that the compiler does not read as a documentation comment while it parses them is none, and
    /// that the verdict is the same when the compiler does not parse them
    /// </summary>
    /// <param name="comment">Comment</param>
    /// <param name="expected">Whether the comment is a documentation comment</param>
    [TestMethod]
    [Requirement("SHARED-COMMENT-001")]
    [DataRow("/**/", false)]
    [DataRow("/***/", false)]
    [DataRow("/****/", false)]
    [DataRow("/*** x ***/", false)]
    [DataRow("/*** x */", false)]
    [DataRow("/***\n x ***/", false)]
    [DataRow("/* x */", false)]
    [DataRow("//// x", false)]
    public void IsDocumentationCommentReturnsFalseForOtherCommentsInEveryDocumentationMode(string comment, bool expected)
    {
        AssertVerdictFollowsTheCompiler(comment, expected);
    }

    /// <summary>
    /// Asserts the verdict on a comment in every documentation mode, and that it is the compiler's where the compiler parses
    /// documentation comments
    /// </summary>
    /// <param name="comment">Comment</param>
    /// <param name="expected">Whether the comment is a documentation comment</param>
    private static void AssertVerdictFollowsTheCompiler(string comment, bool expected)
    {
        foreach (var documentationMode in new[] { DocumentationMode.Parse, DocumentationMode.Diagnose, DocumentationMode.None })
        {
            var tree = CSharpSyntaxTree.ParseText($"{comment}\nclass C;",
                                                  new CSharpParseOptions(documentationMode: documentationMode),
                                                  cancellationToken: CancellationToken.None);
            var trivia = tree.GetRoot(CancellationToken.None).GetFirstToken().LeadingTrivia[0];

            if (documentationMode != DocumentationMode.None)
            {
                Assert.AreEqual(expected, trivia.HasStructure, "The expected verdict must be the compiler's.");
            }

            Assert.AreEqual(expected, DocumentingCommentUtilities.IsDocumentationComment(trivia), $"Documentation mode {documentationMode}.");
        }
    }

    #endregion // Tests
}