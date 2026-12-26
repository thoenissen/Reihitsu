using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.UsingDirectives;

/// <summary>
/// Full-pipeline tests for the line break the using phase writes between a comment that spans several lines and the code it puts
/// behind the comment (FMT-UNSUP-005): the directive behind a last directive that moves up, and the code behind the block where
/// another directive becomes the last. The inputs are formatted under LF and CRLF line endings, and a second run neither refuses nor
/// changes the output
/// </summary>
[TestClass]
public class UsingDirectiveCommentClosingLineTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies the specification example: a last directive whose comment ends the file without a final line break moves up, and the
    /// next directive starts the line below the comment, as in the same file with a final line break
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-005")]
    [Requirement("FMT-UNSUP-005")]
    public void SpecExampleDirectiveBehindAMovedUpLastDirectiveStartsTheLineBelowTheComment()
    {
        const string input = """
                             using System.Linq;
                             using System; /* core
                                              types */
                             """;
        const string expected = """
                                using System; /* core
                                                 types */
                                using System.Linq;
                                """;

        AssertRuleResult(input, expected);
        AssertRuleResult($"{input}\n", expected);
    }

    /// <summary>
    /// Verifies the same for every kind of comment behind the last directive; behind a comment on one line and behind a line comment
    /// the next directive starts its line as well
    /// </summary>
    /// <param name="comments">The comments behind the last directive</param>
    [TestMethod]
    [Requirement("FMT-USING-005")]
    [Requirement("FMT-UNSUP-005")]
    [DataRow("/* a\n   b */", DisplayName = "Comment")]
    [DataRow("/** a\n   b */", DisplayName = "Documentation comment")]
    [DataRow("/* w */ /* a\n   b */", DisplayName = "Comment on one line in front of it")]
    [DataRow("/* a\n   b */ /* c */", DisplayName = "Comment on one line behind it")]
    [DataRow("/* a\n   b */ // c", DisplayName = "Line comment behind it")]
    [DataRow("/* a */", DisplayName = "Comment on one line")]
    public void DirectiveBehindAMovedUpLastDirectiveStartsTheLineBelowTheComments(string comments)
    {
        AssertRuleResult($"using System.Linq;\nusing System; {comments}", $"using System; {comments}\nusing System.Linq;");
    }

    /// <summary>
    /// Verifies the same for <c>global using</c> directives and in a file-scoped namespace
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The formatted text</param>
    [TestMethod]
    [Requirement("FMT-USING-005")]
    [Requirement("FMT-UNSUP-005")]
    [DataRow("global using System.Linq;\nglobal using System; /* a\n   b */", "global using System; /* a\n   b */\nglobal using System.Linq;", DisplayName = "Global using directives")]
    [DataRow("namespace N;\n\nusing System.Linq;\nusing System; /* a\n   b */", "namespace N;\n\nusing System; /* a\n   b */\nusing System.Linq;", DisplayName = "File-scoped namespace")]
    public void DirectiveBehindAMovedUpLastDirectiveOfAnotherBlockStartsTheLineBelowTheComment(string input, string expected)
    {
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the code behind the block, on the line of the original last directive, starts below the comment of the directive
    /// that becomes the last, whatever that code is
    /// </summary>
    /// <param name="behind">The code behind the block</param>
    [TestMethod]
    [Requirement("FMT-USING-007")]
    [Requirement("FMT-UNSUP-005")]
    [DataRow("class C\n{\n    int x;\n}", DisplayName = "Type")]
    [DataRow("namespace N;", DisplayName = "File-scoped namespace")]
    [DataRow("[assembly: CLSCompliant(true)]", DisplayName = "Attribute list")]
    public void CodeBehindTheBlockStartsBelowTheCommentOfTheNewLastDirective(string behind)
    {
        AssertRuleResult($"using System.Linq; /* queries\n                      only */\nusing System; {behind}",
                         $"using System;\nusing System.Linq; /* queries\n                      only */\n\n{behind}");
    }

    /// <summary>
    /// Verifies the same for every kind of comment behind the directive that becomes the last; behind a comment on one line and behind
    /// a line comment the namespace starts its line as well
    /// </summary>
    /// <param name="comments">The comments behind the directive that becomes the last</param>
    [TestMethod]
    [Requirement("FMT-USING-007")]
    [Requirement("FMT-UNSUP-005")]
    [DataRow("/* a\n   b */", DisplayName = "Comment")]
    [DataRow("/** a\n   b */", DisplayName = "Documentation comment")]
    [DataRow("/* w */ /* a\n   b */", DisplayName = "Comment on one line in front of it")]
    [DataRow("/* a\n   b */ /* c */", DisplayName = "Comment on one line behind it")]
    [DataRow("/* a\n   b */ // c", DisplayName = "Line comment behind it")]
    [DataRow("/* a */", DisplayName = "Comment on one line")]
    public void NamespaceBehindTheBlockStartsBelowTheCommentsOfTheNewLastDirective(string comments)
    {
        AssertRuleResult($"using System.Linq; {comments}\nusing System; namespace N;",
                         $"using System;\nusing System.Linq; {comments}\n\nnamespace N;");
    }

    /// <summary>
    /// Verifies the same for the block of a namespace with a body
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-007")]
    [Requirement("FMT-UNSUP-005")]
    public void TypeBehindTheBlockOfANamespaceStartsBelowTheCommentOfTheNewLastDirective()
    {
        const string input = """
                             namespace N
                             {
                                 using System.Linq; /* a
                                    b */
                                 using System; class C;
                             }
                             """;
        const string expected = """
                                namespace N
                                {
                                    using System;
                                    using System.Linq; /* a
                                       b */

                                    class C;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    #endregion // Methods
}