using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Spacing;
using Reihitsu.Analyzer.Rules.Spacing;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH6021ColonsMustBeSpacedCorrectlyAnalyzer"/> and <see cref="RH6021ColonsMustBeSpacedCorrectlyCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH6021ColonsMustBeSpacedCorrectlyAnalyzerTests : BatchCodeFixTestsBase<RH6021ColonsMustBeSpacedCorrectlyAnalyzer, RH6021ColonsMustBeSpacedCorrectlyCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that clean code does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6021-002")]
    public async Task VerifyNoDiagnosticsWhenCodeIsClean()
    {
        const string testData = """
                                internal class TestClass : System.IDisposable
                                {
                                    public void Dispose()
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the issue is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6021-001")]
    [Requirement("RH6021-003")]
    [Requirement("RH6021-004")]
    public async Task VerifyIssueIsDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass{|#0::|}System.IDisposable
                                {
                                    public void Dispose()
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass : System.IDisposable
                                 {
                                     public void Dispose()
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH6021ColonsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a constructor initializer colon without spaces is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6021-001")]
    [Requirement("RH6021-004")]
    public async Task VerifyConstructorInitializerColonIsDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    public TestClass()
                                    {
                                    }

                                    public TestClass(int value){|#0::|}this()
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     public TestClass()
                                     {
                                     }

                                     public TestClass(int value) : this()
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH6021ColonsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a base list colon that starts a continuation line is not flagged, because the formatter leaves
    /// the layout of the line boundary to the indentation handling
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6021-002")]
    public async Task VerifyBaseListColonOnContinuationLineIsNotFlagged()
    {
        const string testData = """
                                internal class TestClass
                                    : System.IDisposable
                                {
                                    public void Dispose()
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a constructor initializer colon that starts a continuation line is not flagged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6021-002")]
    public async Task VerifyConstructorInitializerColonOnContinuationLineIsNotFlagged()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    public TestClass()
                                    {
                                    }

                                    public TestClass(int value)
                                        : this()
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that only the flagged same-line side is fixed when the other side of the colon starts a
    /// continuation line, so the line break is not joined onto one line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6021-001")]
    [Requirement("RH6021-004")]
    public async Task VerifyOnlyMissingTrailingSpaceIsFixedWhenLeadingSideIsLineBroken()
    {
        const string testData = """
                                internal class TestClass
                                    {|#0::|}System.IDisposable
                                {
                                    public void Dispose()
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                     : System.IDisposable
                                 {
                                     public void Dispose()
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH6021ColonsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that only the flagged same-line side is fixed when the other side of the colon ends a
    /// continuation line, so the line break after the colon is not joined onto one line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6021-001")]
    [Requirement("RH6021-004")]
    public async Task VerifyOnlyMissingLeadingSpaceIsFixedWhenTrailingSideIsLineBroken()
    {
        const string testData = """
                                internal class TestClass{|#0::|}
                                    System.IDisposable
                                {
                                    public void Dispose()
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass :
                                     System.IDisposable
                                 {
                                     public void Dispose()
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH6021ColonsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that no fix is offered when both sides of the colon are already spaced, exercising the
    /// defensive branch that guards against an otherwise unreachable no-op edit
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyNoActionIsOfferedWhenBothSidesAreAlreadySpaced()
    {
        const string testData = """
                                internal class TestClass : System.IDisposable
                                {
                                    public void Dispose()
                                    {
                                    }
                                }
                                """;

        var actions = await GetCodeFixActionsAsync(testData,
                                                   RH6021ColonsMustBeSpacedCorrectlyAnalyzer.DiagnosticId,
                                                   root => root.DescendantTokens()
                                                               .Single(token => token.IsKind(SyntaxKind.ColonToken))
                                                               .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifies that a preprocessor directive sitting on the line-broken side of the colon survives the fix,
    /// instead of being deleted along with the joined line break
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6021-004")]
    public async Task VerifyDirectiveOnLineBrokenSideSurvivesFix()
    {
        const string testData = """
                                internal class TestClass
                                #if NET5_0
                                    :System.IDisposable
                                #endif
                                {
                                    public void Dispose()
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 #if NET5_0
                                     : System.IDisposable
                                 #endif
                                 {
                                     public void Dispose()
                                     {
                                     }
                                 }
                                 """;

        var fixedSource = await ApplyCodeFixAsync(NormalizeToCarriageReturnLineFeed(testData), "NET5_0");

        Assert.AreEqual(NormalizeToCarriageReturnLineFeed(fixedData), fixedSource);
    }

    /// <summary>
    /// Verifies that a comment sitting on the untouched line-broken side of the colon survives the fix,
    /// because the replacement span never reaches across the line break to the leading side
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6021-004")]
    [Requirement("RH6021-005")]
    [Requirement("SHARED-GAP-001")]
    public async Task VerifyCommentOnLineBrokenSideSurvivesFix()
    {
        const string testData = """
                                internal class TestClass // keep this comment
                                    {|#0::|}System.IDisposable
                                {
                                    public void Dispose()
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass // keep this comment
                                     : System.IDisposable
                                 {
                                     public void Dispose()
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH6021ColonsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that no base-list or constructor-initializer colon is reported for a side on which a comment stands next to it,
    /// with no whitespace, one space, or a tab next to the colon
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6021-001")]
    [Requirement("RH6021-002")]
    [Requirement("SHARED-SPACING-001")]
    public async Task VerifySidesWithACommentAreNotReported()
    {
        const string testData = """
                                class B
                                {
                                    public B()
                                    {
                                    }

                                    public B(int a)
                                    {
                                    }
                                }

                                class C :/* c */ B
                                {
                                }

                                class D /* c */: B
                                {
                                }

                                class E/* c */:/* c */B
                                {
                                }

                                class F : /* c */B
                                {
                                }

                                class G /* c */→:→/* c */ B
                                {
                                    public G()/* c */:/* c */base(1)
                                    {
                                    }

                                    public G(int a) /* c */: /* c */this()
                                    {
                                    }
                                }
                                """;

        await Verify(ExpandWhitespaceMarkers(testData));
    }

    /// <summary>
    /// Verifies that a base-list colon of a class, enum, record with a primary constructor, or struct, and a
    /// constructor-initializer colon, is reported once when a side has no whitespace or a tab next to the
    /// colon
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6021-001")]
    [Requirement("RH6021-003")]
    public async Task VerifyUnspacedBaseListAndConstructorInitializerColonsAreReported()
    {
        const string testData = """
                                interface I
                                {
                                }

                                class B
                                {
                                    public B()
                                    {
                                    }

                                    public B(int a)
                                    {
                                    }
                                }

                                class C{|RH6021::|}B
                                {
                                    public C(){|RH6021::|}base(1)
                                    {
                                    }

                                    public C(int a) {|RH6021::|}this()
                                    {
                                    }

                                    public C(long a){|RH6021::|} base()
                                    {
                                    }
                                }

                                class D→{|RH6021::|} B, I
                                {
                                }

                                enum F{|RH6021::|}byte
                                {
                                }

                                record R(int A){|RH6021::|}I;

                                struct S{|RH6021::|}I
                                {
                                }
                                """;

        await Verify(ExpandWhitespaceMarkers(testData));
    }

    /// <summary>
    /// Verifies that a colon with one space on each side, or a line break on one side and one space on the other, is
    /// not reported, and neither are the colons of a constraint, a conditional expression, a case label, or a named
    /// argument
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6021-002")]
    public async Task VerifySpacedOrLineBrokenColonsAndOtherColonsAreNotReported()
    {
        const string testData = """
                                class B
                                {
                                }

                                class C : B
                                {
                                }

                                class D
                                    : B
                                {
                                }

                                class E :
                                    B
                                {
                                }

                                class F<T> : B where T:class
                                {
                                    void M(int a)
                                    {
                                        _ = a > 0 ? a:1;

                                        switch (a)
                                        {
                                            case 1:
                                                break;
                                        }

                                        M(a:1);
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the fix puts one space on each reported side of the colon and leaves a line-broken side unchanged,
    /// including the comment on it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6021-001")]
    [Requirement("RH6021-004")]
    [Requirement("RH6021-005")]
    [Requirement("SHARED-GAP-001")]
    public async Task VerifyFixPutsOneSpaceOnEachReportedSide()
    {
        const string testData = """
                                class B
                                {
                                    public B()
                                    {
                                    }
                                }

                                class C{|RH6021::|}B
                                {
                                    public C(){|RH6021::|}base()
                                    {
                                    }
                                }

                                class D→{|RH6021::|} B
                                {
                                }

                                class E
                                    {|RH6021::|}B
                                {
                                }

                                class F{|RH6021::|}
                                    B
                                {
                                }

                                class G // note
                                    {|RH6021::|}B
                                {
                                }
                                """;
        const string fixedData = """
                                 class B
                                 {
                                     public B()
                                     {
                                     }
                                 }

                                 class C : B
                                 {
                                     public C() : base()
                                     {
                                     }
                                 }

                                 class D : B
                                 {
                                 }

                                 class E
                                     : B
                                 {
                                 }

                                 class F :
                                     B
                                 {
                                 }

                                 class G // note
                                     : B
                                 {
                                 }
                                 """;

        await Verify(ExpandWhitespaceMarkers(testData), fixedData);
    }

    /// <summary>
    /// Repeats <see cref="VerifyFixPutsOneSpaceOnEachReportedSide"/> with the source normalized to CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6021-001")]
    [Requirement("RH6021-004")]
    [Requirement("RH6021-005")]
    [Requirement("SHARED-GAP-001")]
    public async Task VerifyFixPutsOneSpaceOnEachReportedSideCarriageReturnLineFeed()
    {
        const string testData = """
                                class B
                                {
                                    public B()
                                    {
                                    }
                                }

                                class C{|RH6021::|}B
                                {
                                    public C(){|RH6021::|}base()
                                    {
                                    }
                                }

                                class D→{|RH6021::|} B
                                {
                                }

                                class E
                                    {|RH6021::|}B
                                {
                                }

                                class F{|RH6021::|}
                                    B
                                {
                                }

                                class G // note
                                    {|RH6021::|}B
                                {
                                }
                                """;
        const string fixedData = """
                                 class B
                                 {
                                     public B()
                                     {
                                     }
                                 }

                                 class C : B
                                 {
                                     public C() : base()
                                     {
                                     }
                                 }

                                 class D : B
                                 {
                                 }

                                 class E
                                     : B
                                 {
                                 }

                                 class F :
                                     B
                                 {
                                 }

                                 class G // note
                                     : B
                                 {
                                 }
                                 """;

        await Verify(NormalizeToCarriageReturnLineFeed(ExpandWhitespaceMarkers(testData)), NormalizeToCarriageReturnLineFeed(fixedData));
    }

    /// <summary>
    /// Verifies that a base-list or constructor-initializer colon with a comment on one side of its line and a missing space on
    /// the other is reported, and that the fix inserts the space only on the side without the comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH6021-005")]
    [Requirement("SHARED-SPACING-002")]
    public async Task VerifyFixCorrectsOnlyTheSideWithoutAComment(string endOfLine)
    {
        const string testData = """
                                class B
                                {
                                    public B()
                                    {
                                    }

                                    public B(int a)
                                    {
                                    }
                                }

                                class C{|RH6021::|}/* c */ B
                                {
                                }

                                class D /* c */{|RH6021::|}B
                                {
                                }

                                class E{|RH6021::|}/** c */ B
                                {
                                    public E()/* c */{|RH6021::|}base(1)
                                    {
                                    }

                                    public E(int a){|RH6021::|}/* c */this()
                                    {
                                    }
                                }

                                class F /** c */{|RH6021::|}B
                                {
                                }
                                """;
        const string fixedData = """
                                 class B
                                 {
                                     public B()
                                     {
                                     }

                                     public B(int a)
                                     {
                                     }
                                 }

                                 class C :/* c */ B
                                 {
                                 }

                                 class D /* c */: B
                                 {
                                 }

                                 class E :/** c */ B
                                 {
                                     public E()/* c */: base(1)
                                     {
                                     }

                                     public E(int a) :/* c */this()
                                     {
                                     }
                                 }

                                 class F /** c */: B
                                 {
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a base-list colon next to a comment that spans lines, starts the line, or ends it is reported for its other
    /// side only, and that the fix leaves the comment and the line break unchanged
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH6021-005")]
    [Requirement("SHARED-SPACING-002")]
    public async Task VerifyFixKeepsACommentThatSpansTheLineOfTheColon(string endOfLine)
    {
        const string testData = """
                                class B
                                {
                                    public B()
                                    {
                                    }

                                    public B(int a)
                                    {
                                    }
                                }

                                class C /* x
                                    y */{|RH6021::|}B
                                {
                                }

                                class D{|RH6021::|}/* x
                                    y */ B
                                {
                                }

                                class E
                                    /* c */{|RH6021::|}B
                                {
                                }

                                class F{|RH6021::|} // c
                                    B
                                {
                                }
                                """;
        const string fixedData = """
                                 class B
                                 {
                                     public B()
                                     {
                                     }

                                     public B(int a)
                                     {
                                     }
                                 }

                                 class C /* x
                                     y */: B
                                 {
                                 }

                                 class D :/* x
                                     y */ B
                                 {
                                 }

                                 class E
                                     /* c */: B
                                 {
                                 }

                                 class F : // c
                                     B
                                 {
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies a constructor-initializer colon that starts its line and is directly followed by a
    /// documentation comment written behind it, so both sides hold a line break, is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6021-002")]
    public async Task VerifyConstructorInitializerColonStartingItsLineAndFollowedByStrayDocumentationCommentIsNotReported()
    {
        const string testData = """
                                internal class B
                                {
                                    public B(int a)
                                    {
                                    }
                                }

                                internal class C : B
                                {
                                    public C()
                                        :/// x
                                    base(1)
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies a constructor-initializer colon with one space in front of it and a
    /// documentation comment directly behind it, which ends the line, is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6021-002")]
    public async Task VerifyConstructorInitializerColonWithOneSpaceBeforeAndStrayDocumentationCommentBehindIsNotReported()
    {
        const string testData = """
                                internal class B
                                {
                                    public B(int a)
                                    {
                                    }
                                }

                                internal class C : B
                                {
                                    public C() :/// x
                                        base(1)
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies a base-list colon with one space in front of it and a documentation comment
    /// directly behind it, which ends the line, is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6021-002")]
    public async Task VerifyBaseListColonFollowedByStrayDocumentationCommentIsNotReported()
    {
        const string testData = """
                                internal class B
                                {
                                }

                                internal class D :/// x
                                    B
                                {
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies a constructor-initializer colon in column 0 behind a documentation comment
    /// written behind the parameter list, so its leading side holds a line break, with one space behind it, is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6021-002")]
    public async Task VerifyColonInColumnZeroBehindStrayDocumentationCommentIsNotReported()
    {
        const string testData = """
                                internal class B
                                {
                                    public B(int a)
                                    {
                                    }
                                }

                                internal class C : B
                                {
                                    public C() /// x
                                : base(1)
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the control of the documentation-comment case: a constructor-initializer colon that starts its line and is directly followed by a
    /// single-line comment, so both sides hold a line break, is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyConstructorInitializerColonStartingItsLineAndFollowedBySingleLineCommentIsNotReported()
    {
        const string testData = """
                                internal class B
                                {
                                    public B(int a)
                                    {
                                    }
                                }

                                internal class C : B
                                {
                                    public C()
                                        :// x
                                    base(1)
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the control of the documentation-comment case: a constructor-initializer colon with one space in front of it and a
    /// single-line comment directly behind it, which ends the line, is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyConstructorInitializerColonWithOneSpaceBeforeAndSingleLineCommentBehindIsNotReported()
    {
        const string testData = """
                                internal class B
                                {
                                    public B(int a)
                                    {
                                    }
                                }

                                internal class C : B
                                {
                                    public C() :// x
                                        base(1)
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the control of the documentation-comment case: a base-list colon with one space in front of it and a single-line comment
    /// directly behind it, which ends the line, is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyBaseListColonFollowedBySingleLineCommentIsNotReported()
    {
        const string testData = """
                                internal class B
                                {
                                }

                                internal class D :// x
                                    B
                                {
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the control of the documentation-comment case: a constructor-initializer colon in column 0 behind a single-line comment
    /// written behind the parameter list, so its leading side holds a line break, with one space behind it, is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyColonInColumnZeroBehindSingleLineCommentIsNotReported()
    {
        const string testData = """
                                internal class B
                                {
                                    public B(int a)
                                    {
                                    }
                                }

                                internal class C : B
                                {
                                    public C() // x
                                : base(1)
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a constructor-initializer colon glued to the parameter list and directly followed by a documentation
    /// comment is reported for its leading side only, and that the fix inserts one space there and leaves the comment
    /// behind the colon
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6021-001")]
    [Requirement("RH6021-004")]
    public async Task VerifyOnlyLeadingSideIsFixedWhenStrayDocumentationCommentEndsTrailingSide()
    {
        const string testData = """
                                internal class B
                                {
                                    public B(int a)
                                    {
                                    }
                                }

                                internal class C : B
                                {
                                    public C(){|#0::|}/// x
                                        base(1)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class B
                                 {
                                     public B(int a)
                                     {
                                     }
                                 }

                                 internal class C : B
                                 {
                                     public C() :/// x
                                         base(1)
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH6021ColonsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                internal class TestClass{|#0::|}System.IDisposable
                                {
                                    public TestClass()
                                    {
                                    }

                                    public TestClass(int value){|#1::|}this()
                                    {
                                    }

                                    public void Dispose()
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass : System.IDisposable
                                 {
                                     public TestClass()
                                     {
                                     }

                                     public TestClass(int value) : this()
                                     {
                                     }

                                     public void Dispose()
                                     {
                                     }
                                 }
                                 """;

        // The base-list colon and the constructor-initializer colon each carry their own unspaced sides in the
        // same document; the fixes only rewrite their own colon's gaps, so the batch fixer converges in one pass
        return new FixAllScenario(testData,
                                  fixedData,
                                  Diagnostics(RH6021ColonsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}