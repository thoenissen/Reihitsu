using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Spacing;
using Reihitsu.Analyzer.Rules.Spacing;
using Reihitsu.Analyzer.Test.Base;
using Reihitsu.Analyzer.Test.Verifiers;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH6016MemberAccessSymbolsMustBeSpacedCorrectlyAnalyzer"/> and <see cref="RH6016MemberAccessSymbolsMustBeSpacedCorrectlyCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH6016MemberAccessSymbolsMustBeSpacedCorrectlyAnalyzerTests : BatchCodeFixTestsBase<RH6016MemberAccessSymbolsMustBeSpacedCorrectlyAnalyzer, RH6016MemberAccessSymbolsMustBeSpacedCorrectlyCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that one Fix All application corrects a conditional access with whitespace in front of and behind its question mark and in front of its dot
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-002")]
    public async Task FixAllCorrectsAConditionalAccessWithSpacesOnBothSidesOfTheQuestionMarkInOnePass()
    {
        const string source = """
                              internal class TestClass
                              {
                                  void Method(string s)
                                  {
                                      _ = s {|RH6016:?|} {|RH6016:.|} Length;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   internal class TestClass
                                   {
                                       void Method(string s)
                                       {
                                           _ = s?.Length;
                                       }
                                   }
                                   """;

        await Verify(source, fixedSource, static test => test.NumberOfFixAllIterations = 1);
    }

    /// <summary>
    /// Verifies that clean code does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6016-002")]
    public async Task VerifyNoDiagnosticsWhenCodeIsClean()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        _ = string.Empty;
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
    [Requirement("RH6016-001")]
    [Requirement("RH6016-003")]
    [Requirement("RH6016-004")]
    public async Task VerifyIssueIsDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        _ = string {|#0:.|}Empty;
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method()
                                     {
                                         _ = string.Empty;
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH6016MemberAccessSymbolsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that wrapped method chains do not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6016-002")]
    public async Task VerifyMethodChainsDoNotProduceDiagnostics()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    TestClass Foo1()
                                    {
                                        return this;
                                    }

                                    TestClass Foo2()
                                    {
                                        return this;
                                    }

                                    void Method(TestClass value)
                                    {
                                        _ = value.Foo1()
                                                 .Foo2();
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that only the flagged same-line trailing space is removed when the dot starts a continuation
    /// line, so the line break on the leading side is not joined onto one line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6016-001")]
    [Requirement("RH6016-004")]
    public async Task VerifyOnlyExtraneousTrailingSpaceIsRemovedWhenLeadingSideIsLineBroken()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    TestClass Foo1()
                                    {
                                        return this;
                                    }

                                    void Method(TestClass value)
                                    {
                                        _ = value
                                            {|#0:.|} Foo1();
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     TestClass Foo1()
                                     {
                                         return this;
                                     }

                                     void Method(TestClass value)
                                     {
                                         _ = value
                                             .Foo1();
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH6016MemberAccessSymbolsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that only the flagged same-line side is fixed when the other side of the dot starts a
    /// continuation line, so the line break after the dot is not joined onto one line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6016-001")]
    [Requirement("RH6016-004")]
    public async Task VerifyOnlyExtraneousLeadingSpaceIsRemovedWhenTrailingSideIsLineBroken()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    TestClass Foo1()
                                    {
                                        return this;
                                    }

                                    void Method(TestClass value)
                                    {
                                        _ = value {|#0:.|}
                                            Foo1();
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     TestClass Foo1()
                                     {
                                         return this;
                                     }

                                     void Method(TestClass value)
                                     {
                                         _ = value.
                                             Foo1();
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH6016MemberAccessSymbolsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that no fix is offered when neither side of the dot carries an extraneous space, exercising
    /// the defensive branch that guards against an otherwise unreachable no-op edit
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyNoActionIsOfferedWhenNeitherSideHasExtraSpace()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        _ = string.Empty;
                                    }
                                }
                                """;

        var actions = await GetCodeFixActionsAsync(testData,
                                                   RH6016MemberAccessSymbolsMustBeSpacedCorrectlyAnalyzer.DiagnosticId,
                                                   root => root.DescendantTokens().Single(token => token.IsKind(SyntaxKind.DotToken)).GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifies that a preprocessor directive sitting on the line-broken side of the dot survives the fix,
    /// instead of being deleted along with the joined line break
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6016-004")]
    public async Task VerifyDirectiveOnLineBrokenSideSurvivesFix()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    TestClass Foo1()
                                    {
                                        return this;
                                    }

                                    void Method(TestClass value)
                                    {
                                        _ = value
                                #if FEATURE
                                            . Foo1();
                                #endif
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     TestClass Foo1()
                                     {
                                         return this;
                                     }

                                     void Method(TestClass value)
                                     {
                                         _ = value
                                 #if FEATURE
                                             .Foo1();
                                 #endif
                                     }
                                 }
                                 """;

        var fixedSource = await ApplyCodeFixAsync(NormalizeToCarriageReturnLineFeed(testData), "FEATURE");

        Assert.AreEqual(NormalizeToCarriageReturnLineFeed(fixedData), fixedSource);
    }

    /// <summary>
    /// Verifies that a comment sitting on the untouched line-broken side of the dot survives the fix,
    /// because the replacement span never reaches across the line break to the leading side
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6016-004")]
    [Requirement("RH6016-005")]
    [Requirement("SHARED-GAP-001")]
    public async Task VerifyCommentOnLineBrokenSideSurvivesFix()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    TestClass Foo1()
                                    {
                                        return this;
                                    }

                                    void Method(TestClass value)
                                    {
                                        _ = value // keep this comment
                                            {|#0:.|} Foo1();
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     TestClass Foo1()
                                     {
                                         return this;
                                     }

                                     void Method(TestClass value)
                                     {
                                         _ = value // keep this comment
                                             .Foo1();
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH6016MemberAccessSymbolsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that no member-access symbol is reported for a side on which a comment stands on its line, with whitespace in
    /// front of the comment, behind it, or on both sides, and with a comment on one or on both sides of the symbol
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6016-001")]
    [Requirement("RH6016-002")]
    [Requirement("SHARED-SPACING-001")]
    public async Task VerifySidesWithACommentAreNotReported()
    {
        const string testData = """
                                unsafe class C
                                {
                                    void M(string s, int[] v, S* p)
                                    {
                                        _ = s /* c */.Length;
                                        _ = s /* c */ .Length;
                                        _ = s. /* c */ Length;
                                        _ = s /* c */ . /* c */ Length;
                                        _ = s /* c */ ?.Length;
                                        _ = s /* c */ ? /* c */ . /* c */ Length;
                                        _ = v /* c */ ? /* c */ [0];
                                        _ = p /* c */ -> /* c */ X;
                                    }
                                }

                                struct S
                                {
                                    public int X;
                                }
                                """;

        await Verify(testData, static test => test.SolutionTransforms.Add(ApplyAllowUnsafeToTestProject));
    }

    /// <summary>
    /// Verifies that a space in front of a conditional access operator is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6016-001")]
    [Requirement("RH6016-003")]
    [Requirement("RH6016-004")]
    public async Task VerifyConditionalAccessLeadingSpaceIsDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(string value)
                                    {
                                        _ = value {|#0:?|}.Length;
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method(string value)
                                     {
                                         _ = value?.Length;
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH6016MemberAccessSymbolsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a spaced conditional access reports its question mark and its dot separately, and that
    /// applying both fixes tightens the whole operator
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6016-001")]
    [Requirement("RH6016-003")]
    [Requirement("RH6016-004")]
    public async Task VerifySpacedConditionalAccessReportsBothSymbolsAndIsFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(string value)
                                    {
                                        _ = value {|#0:?|}{|#1:.|} Length;
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method(string value)
                                     {
                                         _ = value?.Length;
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH6016MemberAccessSymbolsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies that a space in front of a conditional element access is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6016-001")]
    [Requirement("RH6016-004")]
    public async Task VerifyConditionalElementAccessLeadingSpaceIsDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(int[] values)
                                    {
                                        _ = values {|#0:?|}[0];
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method(int[] values)
                                     {
                                         _ = values?[0];
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH6016MemberAccessSymbolsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that spaces around a pointer member access are detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6016-001")]
    [Requirement("RH6016-004")]
    public async Task VerifyPointerMemberAccessSpacesAreDetectedAndFixed()
    {
        const string testData = """
                                internal unsafe class TestClass
                                {
                                    private struct Data
                                    {
                                        public int Value;
                                    }

                                    private int Method(Data* pointer)
                                    {
                                        return pointer {|#0:->|} Value;
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal unsafe class TestClass
                                 {
                                     private struct Data
                                     {
                                         public int Value;
                                     }

                                     private int Method(Data* pointer)
                                     {
                                         return pointer->Value;
                                     }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     AllowUnsafe,
                     Diagnostics(RH6016MemberAccessSymbolsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a tight conditional access does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6016-002")]
    public async Task VerifyTightConditionalAccessDoesNotProduceDiagnostics()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(string value, int[] values)
                                    {
                                        _ = value?.Length;
                                        _ = values?[0];
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the question mark of a conditional expression does not produce diagnostics, although it
    /// carries the same token kind as the conditional access operator
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6016-002")]
    public async Task VerifyTernaryQuestionMarkDoesNotProduceDiagnostics()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(bool flag)
                                    {
                                        _ = flag ? 1 : 2;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the question mark of a nullable type does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6016-002")]
    public async Task VerifyNullableTypeQuestionMarkDoesNotProduceDiagnostics()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        int? value = null;

                                        _ = value;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a conditional access chain broken across lines does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6016-002")]
    public async Task VerifyLineBrokenConditionalAccessDoesNotProduceDiagnostics()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(string value)
                                    {
                                        _ = value
                                            ?.Trim()
                                            ?.Length;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that whitespace on the same line next to the dot of a member access, a qualified name in a
    /// <c>using</c> directive, a namespace, or a <c>global::</c> name, an extended property pattern, the <c>?</c> of a
    /// conditional access, and <c>-&gt;</c> is reported once per symbol, also inside an interpolation hole
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6016-001")]
    [Requirement("RH6016-003")]
    public async Task VerifyWhitespaceNextToEveryMemberAccessSymbolIsReported()
    {
        const string testData = """
                                using System {|RH6016:.|} Text;

                                namespace N {|RH6016:.|} M;

                                class C
                                {
                                    string _t = "";

                                    unsafe void M(string s, int[] v, S* p)
                                    {
                                        _ = string {|RH6016:.|}Empty;
                                        _ = string{|RH6016:.|} Empty;
                                        _ = s→{|RH6016:.|}Length;
                                        _ = s {|RH6016:?|}.Length;
                                        _ = s?{|RH6016:.|} Length;
                                        _ = v {|RH6016:?|}[0];
                                        _ = p {|RH6016:->|} X;
                                        _ = global::System {|RH6016:.|} String.Empty;
                                        _ = $"{s {|RH6016:.|} Length}";
                                        _ = this is { _t {|RH6016:.|} Length: 1 };
                                    }
                                }

                                struct S
                                {
                                    public int X;
                                }
                                """;

        await Verify(ExpandWhitespaceMarkers(testData));
    }

    /// <summary>
    /// Verifies that a symbol whose only whitespace wraps to another line, a dot directly after a comment, and the
    /// <c>?</c> of a nullable type or a conditional expression are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6016-002")]
    public async Task VerifyLineBrokenSidesCommentsAndOtherQuestionMarksAreNotReported()
    {
        const string testData = """
                                class C
                                {
                                    int M(string s)
                                    {
                                        _ = s
                                            .Length;
                                        _ = s.
                                            Length;
                                        _ = s
                                            ?.Length;
                                        _ = s /* note */.Length;
                                        int ? n = null;

                                        return s == null ? 1 : 2;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the fix removes the gap on each reported side of a member-access symbol and leaves a side that
    /// wraps to another line unchanged, including the comment or directive on it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6016-001")]
    [Requirement("RH6016-003")]
    [Requirement("RH6016-004")]
    public async Task VerifyFixRemovesWhitespaceOnEachReportedSideOnly()
    {
        const string testData = """
                                using System {|RH6016:.|} Text;

                                class C
                                {
                                    unsafe void M(string s, int[] v, S* p)
                                    {
                                        _ = string {|RH6016:.|}Empty;
                                        _ = s {|RH6016:?|} {|RH6016:.|}Length;
                                        _ = v {|RH6016:?|}[0];
                                        _ = p {|RH6016:->|} X;
                                        _ = s {|RH6016:.|}
                                            // note
                                            Length;
                                        _ = s
                                            {|RH6016:.|} Length;
                                        _ = s {|RH6016:.|}
                                #if DEBUG
                                            Length;
                                #else
                                            Length;
                                #endif
                                    }
                                }

                                struct S
                                {
                                    public int X;
                                }
                                """;
        const string fixedData = """
                                 using System.Text;

                                 class C
                                 {
                                     unsafe void M(string s, int[] v, S* p)
                                     {
                                         _ = string.Empty;
                                         _ = s?.Length;
                                         _ = v?[0];
                                         _ = p->X;
                                         _ = s.
                                             // note
                                             Length;
                                         _ = s
                                             .Length;
                                         _ = s.
                                 #if DEBUG
                                             Length;
                                 #else
                                             Length;
                                 #endif
                                     }
                                 }

                                 struct S
                                 {
                                     public int X;
                                 }
                                 """;

        await Verify(testData, fixedData);
    }

    /// <summary>
    /// Repeats <see cref="VerifyFixRemovesWhitespaceOnEachReportedSideOnly"/> with the source normalized to CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6016-001")]
    [Requirement("RH6016-003")]
    [Requirement("RH6016-004")]
    public async Task VerifyFixRemovesWhitespaceOnEachReportedSideOnlyCarriageReturnLineFeed()
    {
        const string testData = """
                                using System {|RH6016:.|} Text;

                                class C
                                {
                                    unsafe void M(string s, int[] v, S* p)
                                    {
                                        _ = string {|RH6016:.|}Empty;
                                        _ = s {|RH6016:?|} {|RH6016:.|}Length;
                                        _ = v {|RH6016:?|}[0];
                                        _ = p {|RH6016:->|} X;
                                        _ = s {|RH6016:.|}
                                            // note
                                            Length;
                                        _ = s
                                            {|RH6016:.|} Length;
                                        _ = s {|RH6016:.|}
                                #if DEBUG
                                            Length;
                                #else
                                            Length;
                                #endif
                                    }
                                }

                                struct S
                                {
                                    public int X;
                                }
                                """;
        const string fixedData = """
                                 using System.Text;

                                 class C
                                 {
                                     unsafe void M(string s, int[] v, S* p)
                                     {
                                         _ = string.Empty;
                                         _ = s?.Length;
                                         _ = v?[0];
                                         _ = p->X;
                                         _ = s.
                                             // note
                                             Length;
                                         _ = s
                                             .Length;
                                         _ = s.
                                 #if DEBUG
                                             Length;
                                 #else
                                             Length;
                                 #endif
                                     }
                                 }

                                 struct S
                                 {
                                     public int X;
                                 }
                                 """;

        await Verify(NormalizeToCarriageReturnLineFeed(testData), NormalizeToCarriageReturnLineFeed(fixedData));
    }

    /// <summary>
    /// Verifies the requirement's example: a symbol with a comment on the side the rule does not report is reported for its
    /// other side, and the comment on its line withholds the fix: a comment that RH5104 reports stands on a line that the fix
    /// would change, so the diagnostic is reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6016-005")]
    [Requirement("SHARED-FIX-017")]
    public async Task VerifyACommentOnTheLineOfTheSymbolWithholdsTheFix()
    {
        const string source = """
                              class C
                              {
                                  void M(string s)
                                  {
                                      _ = s /* c */{|RH6016:.|} Length;
                                      _ = s {|RH6016:.|} /* c */ Length;
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that a dot and a <c>?</c> with a comment on one side of its line and whitespace on the other is reported, and
    /// that the fix deletes only the whitespace on the side without the comment, in an interpolated string that spans lines
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH6016-005")]
    [Requirement("SHARED-SPACING-002")]
    public async Task VerifyFixCorrectsOnlyTheSideWithoutAComment(string endOfLine)
    {
        const string testData = """"
                                class C
                                {
                                    string M(string s, int[] v) => $"""
                                        {s /* c */{|RH6016:.|} Length}
                                        {s /* c */ {|RH6016:.|} Length}
                                        {s {|RH6016:.|} /* c */ Length}
                                        {s {|RH6016:?|}. /* c */ Length}
                                        {v {|RH6016:?|} /** c */ [0]}
                                        {s /** c */ {|RH6016:.|} Length}
                                        """;
                                }
                                """";
        const string fixedData = """"
                                 class C
                                 {
                                     string M(string s, int[] v) => $"""
                                         {s /* c */.Length}
                                         {s /* c */ .Length}
                                         {s. /* c */ Length}
                                         {s?. /* c */ Length}
                                         {v? /** c */ [0]}
                                         {s /** c */ .Length}
                                         """;
                                 }
                                 """";

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a dot next to a comment that spans lines or starts the line is reported for its other side only, and that
    /// the fix leaves the comment unchanged, in an interpolated string that spans lines
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH6016-005")]
    [Requirement("SHARED-SPACING-002")]
    public async Task VerifyFixKeepsACommentThatSpansTheLineOfTheSymbol(string endOfLine)
    {
        const string testData = """"
                                class C
                                {
                                    string M(string s) => $"""
                                        {s /* x
                                            y */ {|RH6016:.|} Length}
                                        {s {|RH6016:.|} /* x
                                            y */ Length}
                                        {s
                                            /* c */ {|RH6016:.|} Length}
                                        """;
                                }
                                """";
        const string fixedData = """"
                                 class C
                                 {
                                     string M(string s) => $"""
                                         {s /* x
                                             y */ .Length}
                                         {s. /* x
                                             y */ Length}
                                         {s
                                             /* c */ .Length}
                                         """;
                                 }
                                 """";

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the space between the <c>?</c> and the dot of a conditional access is reported on both symbols when a
    /// comment stands on the outer side of each, and that one Fix All iteration deletes it and keeps the comments, in an
    /// interpolated string that spans lines. A comment between the two symbols leaves only the <c>?</c> reported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH6016-005")]
    [Requirement("SHARED-SPACING-002")]
    public async Task VerifyFixAllClosesTheGapBetweenTwoSymbolsNextToComments(string endOfLine)
    {
        const string testData = """"
                                class C
                                {
                                    string M(string s) => $"""
                                        {s /* c */ {|RH6016:?|} {|RH6016:.|} /* c */ Length}
                                        {s {|RH6016:?|} /* c */ . /* c */ Length}
                                        """;
                                }
                                """";
        const string fixedData = """"
                                 class C
                                 {
                                     string M(string s) => $"""
                                         {s /* c */ ?. /* c */ Length}
                                         {s? /* c */ . /* c */ Length}
                                         """;
                                 }
                                 """";

        // The fix of the first question mark also removes the report on the dot behind it, so two single fixes correct the
        // three diagnostics
        const string firstFixData = """"
                                    class C
                                    {
                                        string M(string s) => $"""
                                            {s /* c */ ?. /* c */ Length}
                                            {s ? /* c */ . /* c */ Length}
                                            """;
                                    }
                                    """";

        var source = ConvertEndOfLine(testData, endOfLine);
        var fixedSource = ConvertEndOfLine(fixedData, endOfLine);

        await Verify(source, fixedSource, test => test.NumberOfFixAllIterations = 1);

        var firstResult = await ApplyCodeFixAsync(RemoveMarkup(source));

        Assert.AreEqual(ConvertEndOfLine(firstFixData, endOfLine), firstResult);
        Assert.AreEqual(fixedSource, await ApplyCodeFixAsync(firstResult));
    }

    /// <summary>
    /// Verifies the example of the requirement: a <c>::</c> with a space in front of it, behind it, or on both sides is reported
    /// once, like every other member-access symbol
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6016-001")]
    [Requirement("RH6016-003")]
    public async Task SpecExampleWhitespaceNextToAnAliasQualifierIsReported()
    {
        const string testData = """
                                using System {|RH6016:.|} Text;
                                using X = global {|RH6016:::|}System.IO;

                                namespace N {|RH6016:.|} M;

                                class C
                                {
                                    string _t = "";

                                    unsafe void M(string s, int[] v, S* p)
                                    {
                                        _ = string {|RH6016:.|}Empty;
                                        _ = string{|RH6016:.|} Empty;
                                        _ = s→{|RH6016:.|}Length;
                                        _ = s {|RH6016:?|}.Length;
                                        _ = s?{|RH6016:.|} Length;
                                        _ = v {|RH6016:?|}[0];
                                        _ = p {|RH6016:->|} X;
                                        _ = global::System {|RH6016:.|} String.Empty;
                                        _ = global {|RH6016:::|} System.String.Empty;
                                        _ = X{|RH6016:::|} Path.PathSeparator;
                                        _ = $"{s {|RH6016:.|} Length}";
                                        _ = this is { _t {|RH6016:.|} Length: 1 };
                                    }
                                }

                                struct S
                                {
                                    public int X;
                                }
                                """;

        await Verify(ExpandWhitespaceMarkers(testData));
    }

    /// <summary>
    /// Verifies the example of the requirement: a tight <c>::</c> and one that only touches a comment are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6016-002")]
    [Requirement("SHARED-SPACING-001")]
    public async Task SpecExampleTightAliasQualifiersAreNotReported()
    {
        const string testData = """
                                class C
                                {
                                    int M(string s)
                                    {
                                        _ = s
                                            .Length;
                                        _ = s.
                                            Length;
                                        _ = s
                                            ?.Length;
                                        _ = s /* c */.Length;
                                        _ = s /* c */ .Length;
                                        _ = s. /* c */ Length;
                                        _ = s /* c */ . /* c */ Length;
                                        _ = s /* c */ ?.Length;
                                        _ = global::System.String.Empty;
                                        _ = global /* c */ ::System.String.Empty;
                                        int ? n = null;

                                        return s == null ? 1 : 2;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a <c>::</c> with a space on either side is reported once, whichever alias stands in front of it and wherever
    /// the name stands, and that the fix deletes the spaces
    /// </summary>
    /// <param name="code">The code, with <c>@</c> for the symbol</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("using X = global @ System.IO; class C;", DisplayName = "Using alias")]
    [DataRow("using global @ System; class C;", DisplayName = "Using directive")]
    [DataRow("class C { global @ System.String F; }", DisplayName = "Type of a field")]
    [DataRow("class C { object M() => global @ System.String.Empty; }", DisplayName = "Member access")]
    [DataRow("using X = System; class C { object M() => X @ String.Empty; }", DisplayName = "Named alias")]
    [DataRow("using X = System; class C { X @ Collections.Generic.List<X @ String> F; }", DisplayName = "Two names on one line")]
    [DataRow("[global @ System.Obsolete] class C;", DisplayName = "Attribute")]
    [Requirement("RH6016-001")]
    [Requirement("RH6016-003")]
    [Requirement("RH6016-004")]
    public async Task SpacesNextToAnAliasQualifierAreReportedAndDeleted(string code)
    {
        var source = code.Replace("@", "{|RH6016:::|}");
        var fixedSource = code.Replace(" @ ", "::");

        await Verify(source, fixedSource);
        await Verify(source.Replace(" {|", "{|"), fixedSource);
        await Verify(source.Replace("|} ", "|}"), fixedSource);
    }

    /// <summary>
    /// Verifies the example of the requirement: the fix deletes the spaces on both sides of a <c>::</c> together with those of
    /// the other symbols, and leaves a side on another line unchanged
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH6016-004")]
    public async Task SpecExampleTheFixDeletesTheSpacesNextToAnAliasQualifier(string endOfLine)
    {
        const string source = """
                              using System {|RH6016:.|} Text;

                              class C
                              {
                                  unsafe void M(string s, int[] v, S* p)
                                  {
                                      _ = string {|RH6016:.|}Empty;
                                      _ = s {|RH6016:?|} {|RH6016:.|}Length;
                                      _ = v {|RH6016:?|}[0];
                                      _ = p {|RH6016:->|} X;
                                      _ = global {|RH6016:::|} System.String.Empty;
                                      _ = s {|RH6016:.|}
                                          // note
                                          Length;
                                      _ = s
                                          {|RH6016:.|} Length;
                                      _ = s {|RH6016:.|}
                              #if DEBUG
                                          Length;
                              #else
                                          Length;
                              #endif
                                  }
                              }

                              struct S
                              {
                                  public int X;
                              }
                              """;
        const string fixedSource = """
                                   using System.Text;

                                   class C
                                   {
                                       unsafe void M(string s, int[] v, S* p)
                                       {
                                           _ = string.Empty;
                                           _ = s?.Length;
                                           _ = v?[0];
                                           _ = p->X;
                                           _ = global::System.String.Empty;
                                           _ = s.
                                               // note
                                               Length;
                                           _ = s
                                               .Length;
                                           _ = s.
                                   #if DEBUG
                                               Length;
                                   #else
                                               Length;
                                   #endif
                                       }
                                   }

                                   struct S
                                   {
                                       public int X;
                                   }
                                   """;

        await Verify(ConvertEndOfLine(source, endOfLine), ConvertEndOfLine(fixedSource, endOfLine), static test => test.NumberOfFixAllIterations = 1);
    }

    /// <summary>
    /// Verifies that a <c>::</c> with a line break on one side is reported for its other side only, and that the fix keeps the
    /// line break
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH6016-001")]
    [Requirement("RH6016-002")]
    [Requirement("RH6016-004")]
    public async Task AliasQualifierNextToALineBreakIsFixedOnItsOtherSideOnly(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  object M(bool b)
                                  {
                                      return b
                                                 ? global
                                                   {|RH6016:::|} System.String.Empty
                                                 : global {|RH6016:::|}
                                                   System.String.Empty;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       object M(bool b)
                                       {
                                           return b
                                                      ? global
                                                        ::System.String.Empty
                                                      : global::
                                                        System.String.Empty;
                                       }
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Enables unsafe code for the verifier so sources using pointer types compile
    /// </summary>
    /// <param name="test">Test</param>
    private static void AllowUnsafe(CSharpCodeFixVerifierTest<RH6016MemberAccessSymbolsMustBeSpacedCorrectlyAnalyzer, RH6016MemberAccessSymbolsMustBeSpacedCorrectlyCodeFixProvider> test)
    {
        test.SolutionTransforms.Add(ApplyAllowUnsafeToTestProject);
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(string value)
                                    {
                                        _ = value {|#0:?|}{|#1:.|} Length;
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method(string value)
                                     {
                                         _ = value?.Length;
                                     }
                                 }
                                 """;

        // The conditional-access question mark and its immediately following dot are directly adjacent tokens
        // whose fixes both touch the trivia run around the same operator: the question mark's fix removes the
        // leading space and the dot's fix removes the trailing space, an adjacent-trivia interference the batch
        // fixer must converge in one pass
        return new FixAllScenario(testData,
                                  fixedData,
                                  Diagnostics(RH6016MemberAccessSymbolsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}