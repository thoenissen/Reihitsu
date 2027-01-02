using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Testing;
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

                                class D{|RH6021::|} B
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

                                class D{|RH6021::|} B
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
    /// the other is reported for its other side only, and that the comment withholds the fix: a comment that RH5104 reports
    /// stands on a line that the fix would change, so the diagnostic is reported and no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH6021-005")]
    [Requirement("SHARED-SPACING-002")]
    [Requirement("SHARED-FIX-017")]
    public async Task VerifyACommentOnTheLineOfTheColonWithholdsTheFix(string endOfLine)
    {
        const string source = """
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

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a base-list colon next to a comment on a line of its own is reported for its other side only, and that the
    /// fix leaves the comment and the line break unchanged
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH6021-005")]
    [Requirement("SHARED-SPACING-002")]
    public async Task VerifyFixKeepsACommentOnTheLineNextToTheColon(string endOfLine)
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

                                class D{|RH6021::|}
                                    /* x
                                    y */
                                    B
                                {
                                }

                                class E
                                    /* c */
                                    {|RH6021::|}B
                                {
                                }

                                class F{|RH6021::|}
                                    // c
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

                                 class D :
                                     /* x
                                     y */
                                     B
                                 {
                                 }

                                 class E
                                     /* c */
                                     : B
                                 {
                                 }

                                 class F :
                                     // c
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
    /// comment is reported for its leading side only, and that the comment, which documents nothing, withholds the fix: a
    /// comment that RH5104 reports stands on a line that the fix would change, so the diagnostic is reported and no code fix is
    /// offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6021-001")]
    [Requirement("SHARED-FIX-017")]
    public async Task VerifyOnlyLeadingSideIsReportedWhenStrayDocumentationCommentEndsTrailingSide()
    {
        const string source = """
                              internal class B
                              {
                                  public B(int a)
                                  {
                                  }
                              }

                              internal class C : B
                              {
                                  public C(){|RH6021::|}/// x
                                      base(1)
                                  {
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that a colon is reported for more than one space on a side, for a tab that does not stand next to it, and behind a
    /// line break for the other side
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6021-001")]
    [Requirement("RH6021-003")]
    public async Task SpecExampleRepeatedSpacesAndATabAwayFromTheColonAreReported()
    {
        const string testData = """
                                class B
                                {
                                }

                                class E  {|RH6021::|}  B
                                {
                                    public E()  {|RH6021::|} base()
                                    {
                                    }
                                }

                                class F→ {|RH6021::|} B
                                {
                                }

                                class G
                                    {|RH6021::|}  B
                                {
                                }
                                """;

        await Verify(ExpandWhitespaceMarkers(testData));
    }

    /// <summary>
    /// Verifies that a colon with exactly one space, a line break, or a comment on each side is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6021-002")]
    public async Task SpecExampleOneSpaceALineBreakOrACommentOnEachSideIsNotReported()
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

                                class G :/* c */ B
                                {
                                }

                                class H /* c */: B
                                {
                                }

                                class I :  /* c */ B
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
    /// Verifies that a gap of repeated spaces or of other whitespace on either side of the colon is reported, and that the fix
    /// writes exactly one space for the whole gap, under LF and CRLF
    /// </summary>
    /// <param name="gapInFront">The whitespace in front of the colon</param>
    /// <param name="gapBehind">The whitespace behind the colon</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("  ", " ", DisplayName = "Two spaces in front")]
    [DataRow(" ", "  ", DisplayName = "Two spaces behind")]
    [DataRow("  ", "", DisplayName = "Two spaces in front and none behind")]
    [DataRow("\f", " ", DisplayName = "Form feed in front")]
    [DataRow("\f ", " ", DisplayName = "Form feed and a space in front")]
    [DataRow("\u00A0 ", " ", DisplayName = "No-break space and a space in front")]
    [DataRow(" \f", " ", DisplayName = "Space and a form feed in front")]
    [DataRow(" ", " \u00A0", DisplayName = "Space and a no-break space behind")]
    [DataRow(" ", "\f ", DisplayName = "Form feed and a space behind")]
    [DataRow("\u2003 ", " \u2003", DisplayName = "Other whitespace on both sides")]
    [Requirement("RH6021-001")]
    [Requirement("RH6021-004")]
    public async Task AGapOtherThanOneSpaceIsReportedAndBecomesOneSpace(string gapInFront, string gapBehind)
    {
        var source = $$"""
                       class B;

                       class C{{gapInFront}}{|RH6021::|}{{gapBehind}}B;
                       """;
        const string fixedSource = """
                                   class B;

                                   class C : B;
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, "\n");
        await VerifyCodeFixWithEndOfLine(source, fixedSource, "\r\n");
    }

    /// <summary>
    /// Verifies that a tab anywhere in the gap on either side of the colon is reported, and that no fix is offered while it stands
    /// </summary>
    /// <param name="gapInFront">The whitespace in front of the colon, with <c>→</c> for each tab and <c>·</c> for each space</param>
    /// <param name="gapBehind">The whitespace behind the colon, written alike</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("·→", "·", DisplayName = "Space and a tab in front")]
    [DataRow("→·", "·", DisplayName = "Tab and a space in front")]
    [DataRow("·", "→", DisplayName = "Tab behind")]
    [DataRow("·", "·→", DisplayName = "Space and a tab behind")]
    [DataRow("·", "→·", DisplayName = "Tab and a space behind")]
    [Requirement("RH6021-001")]
    [Requirement("RH6021-004")]
    [Requirement("SHARED-FIX-015")]
    public async Task ATabAnywhereInAGapIsReportedAndWithholdsTheFix(string gapInFront, string gapBehind)
    {
        var source = $$"""
                       class B;

                       class C{{gapInFront}}{|RH6021::|}{{gapBehind}}B;
                       """;

        await VerifyNoCodeFixIsOffered(ExpandWhitespaceMarkers(source));
    }

    /// <summary>
    /// Verifies that two spaces on each side of the colon are reported in every kind of declaration that has one, and that the fix
    /// leaves one on each side
    /// </summary>
    /// <param name="code">The declaration, with <c>@</c> for the colon and the gaps next to it</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("interface I; struct S@I;", DisplayName = "Struct")]
    [DataRow("interface I; interface J@I;", DisplayName = "Interface")]
    [DataRow("record B; record R(int A)@B;", DisplayName = "Record")]
    [DataRow("interface I; record struct R(int A)@I;", DisplayName = "Record struct")]
    [DataRow("enum E@byte { A }", DisplayName = "Enum")]
    [DataRow("class B(int a); class C(int a)@B(a);", DisplayName = "Primary constructor with base arguments")]
    [DataRow("class C { C()@base() { } }", DisplayName = "Base initializer")]
    [DataRow("class C { C() { } C(int a)@this() { } }", DisplayName = "This initializer")]
    [DataRow("class B; class C<T>@B where T:class;", DisplayName = "Base list in front of a constraint")]
    [DataRow("interface I; interface J; class B; class C@B, I, J;", DisplayName = "Base list with three types")]
    [Requirement("RH6021-001")]
    [Requirement("RH6021-004")]
    public async Task TwoSpacesAreReportedAndFixedInEveryKindOfDeclaration(string code)
    {
        await Verify(code.Replace("@", "  {|RH6021::|}  "), code.Replace("@", " : "));
    }

    /// <summary>
    /// Verifies that whitespace that ends the line of the colon, or the line in front of it, is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6021-002")]
    public async Task WhitespaceInFrontOfALineBreakIsNotReported()
    {
        const string testData = """
                                class B;

                                class C :··
                                    B;

                                class D··
                                    : B;

                                class E :→
                                    B;
                                """;

        await Verify(ExpandWhitespaceMarkers(testData));
    }

    /// <summary>
    /// Verifies that a colon with a comment in front of it and two spaces on each side is reported for the side behind it only, and
    /// that the comment on its line withholds the fix, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH6021-001")]
    [Requirement("SHARED-SPACING-002")]
    [Requirement("SHARED-FIX-017")]
    public async Task OnlyTheSideWithoutTheCommentIsReportedForRepeatedSpaces(string endOfLine)
    {
        const string source = """
                              class B;

                              class C /* c */  {|RH6021::|}  B;

                              class D /* c */  : B;
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that the fix puts one space on each reported side and leaves a side with a line break unchanged, one after the other
    /// and with Fix All, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH6021-004")]
    public async Task SpecExampleTheFixPutsOneSpaceOnEachReportedSide(string endOfLine)
    {
        const string source = """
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

                              class D{|RH6021::|} B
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

                              class I  {|RH6021::|}  B
                              {
                              }

                              class J {|RH6021::|}   B
                              {
                              }

                              class K
                                  {|RH6021::|}  B
                              {
                              }
                              """;
        const string fixedSource = """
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

                                   class I : B
                                   {
                                   }

                                   class J : B
                                   {
                                   }

                                   class K
                                       : B
                                   {
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a tab in front of the colon withholds the fix, and that the fix leaves one space once the tab is replaced with
    /// four spaces, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH6021-001")]
    [Requirement("RH6021-004")]
    [Requirement("SHARED-FIX-015")]
    public async Task SpecExampleATabWithholdsTheFixUntilItIsReplaced(string endOfLine)
    {
        const string source = """
                              class B
                              {
                              }

                              class F→ {|RH6021::|} B
                              {
                              }
                              """;
        const string fixedSource = """
                                   class B
                                   {
                                   }

                                   class F : B
                                   {
                                   }
                                   """;

        await VerifyNoCodeFixIsOffered(ExpandWhitespaceMarkers(ConvertEndOfLine(source, endOfLine)));
        await VerifyCodeFixWithEndOfLine(source.Replace("→", "    "), fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that the side behind the colon of a base list does not count when the file ends directly behind the colon
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6021-002")]
    public async Task SpecExampleASpacedColonAtTheEndOfTheFileIsNotReported()
    {
        await Verify("class D :", test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that the colon of a base list at the end of the file is reported for a missing space in front of it,
    /// and that the fix writes nothing behind the colon
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6021-002")]
    [Requirement("RH6021-004")]
    public async Task SpecExampleTheFixWritesNothingBehindAColonAtTheEndOfTheFile()
    {
        await Verify("class D{|RH6021::|}",
                     "class D :",
                     test => test.CompilerDiagnostics = CompilerDiagnostics.None);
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