using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5111AssignmentsMustHaveProperLineBreaksCodeFixProvider"/> on assignments behind a conditional access, whose wrapped members the fix lays out under the anchor
/// </summary>
[TestClass]
public class RH5111AssignmentsMustHaveProperLineBreaksConditionalAccessTests : BatchCodeFixTestsBase<RH5111AssignmentsMustHaveProperLineBreaksAnalyzer, RH5111AssignmentsMustHaveProperLineBreaksCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that the fix of an assignment behind a conditional access whose assigned member stands on its own line behind a
    /// member binding puts the member under the <c>?</c>, where formatting the document puts it, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-006")]
    public async Task VerifyFixAlignsAWrappedMemberBehindAMemberBindingUnderTheAnchor()
    {
        const string testData = """
                                class A
                                {
                                    public A B;
                                    public A this[int i] => null;
                                    public int C;
                                    public A N()
                                    {
                                        return null;
                                    }
                                }

                                class D
                                {
                                    void M(A a)
                                    {
                                        a?{|#0:.B
                                          .C =
                                            5|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 class A
                                 {
                                     public A B;
                                     public A this[int i] => null;
                                     public int C;
                                     public A N()
                                     {
                                         return null;
                                     }
                                 }

                                 class D
                                 {
                                     void M(A a)
                                     {
                                         a?.B
                                          .C = 5;
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testData, fixedData);
    }

    /// <summary>
    /// Verifies that the fix keeps a wrapped assigned member behind a member binding that already stands in the anchor's column,
    /// under the <c>?</c>, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-006")]
    public async Task VerifyFixKeepsAWrappedMemberThatStandsInTheAnchorColumn()
    {
        const string testData = """
                                class A
                                {
                                    public A B;
                                    public A this[int i] => null;
                                    public int C;
                                    public A N()
                                    {
                                        return null;
                                    }
                                }

                                class D
                                {
                                    void M(A a)
                                    {
                                        a?{|#0:.B
                                         .C =
                                            5|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 class A
                                 {
                                     public A B;
                                     public A this[int i] => null;
                                     public int C;
                                     public A N()
                                     {
                                         return null;
                                     }
                                 }

                                 class D
                                 {
                                     void M(A a)
                                     {
                                         a?.B
                                          .C = 5;
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testData, fixedData);
    }

    /// <summary>
    /// Verifies that the fix moves a wrapped assigned member written left of the anchor's column into that column, under LF and
    /// CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-006")]
    public async Task VerifyFixMovesAWrappedMemberLeftOfTheAnchorIntoTheAnchorColumn()
    {
        const string testData = """
                                class A
                                {
                                    public A B;
                                    public A this[int i] => null;
                                    public int C;
                                    public A N()
                                    {
                                        return null;
                                    }
                                }

                                class D
                                {
                                    void M(A a)
                                    {
                                        a?{|#0:.B
                                        .C =
                                            5|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 class A
                                 {
                                     public A B;
                                     public A this[int i] => null;
                                     public int C;
                                     public A N()
                                     {
                                         return null;
                                     }
                                 }

                                 class D
                                 {
                                     void M(A a)
                                     {
                                         a?.B
                                          .C = 5;
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testData, fixedData);
    }

    /// <summary>
    /// Verifies that the fix moves a wrapped assigned member written right of the assignment's first token into the anchor's
    /// column, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-006")]
    public async Task VerifyFixMovesAWrappedMemberRightOfTheAssignmentStartIntoTheAnchorColumn()
    {
        const string testData = """
                                class A
                                {
                                    public A B;
                                    public A this[int i] => null;
                                    public int C;
                                    public A N()
                                    {
                                        return null;
                                    }
                                }

                                class D
                                {
                                    void M(A a)
                                    {
                                        a?{|#0:.B
                                              .C =
                                            5|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 class A
                                 {
                                     public A B;
                                     public A this[int i] => null;
                                     public int C;
                                     public A N()
                                     {
                                         return null;
                                     }
                                 }

                                 class D
                                 {
                                     void M(A a)
                                     {
                                         a?.B
                                          .C = 5;
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testData, fixedData);
    }

    /// <summary>
    /// Verifies that the fix of an assignment behind a conditional access whose assigned member stands on its own line behind an
    /// element binding joins the member to the line of the binding, as formatting the document does, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-006")]
    public async Task VerifyFixJoinsAMemberBehindAnElementBinding()
    {
        const string testData = """
                                class A
                                {
                                    public A B;
                                    public A this[int i] => null;
                                    public int C;
                                    public A N()
                                    {
                                        return null;
                                    }
                                }

                                class D
                                {
                                    void M(A a)
                                    {
                                        a?{|#0:[0]
                                          .C =
                                            5|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 class A
                                 {
                                     public A B;
                                     public A this[int i] => null;
                                     public int C;
                                     public A N()
                                     {
                                         return null;
                                     }
                                 }

                                 class D
                                 {
                                     void M(A a)
                                     {
                                         a?[0].C = 5;
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testData, fixedData);
    }

    /// <summary>
    /// Verifies that the fix of an assignment behind a nested conditional access whose assigned member stands on its own line puts
    /// the member under the second <c>?</c>, the last link in front of it, where formatting the document puts it, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-006")]
    public async Task VerifyFixAlignsAWrappedMemberBehindANestedConditionalAccessUnderTheAnchor()
    {
        const string testData = """
                                class A
                                {
                                    public A B;
                                    public A this[int i] => null;
                                    public int C;
                                    public A N()
                                    {
                                        return null;
                                    }
                                }

                                class D
                                {
                                    void M(A a)
                                    {
                                        a?.B?{|#0:.B
                                            .C =
                                            5|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 class A
                                 {
                                     public A B;
                                     public A this[int i] => null;
                                     public int C;
                                     public A N()
                                     {
                                         return null;
                                     }
                                 }

                                 class D
                                 {
                                     void M(A a)
                                     {
                                         a?.B?.B
                                             .C = 5;
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testData, fixedData);
    }

    /// <summary>
    /// Verifies that the fix moves a wrapped assigned member written under the dot of the last binding of a nested conditional
    /// access into the anchor's column, under the <c>?</c> of that binding, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-006")]
    public async Task VerifyFixMovesAWrappedMemberUnderTheLastBindingOfANestedConditionalAccessIntoTheAnchorColumn()
    {
        const string testData = """
                                class A
                                {
                                    public A B;
                                    public A this[int i] => null;
                                    public int C;
                                    public A N()
                                    {
                                        return null;
                                    }
                                }

                                class D
                                {
                                    void M(A a)
                                    {
                                        a?.B?{|#0:.B
                                             .C =
                                            5|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 class A
                                 {
                                     public A B;
                                     public A this[int i] => null;
                                     public int C;
                                     public A N()
                                     {
                                         return null;
                                     }
                                 }

                                 class D
                                 {
                                     void M(A a)
                                     {
                                         a?.B?.B
                                             .C = 5;
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testData, fixedData);
    }

    /// <summary>
    /// Verifies that the fix of an assignment behind a conditional access whose assigned member stands on its own line behind an
    /// invoked binding puts the member under the <c>?</c>, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-006")]
    public async Task VerifyFixAlignsAWrappedMemberBehindAnInvokedBindingUnderTheAnchor()
    {
        const string testData = """
                                class A
                                {
                                    public A B;
                                    public A this[int i] => null;
                                    public int C;
                                    public A N()
                                    {
                                        return null;
                                    }
                                }

                                class D
                                {
                                    void M(A a)
                                    {
                                        a?{|#0:.N()
                                          .C =
                                            5|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 class A
                                 {
                                     public A B;
                                     public A this[int i] => null;
                                     public int C;
                                     public A N()
                                     {
                                         return null;
                                     }
                                 }

                                 class D
                                 {
                                     void M(A a)
                                     {
                                         a?.N()
                                          .C = 5;
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testData, fixedData);
    }

    /// <summary>
    /// Verifies that the fix of an assignment behind a conditional access whose assigned member and whose operator each stand on
    /// their own line puts the member under the <c>?</c> and joins the operator and the value to it, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-006")]
    public async Task VerifyFixAlignsAWrappedMemberWhoseOperatorIsWrappedUnderTheAnchor()
    {
        const string testData = """
                                class A
                                {
                                    public A B;
                                    public A this[int i] => null;
                                    public int C;
                                    public A N()
                                    {
                                        return null;
                                    }
                                }

                                class D
                                {
                                    void M(A a)
                                    {
                                        a?{|#0:.B
                                          .C
                                            = 5|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 class A
                                 {
                                     public A B;
                                     public A this[int i] => null;
                                     public int C;
                                     public A N()
                                     {
                                         return null;
                                     }
                                 }

                                 class D
                                 {
                                     void M(A a)
                                     {
                                         a?.B
                                          .C = 5;
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testData, fixedData);
    }

    /// <summary>
    /// Verifies that the fix of an assignment behind a conditional access with two wrapped links puts both links under the
    /// <c>?</c>, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-006")]
    public async Task VerifyFixAlignsTwoWrappedLinksUnderTheAnchor()
    {
        const string testData = """
                                class A
                                {
                                    public A B;
                                    public A this[int i] => null;
                                    public int C;
                                    public A N()
                                    {
                                        return null;
                                    }
                                }

                                class D
                                {
                                    void M(A a)
                                    {
                                        a?{|#0:.B
                                          .B
                                          .C =
                                            5|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 class A
                                 {
                                     public A B;
                                     public A this[int i] => null;
                                     public int C;
                                     public A N()
                                     {
                                         return null;
                                     }
                                 }

                                 class D
                                 {
                                     void M(A a)
                                     {
                                         a?.B
                                          .B
                                          .C = 5;
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testData, fixedData);
    }

    /// <summary>
    /// Verifies that the fix of an assignment behind a conditional access whose receiver holds a member access in front of its
    /// <c>?</c> puts the wrapped member under that <c>?</c>, the last link in front of it, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-006")]
    public async Task VerifyFixAlignsAWrappedMemberBehindAReceiverWithAMemberAccessUnderTheAnchor()
    {
        const string testData = """
                                class A
                                {
                                    public A B;
                                    public A this[int i] => null;
                                    public int C;
                                    public A N()
                                    {
                                        return null;
                                    }
                                }

                                class D
                                {
                                    void M(A a)
                                    {
                                        a.B?{|#0:.B
                                           .C =
                                            5|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 class A
                                 {
                                     public A B;
                                     public A this[int i] => null;
                                     public int C;
                                     public A N()
                                     {
                                         return null;
                                     }
                                 }

                                 class D
                                 {
                                     void M(A a)
                                     {
                                         a.B?.B
                                            .C = 5;
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testData, fixedData);
    }

    /// <summary>
    /// Verifies that the fix of an assignment behind a conditional access with four links in front of its wrapped member,
    /// two of them in front of the <c>?</c>, puts the member under the last of them, not under the second, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-006")]
    public async Task VerifyFixAlignsAWrappedMemberBehindFourLinksAroundAConditionalAccessUnderTheLastOfThem()
    {
        const string testData = """
                                class A
                                {
                                    public A B;
                                    public A this[int i] => null;
                                    public int C;
                                    public A N()
                                    {
                                        return null;
                                    }
                                }

                                class D
                                {
                                    void M(A a)
                                    {
                                        a.B.B?{|#0:.B.B
                                           .C =
                                            5|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 class A
                                 {
                                     public A B;
                                     public A this[int i] => null;
                                     public int C;
                                     public A N()
                                     {
                                         return null;
                                     }
                                 }

                                 class D
                                 {
                                     void M(A a)
                                     {
                                         a.B.B?.B.B
                                                 .C = 5;
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testData, fixedData);
    }

    /// <summary>
    /// Verifies that the fix of an assignment behind a nested conditional access whose last binding is an element binding puts the
    /// wrapped member under the first <c>?</c>, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-006")]
    public async Task VerifyFixAlignsAWrappedMemberBehindAnElementBindingOfANestedConditionalAccessUnderTheAnchor()
    {
        const string testData = """
                                class A
                                {
                                    public A B;
                                    public A this[int i] => null;
                                    public int C;
                                    public A N()
                                    {
                                        return null;
                                    }
                                }

                                class D
                                {
                                    void M(A a)
                                    {
                                        a?.B?{|#0:[0]
                                          .C =
                                            5|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 class A
                                 {
                                     public A B;
                                     public A this[int i] => null;
                                     public int C;
                                     public A N()
                                     {
                                         return null;
                                     }
                                 }

                                 class D
                                 {
                                     void M(A a)
                                     {
                                         a?.B?[0]
                                          .C = 5;
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testData, fixedData);
    }

    /// <summary>
    /// Verifies that the fix of an assignment behind two element bindings joins the wrapped member to the line of the bindings,
    /// under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-006")]
    public async Task VerifyFixJoinsAMemberBehindTwoElementBindings()
    {
        const string testData = """
                                class A
                                {
                                    public A B;
                                    public A this[int i] => null;
                                    public int C;
                                    public A N()
                                    {
                                        return null;
                                    }
                                }

                                class D
                                {
                                    void M(A a)
                                    {
                                        a?[0]?{|#0:[1]
                                          .C =
                                            5|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 class A
                                 {
                                     public A B;
                                     public A this[int i] => null;
                                     public int C;
                                     public A N()
                                     {
                                         return null;
                                     }
                                 }

                                 class D
                                 {
                                     void M(A a)
                                     {
                                         a?[0]?[1].C = 5;
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testData, fixedData);
    }

    /// <summary>
    /// Verifies that the fix of an assignment behind an element binding with two wrapped links joins the first link to the line
    /// of the binding and puts the second under it, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-006")]
    public async Task VerifyFixJoinsTheFirstLinkBehindAnElementBindingAndAlignsTheNextLinkUnderIt()
    {
        const string testData = """
                                class A
                                {
                                    public A B;
                                    public A this[int i] => null;
                                    public int C;
                                    public A N()
                                    {
                                        return null;
                                    }
                                }

                                class D
                                {
                                    void M(A a)
                                    {
                                        a?{|#0:[0]
                                          .B
                                          .C =
                                            5|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 class A
                                 {
                                     public A B;
                                     public A this[int i] => null;
                                     public int C;
                                     public A N()
                                     {
                                         return null;
                                     }
                                 }

                                 class D
                                 {
                                     void M(A a)
                                     {
                                         a?[0].B
                                              .C = 5;
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testData, fixedData);
    }

    /// <summary>
    /// Verifies that the fix of an assignment behind an element binding whose member access stands on its own line joins it to the
    /// line of the binding, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-006")]
    public async Task VerifyFixJoinsAMemberAccessBehindAnElementBinding()
    {
        const string testData = """
                                class A
                                {
                                    public A B;
                                    public A this[int i] => null;
                                    public int C;
                                    public A N()
                                    {
                                        return null;
                                    }
                                }

                                class D
                                {
                                    void M(A a)
                                    {
                                        a?{|#0:[0]
                                          .B.C =
                                            5|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 class A
                                 {
                                     public A B;
                                     public A this[int i] => null;
                                     public int C;
                                     public A N()
                                     {
                                         return null;
                                     }
                                 }

                                 class D
                                 {
                                     void M(A a)
                                     {
                                         a?[0].B.C = 5;
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testData, fixedData);
    }

    /// <summary>
    /// Verifies that the fix of an assignment behind a conditional access that is the body of a lambda puts the wrapped member
    /// under the <c>?</c>, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-006")]
    public async Task VerifyFixAlignsAWrappedMemberInALambdaBodyUnderTheAnchor()
    {
        const string testData = """
                                class A
                                {
                                    public A B;
                                    public A this[int i] => null;
                                    public int C;
                                    public A N()
                                    {
                                        return null;
                                    }
                                }

                                class D
                                {
                                    void M(A a)
                                    {
                                        System.Action f = () => a?{|#0:.B
                                                                  .C =
                                                                    5|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 class A
                                 {
                                     public A B;
                                     public A this[int i] => null;
                                     public int C;
                                     public A N()
                                     {
                                         return null;
                                     }
                                 }

                                 class D
                                 {
                                     void M(A a)
                                     {
                                         System.Action f = () => a?.B
                                                                  .C = 5;
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testData, fixedData);
    }

    /// <summary>
    /// Verifies that the fix of an assignment behind a conditional access keeps the comment above the statement and puts the
    /// wrapped member under the <c>?</c>, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-006")]
    public async Task VerifyFixKeepsTheCommentAboveTheConditionalAccess()
    {
        const string testData = """
                                class A
                                {
                                    public A B;
                                    public A this[int i] => null;
                                    public int C;
                                    public A N()
                                    {
                                        return null;
                                    }
                                }

                                class D
                                {
                                    void M(A a)
                                    {
                                        // x
                                        a?{|#0:.B
                                          .C =
                                            5|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 class A
                                 {
                                     public A B;
                                     public A this[int i] => null;
                                     public int C;
                                     public A N()
                                     {
                                         return null;
                                     }
                                 }

                                 class D
                                 {
                                     void M(A a)
                                     {
                                         // x
                                         a?.B
                                          .C = 5;
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testData, fixedData);
    }

    /// <summary>
    /// Verifies that the fix of an assignment behind a conditional access whose links all stand on the line of the <c>?</c> joins
    /// the value to the operator and changes nothing else, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-006")]
    public async Task VerifyFixJoinsTheValueOfAnAssignmentBehindAConditionalAccessWhoseLinksShareALine()
    {
        const string testData = """
                                class A
                                {
                                    public A B;
                                    public A this[int i] => null;
                                    public int C;
                                    public A N()
                                    {
                                        return null;
                                    }
                                }

                                class D
                                {
                                    void M(A a)
                                    {
                                        a?{|#0:.B.C =
                                            5|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 class A
                                 {
                                     public A B;
                                     public A this[int i] => null;
                                     public int C;
                                     public A N()
                                     {
                                         return null;
                                     }
                                 }

                                 class D
                                 {
                                     void M(A a)
                                     {
                                         a?.B.C = 5;
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testData, fixedData);
    }

    /// <summary>
    /// Verifies that the fix of an assignment to a bare member binding behind a conditional access joins the value to the
    /// operator, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-006")]
    public async Task VerifyFixJoinsTheValueOfAnAssignmentToABareBinding()
    {
        const string testData = """
                                class A
                                {
                                    public A B;
                                    public A this[int i] => null;
                                    public int C;
                                    public A N()
                                    {
                                        return null;
                                    }
                                }

                                class D
                                {
                                    void M(A a)
                                    {
                                        a?{|#0:.B =
                                            a|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 class A
                                 {
                                     public A B;
                                     public A this[int i] => null;
                                     public int C;
                                     public A N()
                                     {
                                         return null;
                                     }
                                 }

                                 class D
                                 {
                                     void M(A a)
                                     {
                                         a?.B = a;
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testData, fixedData);
    }

    /// <summary>
    /// Verifies that the fix of an assignment that is not behind a conditional access and whose assigned member stands on its
    /// own line puts the member under the first dot, as today, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-006")]
    public async Task VerifyFixOfAnAssignmentNotBehindAConditionalAccessAlignsItsWrappedMemberAsInPlace()
    {
        const string testData = """
                                class A
                                {
                                    public A B;
                                    public A this[int i] => null;
                                    public int C;
                                    public A N()
                                    {
                                        return null;
                                    }
                                }

                                class D
                                {
                                    void M(A a)
                                    {
                                        {|#0:a.B
                                          .C =
                                            5|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 class A
                                 {
                                     public A B;
                                     public A this[int i] => null;
                                     public int C;
                                     public A N()
                                     {
                                         return null;
                                     }
                                 }

                                 class D
                                 {
                                     void M(A a)
                                     {
                                         a.B
                                          .C = 5;
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testData, fixedData);
    }

    /// <summary>
    /// Verifies the first example of the requirement: Fix All lays out six assignments behind conditional accesses with wrapped
    /// links in one document as formatting the document lays them out, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-006")]
    public async Task VerifyFixAllLaysOutEveryAssignmentBehindAConditionalAccess()
    {
        const string testData = """
                                class A
                                {
                                    public A B;
                                    public A this[int i] => null;
                                    public int C;
                                    public A N()
                                    {
                                        return null;
                                    }
                                }

                                class D
                                {
                                    void M(A a)
                                    {
                                        a?{|#0:.B
                                          .C =
                                            5|};
                                        a?{|#1:.B
                                         .C =
                                            5|};
                                        a?{|#2:[0]
                                          .C =
                                            5|};
                                        a?.B?{|#3:.B
                                            .C =
                                            5|};
                                        a?{|#4:.B
                                          .B
                                          .C =
                                            5|};
                                        a.B?{|#5:.B
                                           .C =
                                            5|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 class A
                                 {
                                     public A B;
                                     public A this[int i] => null;
                                     public int C;
                                     public A N()
                                     {
                                         return null;
                                     }
                                 }

                                 class D
                                 {
                                     void M(A a)
                                     {
                                         a?.B
                                          .C = 5;
                                         a?.B
                                          .C = 5;
                                         a?[0].C = 5;
                                         a?.B?.B
                                             .C = 5;
                                         a?.B
                                          .B
                                          .C = 5;
                                         a.B?.B
                                            .C = 5;
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5111AssignmentsMustHaveProperLineBreaksAnalyzer.DiagnosticId, MessageFormat, 6));
        await Verify(NormalizeToCarriageReturnLineFeed(testData),
                     NormalizeToCarriageReturnLineFeed(fixedData),
                     Diagnostics(RH5111AssignmentsMustHaveProperLineBreaksAnalyzer.DiagnosticId, MessageFormat, 6));
    }

    /// <summary>
    /// Verifies the second example of the requirement: an assignment behind a conditional access whose links share the line of the
    /// <c>?</c>, and an assignment that is not behind a conditional access, are laid out in place, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-006")]
    public async Task VerifyFixOfTheRequirementBoundariesLaysOutTheAssignmentsInPlace()
    {
        const string testData = """
                                class A
                                {
                                    public A B;
                                    public A this[int i] => null;
                                    public int C;
                                    public A N()
                                    {
                                        return null;
                                    }
                                }

                                class D
                                {
                                    void M(A a)
                                    {
                                        a?{|#0:.B.C =
                                            5|};
                                        {|#1:a.B
                                          .C =
                                            5|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 class A
                                 {
                                     public A B;
                                     public A this[int i] => null;
                                     public int C;
                                     public A N()
                                     {
                                         return null;
                                     }
                                 }

                                 class D
                                 {
                                     void M(A a)
                                     {
                                         a?.B.C = 5;
                                         a.B
                                          .C = 5;
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5111AssignmentsMustHaveProperLineBreaksAnalyzer.DiagnosticId, MessageFormat, 2));
        await Verify(NormalizeToCarriageReturnLineFeed(testData),
                     NormalizeToCarriageReturnLineFeed(fixedData),
                     Diagnostics(RH5111AssignmentsMustHaveProperLineBreaksAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies that for an assignment behind a conditional access, a comment line in front of its wrapped member,
    /// inside the target and outside the gaps around the <c>=</c>, does not withhold the
    /// fix, which puts the comment and the member under the <c>?</c> with the blank line formatting the document inserts above the
    /// comment, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-005")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyFixIsOfferedForAnAssignmentBehindAConditionalAccessWithACommentLineInFrontOfTheWrappedMember(string endOfLine)
    {
        const string testData = """
                                class A
                                {
                                    public A B;
                                    public A this[int i] => null;
                                    public int C;
                                    public A N()
                                    {
                                        return null;
                                    }
                                }

                                class D
                                {
                                    void M(A a)
                                    {
                                        a?{|RH5111:.B
                                          // c
                                          .C =
                                            5|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 class A
                                 {
                                     public A B;
                                     public A this[int i] => null;
                                     public int C;
                                     public A N()
                                     {
                                         return null;
                                     }
                                 }

                                 class D
                                 {
                                     void M(A a)
                                     {
                                         a?.B

                                          // c
                                          .C = 5;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that for an assignment behind a conditional access, a comment behind the binding in front of its wrapped member,
    /// inside the target and outside the gaps around the <c>=</c>, does
    /// not withhold the fix, which puts the member under the <c>?</c>, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-005")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyFixIsOfferedForAnAssignmentBehindAConditionalAccessWithACommentBehindTheBinding(string endOfLine)
    {
        const string testData = """
                                class A
                                {
                                    public A B;
                                    public A this[int i] => null;
                                    public int C;
                                    public A N()
                                    {
                                        return null;
                                    }
                                }

                                class D
                                {
                                    void M(A a)
                                    {
                                        a?{|RH5111:.B // c
                                          .C =
                                            5|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 class A
                                 {
                                     public A B;
                                     public A this[int i] => null;
                                     public int C;
                                     public A N()
                                     {
                                         return null;
                                     }
                                 }

                                 class D
                                 {
                                     void M(A a)
                                     {
                                         a?.B // c
                                          .C = 5;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that for an assignment behind a conditional access, a directive in front of its wrapped member,
    /// inside the target and outside the gaps around the <c>=</c>, does not withhold the
    /// fix, which puts the member under the <c>?</c>, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-005")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyFixIsOfferedForAnAssignmentBehindAConditionalAccessWithADirectiveInFrontOfTheWrappedMember(string endOfLine)
    {
        const string testData = """
                                class A
                                {
                                    public A B;
                                    public A this[int i] => null;
                                    public int C;
                                    public A N()
                                    {
                                        return null;
                                    }
                                }

                                class D
                                {
                                    void M(A a)
                                    {
                                        a?{|RH5111:.B
                                #pragma warning disable CS0168
                                          .C =
                                            5|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 class A
                                 {
                                     public A B;
                                     public A this[int i] => null;
                                     public int C;
                                     public A N()
                                     {
                                         return null;
                                     }
                                 }

                                 class D
                                 {
                                     void M(A a)
                                     {
                                         a?.B
                                 #pragma warning disable CS0168
                                          .C = 5;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix of an assignment behind a member binding with a wrapped member gives the text formatting the document gives,
    /// and that the analyzer reports nothing on it, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-006")]
    public async Task VerifyFixBehindMemberBindingMatchesFormattingTheDocument()
    {
        const string testData = """
                                class A
                                {
                                    public A B;

                                    public A this[int i] => null;

                                    public int C;

                                    public A N()
                                    {
                                        return null;
                                    }
                                }

                                class D
                                {
                                    void M(A a)
                                    {
                                        a?{|RH5111:.B
                                          .C =
                                            5|};
                                    }
                                }
                                """;

        await VerifyCodeFixMatchesFormatter(testData);
        await VerifyCodeFixMatchesFormatter(NormalizeToCarriageReturnLineFeed(testData));
    }

    /// <summary>
    /// Verifies that the fix of an assignment behind an element binding with a wrapped member gives the text formatting the document gives,
    /// and that the analyzer reports nothing on it, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-006")]
    public async Task VerifyFixBehindElementBindingMatchesFormattingTheDocument()
    {
        const string testData = """
                                class A
                                {
                                    public A B;

                                    public A this[int i] => null;

                                    public int C;

                                    public A N()
                                    {
                                        return null;
                                    }
                                }

                                class D
                                {
                                    void M(A a)
                                    {
                                        a?{|RH5111:[0]
                                          .C =
                                            5|};
                                    }
                                }
                                """;

        await VerifyCodeFixMatchesFormatter(testData);
        await VerifyCodeFixMatchesFormatter(NormalizeToCarriageReturnLineFeed(testData));
    }

    /// <summary>
    /// Verifies that the fix of an assignment behind a nested conditional access with a wrapped member gives the text formatting the document gives,
    /// and that the analyzer reports nothing on it, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-006")]
    public async Task VerifyFixBehindNestedConditionalAccessMatchesFormattingTheDocument()
    {
        const string testData = """
                                class A
                                {
                                    public A B;

                                    public A this[int i] => null;

                                    public int C;

                                    public A N()
                                    {
                                        return null;
                                    }
                                }

                                class D
                                {
                                    void M(A a)
                                    {
                                        a?.B?{|RH5111:.B
                                            .C =
                                            5|};
                                    }
                                }
                                """;

        await VerifyCodeFixMatchesFormatter(testData);
        await VerifyCodeFixMatchesFormatter(NormalizeToCarriageReturnLineFeed(testData));
    }

    /// <summary>
    /// Verifies that the fix of an assignment behind an element binding with two wrapped links with a wrapped member gives the text formatting the document gives,
    /// and that the analyzer reports nothing on it, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-006")]
    public async Task VerifyFixBehindElementBindingWithTwoWrappedLinksMatchesFormattingTheDocument()
    {
        const string testData = """
                                class A
                                {
                                    public A B;

                                    public A this[int i] => null;

                                    public int C;

                                    public A N()
                                    {
                                        return null;
                                    }
                                }

                                class D
                                {
                                    void M(A a)
                                    {
                                        a?{|RH5111:[0]
                                          .B
                                          .C =
                                            5|};
                                    }
                                }
                                """;

        await VerifyCodeFixMatchesFormatter(testData);
        await VerifyCodeFixMatchesFormatter(NormalizeToCarriageReturnLineFeed(testData));
    }

    /// <summary>
    /// Verifies that the fix of an assignment behind a receiver with a member access with a wrapped member gives the text formatting the document gives,
    /// and that the analyzer reports nothing on it, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-006")]
    public async Task VerifyFixBehindReceiverWithAMemberAccessMatchesFormattingTheDocument()
    {
        const string testData = """
                                class A
                                {
                                    public A B;

                                    public A this[int i] => null;

                                    public int C;

                                    public A N()
                                    {
                                        return null;
                                    }
                                }

                                class D
                                {
                                    void M(A a)
                                    {
                                        a.B?{|RH5111:.B
                                           .C =
                                            5|};
                                    }
                                }
                                """;

        await VerifyCodeFixMatchesFormatter(testData);
        await VerifyCodeFixMatchesFormatter(NormalizeToCarriageReturnLineFeed(testData));
    }

    /// <summary>
    /// Verifies that a comment that touches code next to a link or at the end of the receiver in front of the assignment stays as
    /// written and takes no part in the layout: the wrapped member stands under the <c>?</c> of the written line, not one column
    /// right of it for each missing space
    /// </summary>
    /// <param name="receiver">The code in front of the <c>?</c></param>
    /// <param name="link">The link behind the <c>?</c></param>
    /// <param name="wrappedLink">The assigned member on its own line</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-006")]
    [Requirement("FMT-PIPE-010")]
    [Requirement("FMT-PIPE-017")]
    [Requirement("FMT-SPACE-046")]
    [DataRow("a/* c */", ".B", ".C", DisplayName = "Behind the receiver")]
    [DataRow("a/** d */", ".B", ".C", DisplayName = "Documentation comment behind the receiver")]
    [DataRow("a.B/* c */", ".B", ".C", DisplayName = "Behind a member access")]
    [DataRow("a?.B/* c */", ".B", ".C", DisplayName = "Behind the outer conditional access")]
    [DataRow("a/* c */.B", ".B", ".C", DisplayName = "In front of a member access")]
    [DataRow("a/* c */", ".B[0]", ".B.C", DisplayName = "In front of an element access")]
    [DataRow("a/* c *//* d */", ".B", ".C", DisplayName = "Two comments in one gap")]
    [DataRow("a/* c */ ", ".B", ".C", DisplayName = "Missing space in front of the comment and extra space behind it")]
    public async Task VerifyFixAlignsAWrappedMemberUnderTheAnchorBehindACommentThatTouchesALink(string receiver, string link, string wrappedLink)
    {
        await VerifyFixAlignsAWrappedMemberUnderTheAnchor(receiver, link, wrappedLink);
    }

    /// <summary>
    /// Verifies that a comment that touches code inside the brackets or the parentheses of the receiver in front of the assignment
    /// stays as written and takes no part in the layout: the wrapped member stands under the <c>?</c> of the written line, not one
    /// column right of it for each missing space
    /// </summary>
    /// <param name="receiver">The code in front of the <c>?</c></param>
    /// <param name="link">The link behind the <c>?</c></param>
    /// <param name="wrappedLink">The assigned member on its own line</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-006")]
    [Requirement("FMT-PIPE-010")]
    [Requirement("FMT-PIPE-017")]
    [Requirement("FMT-SPACE-046")]
    [DataRow("v[0/* c */]", ".B", ".C", DisplayName = "Inside the receiver's brackets")]
    [DataRow("v[/* c */0]", ".B", ".C", DisplayName = "Behind the opening bracket of the receiver")]
    [DataRow("v[0/* c */]/* d */", ".B", ".C", DisplayName = "Two missing spaces")]
    [DataRow("a[0,/* c */1]", ".B", ".C", DisplayName = "Behind a comma of the receiver")]
    [DataRow("(a/* c */+ a)", ".B", ".C", DisplayName = "In front of an operator of the receiver")]
    public async Task VerifyFixAlignsAWrappedMemberUnderTheAnchorBehindACommentThatTouchesCodeInsideTheReceiver(string receiver,
                                                                                                                string link,
                                                                                                                string wrappedLink)
    {
        await VerifyFixAlignsAWrappedMemberUnderTheAnchor(receiver, link, wrappedLink);
    }

    /// <summary>
    /// Verifies that extra and missing spaces between the tokens in front of the assignment stay as written and take no part in
    /// the layout: the wrapped member stands under the <c>?</c> of the written line
    /// </summary>
    /// <param name="receiver">The code in front of the <c>?</c></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-006")]
    [Requirement("FMT-PIPE-010")]
    [Requirement("FMT-PIPE-017")]
    [DataRow("a  .B", DisplayName = "Extra space in front of a member access")]
    [DataRow("a[0,  1]", DisplayName = "Extra space behind a comma")]
    [DataRow("(a+a)", DisplayName = "Missing spaces around an operator")]
    public async Task VerifyFixAlignsAWrappedMemberUnderTheAnchorBehindSpacingThatFormattingTheDocumentChanges(string receiver)
    {
        var anchorColumn = new string(' ', 8 + receiver.Length);

        await VerifyStatementUnderBothLineEndings($"{receiver}?{{|RH5111:.B\n          .C =\n            5|}};",
                                                  $"{receiver}?.B\n{anchorColumn}.C = 5;");
    }

    /// <summary>
    /// Verifies that a comment inside an assignment behind a conditional access, on a line in which the fix would write a
    /// missing space or that it would join, withholds the fix
    /// </summary>
    /// <param name="statement">The statement, with the assignment marked</param>
    /// <param name="fixedStatement">The fixed statement</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("a/* c */?{|RH5111:.B[0/* i */]\n          .C =\n            5|};",
             "a/* c */?.B[0 /* i */]\n                .C = 5;",
             DisplayName = "Comments in front of and inside the assignment")]
    [DataRow("a/* c */?{|RH5111:.B\n          .C =\n            1/* i */ + N(1,\n              2)|};",
             "a/* c */?.B\n                .C = 1 /* i */ + N(1,\n                                   2);",
             DisplayName = "Wrapped member and wrapped argument")]
    [DataRow("a?{|RH5111:.B[0/* i */]\n          .C =\n            5|};",
             "a?.B[0 /* i */]\n         .C = 5;",
             DisplayName = "Comment inside the assignment alone")]
    [Requirement("SHARED-FIX-017")]
    public async Task ACommentInsideTheAssignmentOnALineTheFixWouldChangeWithholdsTheFix(string statement, string fixedStatement)
    {
        const string source = """
                              class A
                              {
                                  public A B { get; set; }

                                  public int C { get; set; }

                                  public A this[int i] => null;
                              }

                              class T
                              {
                                  void M(A a)
                                  {
                                      a?{|RH5111:.B[0/* i */]
                                        .C =
                                          5|};
                                      a?{|RH5111:.B.C =
                                          1/* i */ + N(1,
                                            2)|};
                                  }

                                  int N(int x, int y)
                                  {
                                      return x + y;
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that the fix lays out the assignment as in place when no space is missing between the assignment and the start
    /// of its chain, or when no line of the assignment is aligned to code in front of it
    /// </summary>
    /// <param name="statement">The statement, with the assignment marked</param>
    /// <param name="fixedStatement">The fixed statement</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-006")]
    [Requirement("FMT-PIPE-017")]
    [DataRow("a /* c */?{|RH5111:.B\n          .C =\n            5|};",
             "a /* c */?.B\n                 .C = 5;",
             DisplayName = "Space written")]
    [DataRow("/* c */a?{|RH5111:.B\n          .C =\n            5|};",
             "/* c */a?.B\n                .C = 5;",
             DisplayName = "Comment in front of the chain")]
    public async Task VerifyFixKeepsTheLayoutBesideACommentThatMovesNoAnchor(string statement, string fixedStatement)
    {
        await VerifyStatementUnderBothLineEndings(statement, fixedStatement);
    }

    /// <summary>
    /// Verifies the spec example: the fix puts the wrapped member of a compound assignment behind a conditional access, and of an assignment that is the value of a
    /// declaration's <c>=</c>, under the anchor, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleFixLaysOutACompoundAssignmentAndAnAssignmentThatIsTheValueOfADeclaration(string endOfLine)
    {
        const string testData = """
                                class A
                                {
                                    public A B;
                                    public int C;
                                }

                                class D
                                {
                                    void M(A a)
                                    {
                                        a?{|RH5111:.B
                                          .C +=
                                            5|};
                                        var b = a?{|RH5111:.B
                                          .C =
                                            5|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 class A
                                 {
                                     public A B;
                                     public int C;
                                 }

                                 class D
                                 {
                                     void M(A a)
                                     {
                                         a?.B
                                          .C += 5;
                                         var b = a?.B
                                                  .C = 5;
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix of a compound assignment, and of an assignment that is the value of a declaration's <c>=</c>, keeps the assignment's first token behind the <c>?</c>
    /// on its line and in its column, also where that token starts a line, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task FixOfAnAssignmentThatStartsBehindAConditionalAccessKeepsItsFirstTokenInPlace(string endOfLine)
    {
        const string testData = """
                                class A
                                {
                                    public A B;
                                    public int[] L;
                                    public int F;
                                }

                                class D
                                {
                                    void M(A c)
                                    {
                                        c?{|RH5111:.F
                                            += 1|};
                                        c?{|RH5111:.L[0]
                                            += 1|};
                                        var a2 = c?{|RH5111:.B
                                            .F =
                                            5|};
                                        var a3 = c?.B?
                                            {|RH5111:.F +=
                                            5|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 class A
                                 {
                                     public A B;
                                     public int[] L;
                                     public int F;
                                 }

                                 class D
                                 {
                                     void M(A c)
                                     {
                                         c?.F += 1;
                                         c?.L[0] += 1;
                                         var a2 = c?.B
                                                   .F = 5;
                                         var a3 = c?.B?
                                             .F += 5;
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the diagnostic marked in a statement and the exact fix result under LF and under CRLF
    /// </summary>
    /// <param name="statement">The statement with LF line endings, with markup for the diagnostic</param>
    /// <param name="fixedStatement">The fixed statement with LF line endings</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyStatementUnderBothLineEndings(string statement, string fixedStatement)
    {
        const string document = """
                                class A
                                {
                                    public A B { get; set; }

                                    public int C { get; set; }

                                    public A this[int i] => null;

                                    public A this[int i, int j] => null;

                                    public static A operator +(A x, A y)
                                    {
                                        return x;
                                    }
                                }

                                class T
                                {
                                    void M(A a, A[] v)
                                    {
                                        $statement$
                                    }

                                    int N(int x, int y)
                                    {
                                        return x + y;
                                    }
                                }
                                """;

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyCodeFixWithEndOfLine(document.Replace("$statement$", statement),
                                             document.Replace("$statement$", fixedStatement),
                                             endOfLine);
        }
    }

    /// <summary>
    /// Verifies the one diagnostic marked in the source and the fix result under LF and under CRLF
    /// </summary>
    /// <param name="testData">The source with LF line endings</param>
    /// <param name="fixedData">The fixed source with LF line endings</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyUnderBothLineEndings(string testData, string fixedData)
    {
        await Verify(testData, fixedData, Diagnostics(RH5111AssignmentsMustHaveProperLineBreaksAnalyzer.DiagnosticId, MessageFormat));
        await Verify(NormalizeToCarriageReturnLineFeed(testData),
                     NormalizeToCarriageReturnLineFeed(fixedData),
                     Diagnostics(RH5111AssignmentsMustHaveProperLineBreaksAnalyzer.DiagnosticId, MessageFormat));
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Verifies that the fix puts the wrapped member under the <c>?</c> of the written line, under both line endings
    /// </summary>
    /// <param name="receiver">The code in front of the <c>?</c></param>
    /// <param name="link">The link behind the <c>?</c></param>
    /// <param name="wrappedLink">The assigned member on its own line</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyFixAlignsAWrappedMemberUnderTheAnchor(string receiver, string link, string wrappedLink)
    {
        var anchorColumn = new string(' ', 8 + receiver.Length);

        await VerifyStatementUnderBothLineEndings($"{receiver}?{{|RH5111:{link}\n          {wrappedLink} =\n            5|}};",
                                                  $"{receiver}?{link}\n{anchorColumn}{wrappedLink} = 5;");
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                namespace TestNamespace
                                {
                                    class TestClass
                                    {
                                        public void TestMethod()
                                        {
                                            int {|#0:first
                                                = 1|}, {|#1:second
                                                = 2|};
                                        }
                                    }
                                }
                                """;

        const string fixedData = """
                                 namespace TestNamespace
                                 {
                                     class TestClass
                                     {
                                         public void TestMethod()
                                         {
                                             int first = 1, second = 2;
                                         }
                                     }
                                 }
                                 """;

        // Verifies that Fix All converges for multiple declarators in the same declaration
        return new FixAllScenario(testData,
                                  fixedData,
                                  Diagnostics(RH5111AssignmentsMustHaveProperLineBreaksAnalyzer.DiagnosticId, MessageFormat, 2),
                                  static config => config.NumberOfFixAllIterations = 1);
    }

    #endregion // BatchCodeFixTestsBase
}