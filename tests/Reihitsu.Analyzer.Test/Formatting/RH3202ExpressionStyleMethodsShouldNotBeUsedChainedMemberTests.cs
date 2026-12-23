using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Clarity;
using Reihitsu.Analyzer.Rules.Clarity;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH3202ExpressionStyleMethodsShouldNotBeUsedCodeFixProvider"/> on a method that starts on the
/// last line of the member in front of it, where the line on which that member's chain starts decides whether the fix gives
/// the method lines of its own and in which column
/// </summary>
[TestClass]
public class RH3202ExpressionStyleMethodsShouldNotBeUsedChainedMemberTests : BatchCodeFixTestsBase<RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzer, RH3202ExpressionStyleMethodsShouldNotBeUsedCodeFixProvider>
{
    #region Constants

    /// <summary>
    /// The specification example of three chained methods, each starting on the last line of the one in front of it
    /// </summary>
    private const string ChainedMethods = """
                                          class C
                                          {
                                              int P()
                                                  => 1; int Q()
                                                  => 2; int R() => 3;
                                          }
                                          """;

    /// <summary>
    /// The result of every order of the single fixes of <see cref="ChainedMethods"/>, and of Fix All
    /// </summary>
    private const string ChainedMethodsFixed = """
                                               class C
                                               {
                                                   int P()
                                                   {
                                                       return 1;
                                                   }
                                                   int Q()
                                                   {
                                                       return 2;
                                                   }
                                                   int R()
                                                   {
                                                       return 3;
                                                   }
                                               }
                                               """;

    #endregion // Constants

    #region Tests

    /// <summary>
    /// Verifies the specification example of the order of the single fixes: the fix on the middle method, applied first,
    /// gives it lines of its own in the column of the line where its chain starts and starts the method behind it on the
    /// next line, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task VerifySpecificationExampleOfTheFixOnTheMiddleChainedMethodAppliedFirst(string endOfLine)
    {
        const string expectedData = """
                                    class C
                                    {
                                        int P()
                                            => 1;
                                        int Q()
                                        {
                                            return 2;
                                        }
                                        int R() => 3;
                                    }
                                    """;

        var actual = await ApplyCodeFixesAtInOrderAsync(ConvertEndOfLine(ChainedMethods, endOfLine),
                                                        RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzer.DiagnosticId,
                                                        root => FindArrow(root, "Q").GetLocation());

        Assert.AreEqual(ConvertEndOfLine(expectedData, endOfLine), actual);
    }

    /// <summary>
    /// Verifies the specification example of the order of the single fixes: every order of the three single fixes gives the
    /// result of applying them in document order, which Fix All gives, under LF and CRLF
    /// </summary>
    /// <param name="order">The names of the methods in the order their fixes are applied</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("PQR", "\n")]
    [DataRow("PQR", "\r\n")]
    [DataRow("PRQ", "\n")]
    [DataRow("PRQ", "\r\n")]
    [DataRow("QPR", "\n")]
    [DataRow("QPR", "\r\n")]
    [DataRow("QRP", "\n")]
    [DataRow("QRP", "\r\n")]
    [DataRow("RPQ", "\n")]
    [DataRow("RPQ", "\r\n")]
    [DataRow("RQP", "\n")]
    [DataRow("RQP", "\r\n")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("SHARED-FIX-007")]
    public async Task VerifySpecificationExampleOfEveryOrderOfTheSingleFixesOfChainedMethods(string order, string endOfLine)
    {
        var actual = await ApplyCodeFixesAtInOrderAsync(ConvertEndOfLine(ChainedMethods, endOfLine),
                                                        RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzer.DiagnosticId,
                                                        order.Select(name => (System.Func<SyntaxNode, Location>)(root => FindArrow(root,
                                                                                                                                   name.ToString()).GetLocation()))
                                                             .ToArray());

        Assert.AreEqual(ConvertEndOfLine(ChainedMethodsFixed, endOfLine),
                        actual,
                        $"The fixes applied in the order {order} must give the result of Fix All.");

        await Verify(actual);
    }

