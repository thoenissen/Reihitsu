using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Spacing;
using Reihitsu.Analyzer.Rules.Spacing;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH6005OperatorKeywordMustBeFollowedBySpaceAnalyzer"/> and <see cref="RH6005OperatorKeywordMustBeFollowedBySpaceCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH6005OperatorKeywordMustBeFollowedBySpaceAnalyzerTests : BatchCodeFixTestsBase<RH6005OperatorKeywordMustBeFollowedBySpaceAnalyzer, RH6005OperatorKeywordMustBeFollowedBySpaceCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that clean code does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6005-002")]
    public async Task VerifyNoDiagnosticsWhenCodeIsClean()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    public static TestClass operator +(TestClass left, TestClass right) => left;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the issue is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6005-001")]
    [Requirement("RH6005-003")]
    [Requirement("RH6005-004")]
    public async Task VerifyIssueIsDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    public static TestClass {|#0:operator|}+(TestClass left, TestClass right) => left;
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     public static TestClass operator +(TestClass left, TestClass right) => left;
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH6005OperatorKeywordMustBeFollowedBySpaceAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that an operator-overload reference inside a documentation-comment cref is not flagged, because
    /// its cref node kind is different from the declaration kinds this rule registers on and is therefore
    /// never dispatched to this rule at all
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6005-002")]
    public async Task VerifyOperatorReferenceInsideCrefIsIgnored()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /// <summary>
                                    /// See <see cref="operator+(TestClass, TestClass)"/>.
                                    /// </summary>
                                    public static TestClass operator +(TestClass left, TestClass right) => left;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a space missing between the <c>operator</c> keyword of an operator or a conversion operator, a comment,
    /// and the next token is not reported, while a keyword directly in front of the next token is
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6005-001")]
    [Requirement("RH6005-003")]
    [Requirement("SHARED-SPACING-001")]
    public async Task VerifyOperatorKeywordGluedToACommentIsNotReported()
    {
        const string testData = """
                                class C
                                {
                                    public static C {|RH6005:operator|}+(C a, C b) => a;

                                    public static C operator/* note */-(C a, C b) => a;

                                    public static implicit {|RH6005:operator|}(int, int)(C c) => (0, 0);

                                    public static explicit operator/* note */long(C c) => 0;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the requirement's fix example: the fix inserts one space behind each reported keyword, the keyword in front
    /// of a tuple type included
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6005-004")]
    public async Task VerifyFixInsertsOneSpaceAfterTheOperatorKeyword()
    {
        const string testData = """
                                class C
                                {
                                    public static C {|RH6005:operator|}+(C a, C b) => a;

                                    public static implicit {|RH6005:operator|}(int, int)(C c) => (0, 0);
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     public static C operator +(C a, C b) => a;

                                     public static implicit operator (int, int)(C c) => (0, 0);
                                 }
                                 """;

        await Verify(testData, fixedData);
    }

    /// <summary>
    /// Verifies that the <c>operator</c> keyword of a conversion operator followed by one space is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6005-002")]
    public async Task VerifyConversionOperatorFollowedBySpaceIsNotReported()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    public static implicit operator int(TestClass value) => 0;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies an <c>operator</c> keyword directly followed by a documentation comment, which ends
    /// the line, is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6005-001")]
    public async Task VerifyOperatorKeywordFollowedByStrayDocumentationCommentIsNotReported()
    {
        const string testData = """
                                internal class C
                                {
                                    public static C operator/// x
                                    +(C a, C b)
                                    {
                                        return a;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the <c>operator</c> keyword of a conversion operator directly followed by a
    /// documentation comment, which ends the line, is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6005-001")]
    public async Task VerifyConversionOperatorKeywordFollowedByStrayDocumentationCommentIsNotReported()
    {
        const string testData = """
                                internal class C
                                {
                                    public static implicit operator/// x
                                        int(C c)
                                    {
                                        return 0;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the control of the documentation-comment case: an <c>operator</c> keyword directly followed by a single-line comment, which ends
    /// the line, is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyOperatorKeywordFollowedBySingleLineCommentIsNotReported()
    {
        const string testData = """
                                internal class C
                                {
                                    public static C operator// x
                                    +(C a, C b)
                                    {
                                        return a;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the control of the documentation-comment case: the <c>operator</c> keyword of a conversion operator directly followed by a
    /// single-line comment, which ends the line, is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyConversionOperatorKeywordFollowedBySingleLineCommentIsNotReported()
    {
        const string testData = """
                                internal class C
                                {
                                    public static implicit operator// x
                                        int(C c)
                                    {
                                        return 0;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the keyword is reported for every gap that is not exactly one space, in front of an operator symbol,
    /// <c>checked</c>, and the type of a conversion operator
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6005-001")]
    [Requirement("RH6005-003")]
    public async Task SpecExampleEveryGapOtherThanOneSpaceIsReported()
    {
        const string testData = """
                                class C
                                {
                                    public static C {|RH6005:operator|}+(C a, C b) => a;

                                    public static C operator/* note */-(C a, C b) => a;

                                    public static implicit {|RH6005:operator|}(int, int)(C c) => (0, 0);

                                    public static C {|RH6005:operator|}  *(C a, C b) => a;

                                    public static C {|RH6005:operator|}→/(C a, C b) => a;

                                    public static explicit {|RH6005:operator|}  int(C c) => 0;

                                    public static C {|RH6005:operator|}  checked -(C c) => c;

                                    public static C operator -(C c) => c;
                                }
                                """;

        await Verify(ExpandWhitespaceMarkers(testData));
    }

    /// <summary>
    /// Verifies that one space, a line break, a comment next to the keyword, and a reference in documentation are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6005-002")]
    public async Task SpecExampleOneSpaceALineBreakACommentAndAReferenceAreNotReported()
    {
        const string testData = """
                                class C
                                {
                                    public static C operator +(C a, C b) => a;

                                    public static implicit operator int(C c) => 0;

                                    public static C operator
                                        -(C a, C b) => a;

                                    public static C operator  /* c */ *(C a, C b) => a;

                                    /// <see cref="operator+(C, C)"/>
                                    public void M()
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a gap that holds another whitespace character than a space, or several characters, is reported, and that the
    /// fix writes exactly one space for the whole gap, under LF and CRLF
    /// </summary>
    /// <param name="gap">The whitespace behind the keyword</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\f", DisplayName = "One form feed")]
    [DataRow("\u00A0", DisplayName = "One no-break space")]
    [DataRow("\u2003", DisplayName = "One em space")]
    [DataRow(" \u00A0", DisplayName = "A space and a no-break space")]
    [DataRow("\f ", DisplayName = "A form feed and a space")]
    [DataRow("   ", DisplayName = "Three spaces")]
    [Requirement("RH6005-001")]
    [Requirement("RH6005-004")]
    public async Task AGapOfOtherWhitespaceIsReportedAndBecomesOneSpace(string gap)
    {
        var source = $$"""
                       class C
                       {
                           public static C {|RH6005:operator|}{{gap}}-(C a, C b) => a;
                       }
                       """;
        const string fixedSource = """
                                   class C
                                   {
                                       public static C operator -(C a, C b) => a;
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, "\n");
        await VerifyCodeFixWithEndOfLine(source, fixedSource, "\r\n");
    }

    /// <summary>
    /// Verifies that two spaces behind the keyword are reported in every kind of operator declaration, and that the fix leaves one
    /// </summary>
    /// <param name="code">The declaration, with <c>@</c> for each reported keyword and the gap behind it</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("class C { public static C @+(C a) => a; }", DisplayName = "Unary operator")]
    [DataRow("class C { public static bool @true(C a) => true; public static bool @false(C a) => false; }", DisplayName = "True and false")]
    [DataRow("class C { public static C @checked +(C a, C b) => a; public static C operator +(C a, C b) => a; }", DisplayName = "Checked operator")]
    [DataRow("class C { public static implicit @int(C a) => 0; }", DisplayName = "Implicit conversion")]
    [DataRow("class C { public static explicit @checked int(C a) => 0; public static explicit operator int(C a) => 0; }", DisplayName = "Checked conversion")]
    [DataRow("interface I<T> where T : I<T> { static abstract T @+(T a, T b); }", DisplayName = "Static abstract operator")]
    [DataRow("interface I<T> where T : I<T> { static abstract T operator +(T a, T b); } class C : I<C> { static C I<C>.@+(C a, C b) => a; }", DisplayName = "Explicit interface implementation")]
    [DataRow("class C { public void @+=(int a) { } }", DisplayName = "Compound assignment operator")]
    [DataRow("class C; static class E { extension(C) { public static C @+(C a, C b) => a; } }", DisplayName = "Operator of an extension block")]
    [Requirement("RH6005-001")]
    [Requirement("RH6005-004")]
    public async Task TwoSpacesAreReportedAndFixedInEveryKindOfOperatorDeclaration(string code)
    {
        await Verify(code.Replace("@", "{|RH6005:operator|}  "), code.Replace("@", "operator "));
    }

    /// <summary>
    /// Verifies that whitespace that ends the line of the keyword is not reported, in front of the next line and of a directive
    /// </summary>
    /// <param name="gap">The gap behind the keyword, with <c>→</c> for each tab</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("  \n        ", DisplayName = "Line break")]
    [DataRow("  \n#pragma warning disable CS0168\n        ", DisplayName = "Line break and a directive")]
    [DataRow("→\n    ", DisplayName = "Tab and a line break")]
    [Requirement("RH6005-002")]
    public async Task WhitespaceInFrontOfALineBreakIsNotReported(string gap)
    {
        var testData = $$"""
                         class C
                         {
                             public static C operator{{gap}}-(C a, C b) => a;
                         }
                         """;

        await Verify(ExpandWhitespaceMarkers(testData));
    }

    /// <summary>
    /// Verifies that the fix replaces the whole gap behind each reported keyword with one space and changes nothing else, one after
    /// the other and with Fix All, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH6005-004")]
    public async Task SpecExampleTheFixLeavesExactlyOneSpace(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  public static C {|RH6005:operator|}+(C a, C b) => a;

                                  public static C {|RH6005:operator|}  -(C a, C b) => a;

                                  public static implicit {|RH6005:operator|}    (int, int)(C c) => (0, 0);
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       public static C operator +(C a, C b) => a;

                                       public static C operator -(C a, C b) => a;

                                       public static implicit operator (int, int)(C c) => (0, 0);
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that one Fix All application corrects two operators that share a line, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH6005-004")]
    [Requirement("SHARED-FIX-002")]
    public async Task FixAllCorrectsTwoOperatorsOnOneLine(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  public static C {|RH6005:operator|}  -(C a, C b) => a; public static C {|RH6005:operator|}+(C a, C b) => a;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       public static C operator -(C a, C b) => a; public static C operator +(C a, C b) => a;
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a tab behind the keyword is reported and withholds the fix, and that the fix leaves one space once the tab is
    /// replaced with four spaces, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH6005-001")]
    [Requirement("RH6005-004")]
    [Requirement("SHARED-FIX-015")]
    public async Task SpecExampleATabWithholdsTheFixUntilItIsReplaced(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  public static C {|RH6005:operator|}→-(C a, C b) => a;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       public static C operator -(C a, C b) => a;
                                   }
                                   """;

        await VerifyNoCodeFixIsOffered(ExpandWhitespaceMarkers(ConvertEndOfLine(source, endOfLine)));
        await VerifyCodeFixWithEndOfLine(source.Replace("→", "    "), fixedSource, endOfLine);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    public static TestClass {|#0:operator|}+(TestClass left, TestClass right) => left;

                                    public static TestClass {|#1:operator|}-(TestClass left, TestClass right) => left;
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     public static TestClass operator +(TestClass left, TestClass right) => left;

                                     public static TestClass operator -(TestClass left, TestClass right) => left;
                                 }
                                 """;

        // Two operator overloads each carry their own unspaced operator keyword; the fixes only insert a space
        // at their own keyword's boundary, so the batch fixer converges in one pass
        return new FixAllScenario(testData,
                                  fixedData,
                                  Diagnostics(RH6005OperatorKeywordMustBeFollowedBySpaceAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}