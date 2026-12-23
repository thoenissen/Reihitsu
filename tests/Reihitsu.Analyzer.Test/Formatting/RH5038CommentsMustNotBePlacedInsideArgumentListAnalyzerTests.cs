using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer"/>
/// </summary>
[TestClass]
public class RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzerTests : AnalyzerTestsBase<RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that a comment before the first argument is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5038-001")]
    [Requirement("SHARED-COMMENT-004")]
    [Requirement("SHARED-COMMENT-005")]
    public async Task VerifyCommentBeforeFirstArgumentIsReported()
    {
        const string testData = """
                                using System;

                                internal class TestClass
                                {
                                    void Method(bool a, bool b, int[] items, object o)
                                    {
                                        var result = Math.Max(
                                            {|#0:// first value|}
                                            1,
                                            2);
                                        _ = result;
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData, Diagnostics(RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a comment inside an attribute argument list is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5038-001")]
    public async Task VerifyCommentInAttributeArgumentListIsReported()
    {
        const string testData = """
                                using System;

                                internal class TestClass
                                {
                                    [Obsolete(
                                        {|#0:// reason|}
                                        "Use V2")]
                                    public void Method()
                                    {
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a comment inside an object creation argument list is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5038-001")]
    public async Task VerifyCommentInObjectCreationArgumentListIsReported()
    {
        const string testData = """
                                using System.Collections.Generic;

                                internal class TestClass
                                {
                                    void Method(bool a, bool b, int[] items, object o)
                                    {
                                        var list = new List<int>(
                                            {|#0:// capacity|}
                                            4);
                                        _ = list;
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData, Diagnostics(RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a comment inside an element access is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5038-001")]
    public async Task VerifyCommentInElementAccessIsReported()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(bool a, bool b, int[] items, object o)
                                    {
                                        _ = items[
                                            {|#0:// first|}
                                            0];
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData, Diagnostics(RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a comment before the closing parenthesis is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5038-001")]
    [Requirement("SHARED-COMMENT-004")]
    [Requirement("SHARED-COMMENT-005")]
    public async Task VerifyCommentBeforeClosingParenthesisIsReported()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(bool a, bool b, int[] items, object o)
                                    {
                                        Run(1
                                            {|#0:// last|}
                                            );
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData, Diagnostics(RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a comment sharing the line with an argument is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5038-001")]
    [Requirement("SHARED-COMMENT-003")]
    public async Task VerifySameLineCommentAfterCommaIsReported()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(bool a, bool b, int[] items, object o)
                                    {
                                        Run(1, {|#0:// first|}
                                            2);
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData, Diagnostics(RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a comment inside the expression body of a lambda argument is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-006")]
    public async Task VerifyCommentInLambdaExpressionBodyIsReported()
    {
        const string testData = """
                                using System;

                                internal class TestClass
                                {
                                    void Method(bool a, bool b, int[] items, object o)
                                    {
                                        Run((Func<int, int>)(value =>
                                            {|#0:// projection|}
                                            value));
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData, Diagnostics(RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a comment inside nested argument lists is reported once
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5038-001")]
    [Requirement("SHARED-COMMENT-006")]
    public async Task VerifyCommentInNestedArgumentListIsReportedOnce()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(bool a, bool b, int[] items, object o)
                                    {
                                        Run(Run(
                                            {|#0:// inner|}
                                            1));
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData, Diagnostics(RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a comment after a binary operator inside an argument list is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-008")]
    public async Task VerifyCommentAfterBinaryOperatorIsReported()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(bool a, bool b, int[] items, object o)
                                    {
                                        Run(a &&
                                            {|#0:// why b|}
                                            b);
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData, Diagnostics(RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a comment before the first call of a chain inside an argument list is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-009")]
    public async Task VerifyCommentBeforeFirstChainCallIsReported()
    {
        const string testData = """
                                using System.Linq;

                                internal class TestClass
                                {
                                    void Method(bool a, bool b, int[] items, object o)
                                    {
                                        Run(items
                                            {|#0:// only positive|}
                                            .Where(value => value > 0)
                                            .ToList());
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData, Diagnostics(RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a comment before a later member access that is not a call is not reported, since a link stands in front of it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-009")]
    public async Task VerifyNoDiagnosticForCommentBeforeLaterMemberAccessThatIsNotCalled()
    {
        const string testData = """
                                using System.Linq;

                                internal class TestClass
                                {
                                    void Method(bool a, bool b, int[] items, object o)
                                    {
                                        Run(items.Where(value => value > 0).ToList()
                                            // size
                                            .Count);
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a comment before an element access in a chain is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-009")]
    public async Task VerifyCommentBeforeElementAccessInChainIsReported()
    {
        const string testData = """
                                using System.Linq;

                                internal class TestClass
                                {
                                    void Method(bool a, bool b, int[] items, object o)
                                    {
                                        Run(items.Where(value => value > 0).ToArray()
                                            {|#0:// first|}
                                            [0]);
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData, Diagnostics(RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a comment between a null-forgiving operator and the following call is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-009")]
    public async Task VerifyCommentBetweenNullForgivingOperatorAndCallIsReported()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(bool a, bool b, int[] items, object o)
                                    {
                                        Run(o.ToString()!
                                            {|#0:// text|}
                                            .Trim());
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData, Diagnostics(RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a comment before a binary operator inside an argument list is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-007")]
    [Requirement("SHARED-COMMENT-008")]
    public async Task VerifyNoDiagnosticForCommentBeforeBinaryOperator()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(bool a, bool b, int[] items, object o)
                                    {
                                        Run(a
                                            // why b
                                            && b);
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a comment before a null-coalescing operator inside an argument list is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-007")]
    [Requirement("SHARED-COMMENT-008")]
    public async Task VerifyNoDiagnosticForCommentBeforeCoalesceOperator()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(bool a, bool b, int[] items, object o)
                                    {
                                        Run(o
                                            // fallback
                                            ?? items);
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a comment before a later call of a chain inside an argument list is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-009")]
    public async Task VerifyNoDiagnosticForCommentBeforeLaterChainCall()
    {
        const string testData = """
                                using System.Linq;

                                internal class TestClass
                                {
                                    void Method(bool a, bool b, int[] items, object o)
                                    {
                                        Run(items.Where(value => value > 0)

                                                     // materialize
                                                     .ToList());
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a comment before a later conditional call of a chain inside an argument list is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-009")]
    public async Task VerifyNoDiagnosticForCommentBeforeLaterConditionalChainCall()
    {
        const string testData = """
                                using System.Linq;

                                internal class TestClass
                                {
                                    void Method(bool a, bool b, int[] items, object o)
                                    {
                                        Run(items?.Where(value => value > 0)

                                                      // materialize
                                                      ?.ToList());
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a comment before a call that follows an element access in a chain is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-009")]
    public async Task VerifyNoDiagnosticForCommentBeforeCallAfterElementAccess()
    {
        const string testData = """
                                using System.Linq;

                                internal class TestClass
                                {
                                    void Method(bool a, bool b, int[] items, object o)
                                    {
                                        Run(items.Where(value => value > 0).ToArray()[0]

                                                     // text
                                                     .ToString());
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a comment before a null-forgiving call of a chain is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-009")]
    public async Task VerifyNoDiagnosticForCommentBeforeNullForgivingCall()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(bool a, bool b, int[] items, object o)
                                    {
                                        Run(o.ToString()

                                              // text
                                              !.Trim());
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a comment between the invoked method and its argument list is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-004")]
    public async Task VerifyNoDiagnosticForCommentBeforeOpeningParenthesis()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(bool a, bool b, int[] items, object o)
                                    {
                                        Run
                                            // arguments
                                            (1);
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a comment before a statement inside a lambda block passed as an argument is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-006")]
    public async Task VerifyNoDiagnosticForStatementInLambdaBlock()
    {
        const string testData = """
                                using System;

                                internal class TestClass
                                {
                                    void Method(bool a, bool b, int[] items, object o)
                                    {
                                        Run((Func<int>)(() =>
                                        {
                                            // explanation
                                            return 1;
                                        }));
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a comment before an initializer element inside an argument list is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-006")]
    public async Task VerifyNoDiagnosticForInitializerElement()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(bool a, bool b, int[] items, object o)
                                    {
                                        Run(new[]
                                            {
                                                // first
                                                1,
                                                2
                                            });
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a comment before a collection expression element inside an argument list is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-006")]
    public async Task VerifyNoDiagnosticForCollectionExpressionElement()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(bool a, bool b, int[] items, object o)
                                    {
                                        Run((int[])[
                                                // first
                                                1,
                                                2
                                            ]);
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a comment before an anonymous object member inside an argument list is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-006")]
    public async Task VerifyNoDiagnosticForAnonymousObjectMember()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(bool a, bool b, int[] items, object o)
                                    {
                                        Run(new
                                            {
                                                // first
                                                First = 1
                                            });
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a comment before a switch expression arm inside an argument list is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-006")]
    public async Task VerifyNoDiagnosticForSwitchExpressionArm()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(bool a, bool b, int[] items, object o)
                                    {
                                        Run(o switch
                                            {
                                                // text
                                                string => 1,
                                                _ => 2
                                            });
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a comment before a query clause inside an argument list is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-006")]
    public async Task VerifyNoDiagnosticForQueryClause()
    {
        const string testData = """
                                using System.Linq;

                                internal class TestClass
                                {
                                    void Method(bool a, bool b, int[] items, object o)
                                    {
                                        Run(from item in items
                                            // only positive
                                            where item > 0
                                            select item);
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a comment inside an interpolation hole inside an argument list is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-006")]
    public async Task VerifyNoDiagnosticForInterpolationHole()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(bool a, bool b, int[] items, object o)
                                    {
                                        Run($"{a /* flag */}");
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a comment in disabled code inside an argument list is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyNoDiagnosticForCommentInDisabledCode()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(bool a, bool b, int[] items, object o)
                                    {
                                        Run(1,
                                        #if UNDEFINED_SYMBOL
                                            // second
                                        #endif
                                            2);
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a comment in active conditional code inside an argument list is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5038-001")]
    public async Task VerifyCommentInActiveConditionalCodeIsReported()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(bool a, bool b, int[] items, object o)
                                    {
                                        Run(1,
                                        #if !UNDEFINED_SYMBOL
                                            {|#0:// second|}
                                        #endif
                                            2);
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData, Diagnostics(RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a comment inside a property pattern inside an argument list is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-006")]
    public async Task VerifyNoDiagnosticForPropertyPatternMember()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(bool a, bool b, int[] items, object o)
                                    {
                                        Run(o is string
                                            {
                                                // single character
                                                Length: 1
                                            });
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a comment inside a positional pattern inside an argument list is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-006")]
    public async Task VerifyNoDiagnosticForPositionalPatternElement()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(bool a, bool b, int[] items, object o)
                                    {
                                        Run(o is (
                                            // first
                                            1, 2));
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a comment inside a list pattern inside an argument list is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-006")]
    public async Task VerifyNoDiagnosticForListPatternElement()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(bool a, bool b, int[] items, object o)
                                    {
                                        Run(items is [
                                            // first
                                            1, 2]);
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a comment inside a parenthesized pattern inside an argument list is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-006")]
    public async Task VerifyNoDiagnosticForParenthesizedPatternElement()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(bool a, bool b, int[] items, object o)
                                    {
                                        Run(o is not (int or
                                            // wide
                                            long));
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a comment between the arrow and the block of a lambda inside an argument list is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-006")]
    public async Task VerifyCommentBeforeLambdaBlockIsReported()
    {
        const string testData = """
                                using System;

                                internal class TestClass
                                {
                                    void Method(bool a, bool b, int[] items, object o)
                                    {
                                        Run((Action)(() =>
                                            {|#0:// body|}
                                            {
                                            }));
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData, Diagnostics(RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a comment before the switch keyword of a switch expression inside an argument list is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-006")]
    public async Task VerifyCommentBeforeSwitchKeywordIsReported()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(bool a, bool b, int[] items, object o)
                                    {
                                        Run(o
                                            {|#0:// classify|}
                                            switch
                                            {
                                                _ => 1
                                            });
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData, Diagnostics(RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a comment before an argument that starts a switch expression is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-005")]
    public async Task VerifyCommentBeforeArgumentStartingWithSwitchExpressionIsReported()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(bool a, bool b, int[] items, object o)
                                    {
                                        Run(1,
                                            {|#0:// classify|}
                                            o switch
                                            {
                                                _ => 1
                                            });
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData, Diagnostics(RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a comment between new and the braces of an anonymous object inside an argument list is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-006")]
    public async Task VerifyCommentBetweenNewAndAnonymousObjectBracesIsReported()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(bool a, bool b, int[] items, object o)
                                    {
                                        Run(new
                                            {|#0:// values|}
                                            {
                                                First = 1
                                            });
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData, Diagnostics(RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a comment before an argument that creates an anonymous object is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-005")]
    public async Task VerifyCommentBeforeArgumentStartingWithAnonymousObjectIsReported()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(bool a, bool b, int[] items, object o)
                                    {
                                        Run(
                                            {|#0:// values|}
                                            new { First = 1 });
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData, Diagnostics(RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a comment before a collection initializer inside an argument list is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-006")]
    public async Task VerifyCommentBeforeCollectionInitializerIsReported()
    {
        const string testData = """
                                using System.Collections.Generic;

                                internal class TestClass
                                {
                                    void Method(bool a, bool b, int[] items, object o)
                                    {
                                        Run(new List<int>()
                                            {|#0:// values|}
                                            {
                                                1
                                            });
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData, Diagnostics(RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a comment before the braces of a property pattern inside an argument list is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-006")]
    public async Task VerifyCommentBeforeRecursivePatternBracesIsReported()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(bool a, bool b, int[] items, object o)
                                    {
                                        Run(o is string
                                            {|#0:// single character|}
                                            { Length: 1 });
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData, Diagnostics(RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a comment between is and the tested type inside an argument list is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-008")]
    public async Task VerifyCommentBetweenIsAndTypeIsReported()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(bool a, bool b, int[] items, object o)
                                    {
                                        Run(o is
                                            {|#0:// text|}
                                            string);
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData, Diagnostics(RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a comment before a parenthesized pattern inside an argument list is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-006")]
    public async Task VerifyCommentBeforeParenthesizedPatternIsReported()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(bool a, bool b, int[] items, object o)
                                    {
                                        Run(o is
                                            {|#0:// small|}
                                            (1 or 2));
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData, Diagnostics(RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a comment before the is keyword of a pattern inside an argument list is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-007")]
    public async Task VerifyCommentBeforePatternIsKeywordIsReported()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(bool a, bool b, int[] items, object o)
                                    {
                                        Run(o
                                            {|#0:// small|}
                                            is (1 or 2));
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData, Diagnostics(RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a comment inside the first from clause of a query inside an argument list is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-006")]
    public async Task VerifyCommentInFirstQueryClauseIsReported()
    {
        const string testData = """
                                using System.Linq;

                                internal class TestClass
                                {
                                    void Method(bool a, bool b, int[] items, object o)
                                    {
                                        Run(from item
                                            {|#0:// source|}
                                            in items
                                            select item);
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData, Diagnostics(RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a comment before an argument that is a collection expression is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-005")]
    public async Task VerifyCommentBeforeCollectionExpressionArgumentIsReported()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(bool a, bool b, int[] items, object o)
                                    {
                                        Run(
                                            {|#0:// values|}
                                            [1]);
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData, Diagnostics(RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a comment in front of a conditional element access that follows a call inside an argument is reported, since an element access is no link
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-009")]
    public async Task VerifyCommentBeforeConditionalElementAccessInArgumentIsReported()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    object Method(dynamic a)
                                    {
                                        return Use(a.B()
                                                   {|#0:// Comment|}
                                                   ?[0]);
                                    }

                                    static object Use(object value)
                                    {
                                        return value;
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a comment in front of a property access that follows a call inside an argument is not reported, since the call anchors the chain
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-009")]
    public async Task VerifyNoDiagnosticForCommentBeforePropertyAfterCallInArgument()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    object Method(dynamic a)
                                    {
                                        return Use(a.B()
                                                   // Comment
                                                   .Name);
                                    }

                                    static object Use(object value)
                                    {
                                        return value;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a comment in front of a later link written as <c>!?.</c> inside an argument is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-009")]
    public async Task VerifyNoDiagnosticForCommentBeforeNullForgivingConditionalLinkInArgument()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    object Method(dynamic a)
                                    {
                                        return Use(a.B()
                                                   // Comment
                                                   !?.C());
                                    }

                                    static object Use(object value)
                                    {
                                        return value;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a comment in front of a second property access ahead of the first call inside an argument is not reported, since the first property access anchors the chain
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-009")]
    public async Task VerifyNoDiagnosticForCommentBeforeSecondPrefixLinkInArgument()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    object Method(dynamic a)
                                    {
                                        return Use(a.P
                                                   // Comment
                                                   .Q.C());
                                    }

                                    static object Use(object value)
                                    {
                                        return value;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a comment in the argument list of a constructor initializer is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5038-001")]
    public async Task VerifyCommentInConstructorInitializerArgumentListIsReported()
    {
        const string testData = """
                                internal class Base
                                {
                                    public Base(int value)
                                    {
                                    }
                                }

                                internal class TestClass : Base
                                {
                                    public TestClass(int value)
                                        : base(
                                            {|#0:// the value|}
                                            value)
                                    {
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a comment in the argument list of a primary constructor base type is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5038-001")]
    public async Task VerifyCommentInPrimaryConstructorBaseArgumentListIsReported()
    {
        const string testData = """
                                internal class Base(int value)
                                {
                                    public int Value => value;
                                }

                                internal class TestClass(int value) : Base(
                                    {|#0:// the value|}
                                    value)
                                {
                                }
                                """;

        await Verify(testData, Diagnostics(RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a comment in the argument list of a conditional element access is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5038-001")]
    public async Task VerifyCommentInConditionalElementAccessIsReported()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(int[] items)
                                    {
                                        _ = items?[
                                            {|#0:// first|}
                                            0];
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a comment in the argument list of a target-typed object creation is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5038-001")]
    public async Task VerifyCommentInTargetTypedObjectCreationIsReported()
    {
        const string testData = """
                                using System.Collections.Generic;

                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        List<int> list = new(
                                            {|#0:// capacity|}
                                            4);
                                        _ = list;
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a comment in the argument list of an indexer assignment inside an object initializer is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5038-001")]
    public async Task VerifyCommentInIndexerAssignmentOfObjectInitializerIsReported()
    {
        const string testData = """
                                using System.Collections.Generic;

                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        var map = new Dictionary<int, int> { [
                                            {|#0:// key|}
                                            0] = 1 };
                                        _ = map;
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a comment in the size of an array creation is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5038-001")]
    public async Task VerifyNoDiagnosticForCommentInArraySize()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        _ = new int[/* size */ 1];
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that comment-looking text inside a string argument is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5038-001")]
    public async Task VerifyNoDiagnosticForCommentLookingTextInStringArgument()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        Run("// not a comment",
                                            "/* nor this */");
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that two comments in one gap of an argument list are reported separately
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-003")]
    [Requirement("RH5038-001")]
    public async Task VerifyTwoCommentsInOneGapAreReportedSeparately()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        Run(1, {|#0:// first|}
                                            {|#1:/* second */|} 2);
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData, Diagnostics(RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies that a comment in an argument list inside a statement header is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-003")]
    public async Task VerifyCommentInArgumentListInsideStatementHeaderIsReported()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        if (Run(
                                            {|#0:// value|}
                                            1) > 0)
                                        {
                                        }
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData, Diagnostics(RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a comment after the closing parenthesis of an argument list is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-004")]
    public async Task VerifyNoDiagnosticForCommentAfterArgumentList()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        Run(1)
                                            // after the list
                                            ;
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a comment before the separator that follows an anonymous object argument is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-005")]
    public async Task VerifyCommentBeforeSeparatorAfterAnonymousObjectIsReported()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        Run(new { First = 1 }
                                            {|#0:// separator|}
                                            , 2);
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData, Diagnostics(RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a comment inside a collection expression that is an operand is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-006")]
    public async Task VerifyNoDiagnosticForCommentInsideCollectionExpressionOperand()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(int[] items)
                                    {
                                        Run(items ?? [
                                            // first
                                            1]);
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a comment before the opening bracket of a collection expression that is an operand is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-006")]
    public async Task VerifyCommentBeforeCollectionExpressionOperandIsReported()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(int[] items)
                                    {
                                        Run(items ??
                                            {|#0:// fallback|}
                                            [1]);
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData, Diagnostics(RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a comment before a collection expression nested in a collection expression is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-006")]
    public async Task VerifyNoDiagnosticForCommentBeforeNestedCollectionExpression()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(int[][] jagged)
                                    {
                                        Run(jagged ?? [
                                            // inner
                                            [1]]);
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a comment before the outer bracket of nested collection expressions that are an operand is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-006")]
    public async Task VerifyCommentBeforeOuterOfNestedCollectionExpressionOperandIsReported()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(int[][] jagged)
                                    {
                                        Run(jagged ??
                                            {|#0:// fallback|}
                                            [[1]]);
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData, Diagnostics(RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a comment in an argument list nested in a lambda block inside an argument list is reported for the nested list
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-006")]
    public async Task VerifyCommentInArgumentListInsideLambdaBlockIsReported()
    {
        const string testData = """
                                using System;

                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        Run((Func<int>)(() =>
                                        {
                                            // explanation
                                            return Run(
                                                {|#0:// inner|}
                                                1);
                                        }));
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData, Diagnostics(RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a comment before a shift operator is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-007")]
    [Requirement("SHARED-COMMENT-008")]
    public async Task VerifyNoDiagnosticForCommentBeforeShiftOperator()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(int x)
                                    {
                                        Run(x
                                            // shifted
                                            << 2);
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a comment before the is of a type test is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-007")]
    public async Task VerifyCommentBeforeTypeTestIsReported()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(object o)
                                    {
                                        Run(o
                                            {|#0:// text check|}
                                            is string);
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData, Diagnostics(RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a comment before the as of a conversion is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-007")]
    public async Task VerifyCommentBeforeAsOperatorIsReported()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(object o)
                                    {
                                        Run(o
                                            {|#0:// conversion|}
                                            as string);
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData, Diagnostics(RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a comment before the is of a null pattern is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-007")]
    public async Task VerifyCommentBeforeNullPatternIsKeywordIsReported()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(object o)
                                    {
                                        Run(o
                                            {|#0:// null check|}
                                            is null);
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData, Diagnostics(RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a comment before a pattern combinator is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-007")]
    public async Task VerifyCommentBeforePatternCombinatorIsReported()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(object o)
                                    {
                                        Run(o is int
                                            {|#0:// or long|}
                                            or long);
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData, Diagnostics(RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a comment before the range operator is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-007")]
    public async Task VerifyCommentBeforeRangeOperatorIsReported()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(int x)
                                    {
                                        Run(x
                                            {|#0:// end|}
                                            ..2);
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData, Diagnostics(RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a comment inside a preprocessor directive in an argument list is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-002")]
    public async Task VerifyNoDiagnosticForCommentInsideDirectiveInArgumentList()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        Run(1,
                                        #if DEBUG // note
                                        #endif
                                            2);
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a comment before the first argument is reported with CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5038-001")]
    [Requirement("SHARED-COMMENT-004")]
    public async Task VerifyCommentBeforeFirstArgumentIsReportedWithCrLfLineEndings()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        Run(
                                            {|#0:// first value|}
                                            1,
                                            2);
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData.ReplaceLineEndings("\r\n"),
                     Diagnostics(RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a comment before a later call of a chain is not reported with CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-009")]
    public async Task VerifyNoDiagnosticForCommentBeforeLaterChainCallWithCrLfLineEndings()
    {
        const string testData = """
                                using System.Linq;

                                internal class TestClass
                                {
                                    void Method(int[] items)
                                    {
                                        Run(items.Where(value => value > 0)
                                                 // materialize
                                                 .ToList());
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData.ReplaceLineEndings("\r\n"));
    }

    /// <summary>
    /// Verifies that a <c>///</c> comment that documents nothing is reported like an ordinary comment in the same position, whether or not documentation comments are parsed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-001")]
    [Requirement("RH5038-001")]
    public async Task VerifyTripleSlashCommentBeforeFirstArgumentIsReported()
    {
        const string testData = """
                                using System;

                                internal class TestClass
                                {
                                    void Method(bool a, bool b, int[] items, object o)
                                    {
                                        var result = Math.Max(
                                            {|#0:/// first value|}
                                            1,
                                            2);
                                        _ = result;
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData,
                     test => test.SolutionTransforms.Add(ApplyDocumentationModeParseToTestProject),
                     Diagnostics(RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer.DiagnosticId, MessageFormat));
        await Verify(testData,
                     test => test.SolutionTransforms.Add(ApplyDocumentationModeNoneToTestProject),
                     Diagnostics(RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a <c>/** */</c> comment that documents nothing is reported like an ordinary comment in the same position, whether or not documentation comments are parsed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-001")]
    [Requirement("RH5038-001")]
    public async Task VerifyDelimitedDocumentationStyleCommentBeforeFirstArgumentIsReported()
    {
        const string testData = """
                                using System;

                                internal class TestClass
                                {
                                    void Method(bool a, bool b, int[] items, object o)
                                    {
                                        var result = Math.Max(
                                            {|#0:/** first value */|}
                                            1,
                                            2);
                                        _ = result;
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData,
                     test => test.SolutionTransforms.Add(ApplyDocumentationModeParseToTestProject),
                     Diagnostics(RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer.DiagnosticId, MessageFormat));
        await Verify(testData,
                     test => test.SolutionTransforms.Add(ApplyDocumentationModeNoneToTestProject),
                     Diagnostics(RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the spec example: each line of a run of <c>///</c> lines that documents nothing is reported on its own, from its <c>///</c> to the end of its text, and a <c>/** */</c> comment that spans two lines is reported once, the same whether or not documentation comments are parsed
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-003")]
    [Requirement("SHARED-COMMENT-001")]
    [Requirement("RH5038-001")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyEveryLineOfTripleSlashRunIsReportedOnItsOwnInEveryDocumentationMode(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int M(params object[] values) => 0;

                                    void N()
                                    {
                                        M(
                                            {|#0:/// first|}
                                            {|#1:/// second|}
                                            1,
                                            {|#2:/** third
                                                fourth */|}
                                            2);
                                    }
                                }
                                """;

        var source = testData.ReplaceLineEndings(endOfLine);

        await Verify(source,
                     test => test.SolutionTransforms.Add(ApplyDocumentationModeParseToTestProject),
                     Diagnostics(RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer.DiagnosticId, MessageFormat, 3));
        await Verify(source,
                     test => test.SolutionTransforms.Add(ApplyDocumentationModeNoneToTestProject),
                     Diagnostics(RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifies the with element example of RH5038-001: a comment inside the argument list of a with element of a
    /// collection expression is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5038-001")]
    public async Task CommentInsideWithElementArgumentListIsReported()
    {
        const string testCode = """
                                using System.Collections.Generic;

                                class C
                                {
                                    void M()
                                    {
                                        List<int> a = [with({|RH5038:/* capacity */|} 4), 1];
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies the specification example of what counts as a binary operator: a comment before one is not reported, while one
    /// before <c>is</c>, <c>as</c>, or a pattern operator is
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-007")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifySpecificationExampleOfBinaryOperators(string endOfLine)
    {
        const string source = """
                              enum Color
                              {
                                  Red
                              }

                              class C
                              {
                                  int M(params object[] values) => 0;

                                  void N(object o, int x)
                                  {
                                      M(x
                                          // shifted
                                          << 2);
                                      M(o
                                          // fallback
                                          ?? x);
                                      M(o
                                          {|RH5038:// text check|}
                                          is string);
                                      M(o
                                          {|RH5038:// red|}
                                          is Color.Red);
                                      M(o
                                          {|RH5038:// null check|}
                                          is null);
                                      M(o
                                          {|RH5038:// conversion|}
                                          as string);
                                      M(o is int
                                          {|RH5038:// or long|}
                                          or long);
                                      M(x
                                          {|RH5038:// end|}
                                          ..2);
                                  }
                              }
                              """;

        await Verify(source.ReplaceLineEndings(endOfLine));
    }

    #endregion // Tests
}