    /// <summary>
    /// Verifies the specification example of a method behind the end of the members in front of it: the chain is followed
    /// back over two members to a line that begins with a member, so the method gets lines of its own in that line's column,
    /// the member behind it starts the next line, and the unreported member in front stays where it is, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task VerifySpecificationExampleOfAMethodBehindTheEndOfTheMembersInFrontOfIt(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int P
                                        => 1; int Q
                                        => 2; int R() {|RH3202:=> 3|}; int S => 4;
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int P
                                         => 1; int Q
                                         => 2;
                                     int R()
                                     {
                                         return 3;
                                     }
                                     int S => 4;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example of methods behind the closing brace of a sibling's body, behind the closing line
    /// of a sibling's raw string literal, and behind a member nested in a sibling: each chain starts on a line that begins
    /// with a member, so each method gets lines of its own in that line's column, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task VerifySpecificationExampleOfMethodsBehindABodyARawStringAndANestedMember(string endOfLine)
    {
        const string testCode = """"
                                class C
                                {
                                    void P()
                                    {
                                    } int Q() {|RH3202:=> 2|};

                                    string _s = """
                                        a
                                        """; int R() {|RH3202:=> 3|};

                                    class D
                                    {
                                        int _x; } int S() {|RH3202:=> 4|};
                                }
                                """";
        const string fixedCode = """"
                                 class C
                                 {
                                     void P()
                                     {
                                     }
                                     int Q()
                                     {
                                         return 2;
                                     }

                                     string _s = """
                                         a
                                         """;
                                     int R()
                                     {
                                         return 3;
                                     }

                                     class D
                                     {
                                         int _x; }
                                     int S()
                                     {
                                         return 4;
                                     }
                                 }
                                 """";

        await VerifyEachCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example of the other side: the chain is followed through a sibling to the header of a type
    /// written on one line, which is no member, so the members stay where they are and the method is laid out from its
    /// column, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task VerifySpecificationExampleOfAChainThatStartsOnTheHeaderOfATypeWrittenOnOneLine(string endOfLine)
    {
        const string testCode = """
                                class C { int P
                                    => 1; int Q() {|RH3202:=> 2|}; int R => 3; }
                                """;
        const string fixedCode = """
                                 class C { int P
                                     => 1; int Q()
                                           {
                                               return 2;
                                           } int R => 3; }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example of a method whose line begins with the tail of a comment that started on the line
    /// above behind a member: the token behind the tail is the method's own, so the line is not followed further, the
    /// members stay where they are, and the method is laid out from its column, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task VerifySpecificationExampleOfACommentTailInFrontOfTheMethodsOwnToken(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int _a; /* a
                                       b */ int Get() {|RH3202:=> _a|}; int _y;
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int _a; /* a
                                        b */ int Get()
                                             {
                                                 return _a;
                                             } int _y;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example across the comment-tail boundary: the token behind the tail belongs to the member
    /// in front, so the line is followed back to where that member's chain starts, and the method gets lines of its own in
    /// that line's column, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task VerifySpecificationExampleOfACommentTailInFrontOfATokenOfTheMemberInFront(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int _a; int P /* a
                                       b */ => 1; int Q() {|RH3202:=> 2|};
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int _a; int P /* a
                                        b */ => 1;
                                     int Q()
                                     {
                                         return 2;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a chain whose sibling starts on a line that begins with the tail of a comment ends there: the token behind
    /// the tail is the sibling's own first token, so that line does not begin with a member, the members stay where they
    /// are, and the method is laid out from its column, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixLeavesAMethodWhoseChainStartsOnALineThatBeginsWithACommentTail(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    /* x
                                       y */ int P
                                        => 1; int Q() {|RH3202:=> 2|};
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     /* x
                                        y */ int P
                                         => 1; int Q()
                                               {
                                                   return 2;
                                               }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a chain followed to a line that begins with the <c>where</c> clause of the containing type's header ends
    /// there, which is no member, so the members stay where they are and the method is laid out from its column, under LF and
    /// CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixLeavesAMethodWhoseChainStartsOnTheConstraintClauseOfTheContainingType(string endOfLine)
    {
        const string testCode = """
                                class C<T>
                                    where T : class { int P
                                        => 1; int Q() {|RH3202:=> 2|}; }
                                """;
        const string fixedCode = """
                                 class C<T>
                                     where T : class { int P
                                         => 1; int Q()
                                               {
                                                   return 2;
                                               } }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a method behind the closing brace of a sibling's accessor list that spans lines gets lines of its own in
    /// the column of the sibling's line, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixSeparatesAMethodBehindASiblingsAccessorListThatSpansLines(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int P { get;
                                        set; } int Q() {|RH3202:=> 2|};
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int P { get;
                                         set; }
                                     int Q()
                                     {
                                         return 2;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a method behind the continuation of a sibling's parameter list gets lines of its own in the column of the
    /// sibling's line, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixSeparatesAMethodBehindTheContinuationOfASiblingsParameterList(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void P(int a,
                                           int b) { } int Q() {|RH3202:=> 2|};
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void P(int a,
                                            int b) { }
                                     int Q()
                                     {
                                         return 2;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a method behind a sibling's constraint clause on a line of its own gets lines of its own in the column of
    /// the sibling's line: the clause lies inside the sibling, unlike the constraint clause of the containing type, under LF
    /// and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixSeparatesAMethodBehindASiblingsConstraintClause(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void P<T>()
                                        where T : class { } int Q() {|RH3202:=> 2|};
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void P<T>()
                                         where T : class { }
                                     int Q()
                                     {
                                         return 2;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a method behind the closing line of a sibling's interpolated verbatim string written in column 0 gets
    /// lines of its own in the column of the sibling's line, not in column 0, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixSeparatesAMethodBehindTheClosingLineOfASiblingsInterpolatedVerbatimString(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    string _s = $@"a
                                b"; int Get() {|RH3202:=> 1|};
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     string _s = $@"a
                                 b";
                                     int Get()
                                     {
                                         return 1;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a method behind the closing line of a sibling's interpolated raw string gets lines of its own in the
    /// column of the sibling's line, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixSeparatesAMethodBehindTheClosingLineOfASiblingsInterpolatedRawString(string endOfLine)
    {
        const string testCode = """"
                                class C
                                {
                                    string _s = $"""
                                        a
                                        """; int Get() {|RH3202:=> 1|};
                                }
                                """";
        const string fixedCode = """"
                                 class C
                                 {
                                     string _s = $"""
                                         a
                                         """;
                                     int Get()
                                     {
                                         return 1;
                                     }
                                 }
                                 """";

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a method behind the closing line of a sibling's UTF-8 raw string gets lines of its own in the column of
    /// the sibling's line, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixSeparatesAMethodBehindTheClosingLineOfASiblingsUtf8RawString(string endOfLine)
    {
        const string testCode = """"
                                class C
                                {
                                    static System.ReadOnlySpan<byte> S => """
                                        a
                                        """u8; int Get() {|RH3202:=> 1|};
                                }
                                """";
        const string fixedCode = """"
                                 class C
                                 {
                                     static System.ReadOnlySpan<byte> S => """
                                         a
                                         """u8;
                                     int Get()
                                     {
                                         return 1;
                                     }
                                 }
                                 """";

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a method behind a sibling's interpolated string whose hole spans lines gets lines of its own in the
    /// column of the sibling's line, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixSeparatesAMethodBehindASiblingsInterpolatedStringWhoseHoleSpansLines(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    string _s = $"{1 +
                                        2}"; int Get() {|RH3202:=> 1|};
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     string _s = $"{1 +
                                         2}";
                                     int Get()
                                     {
                                         return 1;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that where the line where the chain starts begins with a comment and then a member, the method gets lines of
    /// its own with the whitespace in front of the comment, not in the column of the member's first token, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixSeparatesAMethodWithTheWhitespaceInFrontOfACommentThatBeginsTheLineWhereTheChainStarts(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    /* c */ int P
                                        => 1; int Q() {|RH3202:=> 2|};
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     /* c */ int P
                                         => 1;
                                     int Q()
                                     {
                                         return 2;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that where the line where the chain starts is indented with a tab, the separated method starts with that tab,
    /// and its block is laid out from there as for a method separated on its own line, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixSeparatesAMethodWithTheTabThatIndentsTheLineWhereTheChainStarts(string endOfLine)
    {
        const string testCode = "class C\n{\n\tint P\n\t\t=> 1; int Q() {|RH3202:=> 2|};\n}";
        const string fixedCode = "class C\n{\n\tint P\n\t\t=> 1;\n\tint Q()\n {\n     return 2;\n }\n}";

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that where the sibling in front carries an attribute list on a line of its own, the line of its <c>[</c>
    /// decides the column, not the line of its type, which is indented differently, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixSeparatesAMethodInTheColumnOfTheAttributeListOfTheSiblingInFront(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    [Obsolete]
                                      int P
                                        => 1; int Q() {|RH3202:=> 2|};
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     [Obsolete]
                                       int P
                                         => 1;
                                     int Q()
                                     {
                                         return 2;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a method chained behind a member of an extension block gets lines of its own in the column of that
    /// member's line, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixSeparatesAChainedMethodInAnExtensionBlock(string endOfLine)
    {
        const string testCode = """
                                static class E
                                {
                                    extension(int i)
                                    {
                                        public int P
                                            => i; public int Q() {|RH3202:=> i|};
                                    }
                                }
                                """;
        const string fixedCode = """
                                 static class E
                                 {
                                     extension(int i)
                                     {
                                         public int P
                                             => i;
                                         public int Q()
                                         {
                                             return i;
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that an ordinary comment in the gap that the fix breaks on a chain stays behind the token in front of it,
    /// under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixSeparatesAChainedMethodAcrossACommentThatStaysBehindTheTokenInFront(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int P
                                        => 1; /* c */ int Q() {|RH3202:=> 2|};
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int P
                                         => 1; /* c */
                                     int Q()
                                     {
                                         return 2;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a documentation comment in the gap that the fix breaks on a chain starts the next line with the method it
    /// documents where the document is parsed with documentation comments, under LF and CRLF
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(DocumentationMode.Parse, "\n")]
    [DataRow(DocumentationMode.Parse, "\r\n")]
    [DataRow(DocumentationMode.Diagnose, "\n")]
    [DataRow(DocumentationMode.Diagnose, "\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixSeparatesAChainedMethodWithTheDocumentationCommentInFrontOfIt(DocumentationMode documentationMode, string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int P
                                        => 1; /** d */ int Q() {|RH3202:=> 2|};
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int P
                                         => 1;
                                     /** d */ int Q()
                                     {
                                         return 2;
                                     }
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testCode, endOfLine),
                     ConvertEndOfLine(fixedCode, endOfLine),
                     test => test.SolutionTransforms.Add((solution, projectId) => ApplyDocumentationModeToTestProject(solution,
                                                                                                                      projectId,
                                                                                                                      documentationMode)));
    }

    /// <summary>
    /// Verifies that a documentation comment in the gap that the fix breaks on a chain stays behind the token in front of it,
    /// as an ordinary comment does, where the document is parsed without documentation comments, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixSeparatesAChainedMethodBehindADocumentationCommentWithoutDocumentationParsing(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int P
                                        => 1; /** d */ int Q() {|RH3202:=> 2|};
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int P
                                         => 1; /** d */
                                     int Q()
                                     {
                                         return 2;
                                     }
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testCode, endOfLine),
                     ConvertEndOfLine(fixedCode, endOfLine),
                     test => test.SolutionTransforms.Add(ApplyDocumentationModeNoneToTestProject));
    }

    /// <summary>
    /// Verifies that a conditional directive between the first and the last line of the sibling in front does not end the
    /// chain: the line is followed by its tokens, not its trivia, so the method gets lines of its own in the column of the
    /// sibling's line, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixSeparatesAMethodBehindASiblingWithAConditionalDirectiveInsideIt(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int _a = Compute(1,
                                #if DEBUG
                                                     2
                                #else
                                                     3
                                #endif
                                                     ); int Get() {|RH3202:=> _a|};

                                    static int Compute(int a, int b)
                                    {
                                        return a;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int _a = Compute(1,
                                 #if DEBUG
                                                      2
                                 #else
                                                      3
                                 #endif
                                                      );
                                     int Get()
                                     {
                                         return _a;
                                     }

                                     static int Compute(int a, int b)
                                     {
                                         return a;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Finds the arrow clause of the method with the given name
    /// </summary>
    /// <param name="root">The root to search</param>
    /// <param name="name">The method's name</param>
    /// <returns>The arrow clause</returns>
    private static ArrowExpressionClauseSyntax FindArrow(SyntaxNode root, string name)
    {
        return root.DescendantNodes().OfType<MethodDeclarationSyntax>().Single(method => method.Identifier.ValueText == name).ExpressionBody;
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                class C
                                {
                                    int P()
                                        {|#0:=> 1|}; int Q()
                                        {|#1:=> 2|}; int R() {|#2:=> 3|};
                                }
                                """;

        // Verifies the specification example of the order of the single fixes: Fix All over the three chained methods gives,
        // in one iteration, the result of the single fixes in document order, which every other order gives as well
        return new FixAllScenario(testData.Replace("\r\n", "\n"),
                                  ChainedMethodsFixed.Replace("\r\n", "\n"),
                                  Diagnostics(RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat, 3),
                                  static config => config.NumberOfFixAllIterations = 1);
    }

    #endregion // BatchCodeFixTestsBase
}