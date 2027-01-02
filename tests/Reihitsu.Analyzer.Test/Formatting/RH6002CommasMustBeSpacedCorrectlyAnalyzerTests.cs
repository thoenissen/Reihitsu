using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Spacing;
using Reihitsu.Analyzer.Rules.Spacing;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH6002CommasMustBeSpacedCorrectlyAnalyzer"/> and <see cref="RH6002CommasMustBeSpacedCorrectlyCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH6002CommasMustBeSpacedCorrectlyAnalyzerTests : BatchCodeFixTestsBase<RH6002CommasMustBeSpacedCorrectlyAnalyzer, RH6002CommasMustBeSpacedCorrectlyCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that clean code does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6002-001")]
    [Requirement("RH6002-002")]
    public async Task VerifyNoDiagnosticsWhenCodeIsClean()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(int x, int y)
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
    [Requirement("RH6002-002")]
    [Requirement("RH6002-005")]
    [Requirement("RH6002-006")]
    public async Task VerifyIssueIsDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(int x{|#0:,|}int y)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method(int x, int y)
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH6002CommasMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a space before a comma is detected and removed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6002-001")]
    [Requirement("RH6002-006")]
    public async Task VerifySpaceBeforeCommaIsDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(int x {|#0:,|} int y)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method(int x, int y)
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH6002CommasMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that multiple spaces after a comma are detected and collapsed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6002-002")]
    [Requirement("RH6002-006")]
    public async Task VerifyMultipleSpacesAfterCommaAreDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(int x{|#0:,|}  int y)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method(int x, int y)
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH6002CommasMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that malformed commas in sized array rank specifiers are detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6002-003")]
    public async Task VerifySizedArrayRankCommaIsDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        _ = new int[1 {|#0:,|}  1];
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method()
                                     {
                                         _ = new int[1, 1];
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH6002CommasMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a form feed before a comma is detected and removed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6002-001")]
    public async Task VerifyFormFeedBeforeCommaIsDetectedAndFixed()
    {
        const string testData = "internal class TestClass\r\n{\r\n    void Method(int x\f{|#0:,|} int y)\r\n    {\r\n    }\r\n}";
        const string fixedData = "internal class TestClass\r\n{\r\n    void Method(int x, int y)\r\n    {\r\n    }\r\n}";

        await Verify(testData, fixedData, Diagnostics(RH6002CommasMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a form feed after a comma is detected and replaced by one space
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6002-002")]
    public async Task VerifyFormFeedAfterCommaIsDetectedAndFixed()
    {
        const string testData = "internal class TestClass\r\n{\r\n    void Method(int x{|#0:,|}\fint y)\r\n    {\r\n    }\r\n}";
        const string fixedData = "internal class TestClass\r\n{\r\n    void Method(int x, int y)\r\n    {\r\n    }\r\n}";

        await Verify(testData, fixedData, Diagnostics(RH6002CommasMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that no comma is reported for a side on which a comment stands on its line, whatever whitespace is in front of
    /// the comment and behind it, and that the other side is decided on its own
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6002-004")]
    [Requirement("SHARED-SPACING-001")]
    [Requirement("SHARED-SPACING-002")]
    public async Task VerifySidesWithACommentAreNotReported()
    {
        const string testData = """
                                class C
                                {
                                    void M(int a, int b, int c)
                                    {
                                        M(a, /* c */ b /* c */, c);
                                        M(a,/* c */b,  /* c */ c);
                                        M(a, /* c */  b /* c */ , c);
                                        M(a,/** c */b /** c */ , c);
                                        M(/* c */ a, b, c);
                                        M(a {|RH6002:,|}/* c */b, c);
                                        M(a /* c */ {|RH6002:,|}b, c);
                                        _ = $"{a/* c */,/* c */ 5}";
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the requirement's example: the fix corrects each reported side of a comma inside an interpolated string that
    /// spans lines and leaves a side with a comment as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH6002-006")]
    [Requirement("SHARED-SPACING-002")]
    public async Task VerifyFixCorrectsOnlyTheSideWithoutAComment(string endOfLine)
    {
        const string testData = """"
                                class C
                                {
                                    static int N(int a, int b) => a;

                                    string S(int a, int b) => $"""
                                        {N(a {|RH6002:,|}/* c */b)}
                                        {N(a /* c */{|RH6002:,|}b)}
                                        {N(a /* c */ {|RH6002:,|}b)}
                                        """;
                                }
                                """";
        const string fixedData = """"
                                 class C
                                 {
                                     static int N(int a, int b) => a;

                                     string S(int a, int b) => $"""
                                         {N(a,/* c */b)}
                                         {N(a /* c */, b)}
                                         {N(a /* c */ , b)}
                                         """;
                                 }
                                 """";

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the requirement's example: a comma with a comment on one side is reported for its other side, and the comment
    /// on its line withholds the fix
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH6002-006")]
    [Requirement("SHARED-FIX-017")]
    public async Task VerifyACommentOnTheLineOfTheCommaWithholdsTheFix(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int a, int b, int c)
                                  {
                                      M(a {|RH6002:,|}/* c */b, c);
                                      M(a /* c */{|RH6002:,|}b, c);
                                      M(a /* c */ {|RH6002:,|}b, c);
                                      M(a {|RH6002:,|}/** c */b, c);
                                      M(a /** c */ {|RH6002:,|}b, c);
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that the fix of an interpolation-alignment comma deletes the whitespace only on the side without a comment, in
    /// an interpolated string that spans lines
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH6002-003")]
    [Requirement("RH6002-006")]
    [Requirement("SHARED-SPACING-002")]
    public async Task VerifyFixOfAnAlignmentCommaCorrectsOnlyTheSideWithoutAComment(string endOfLine)
    {
        const string testData = """"
                                class C
                                {
                                    void M(int a)
                                    {
                                        _ = $"""
                                            {a {|RH6002:,|}/* c */5}|{a /* c */{|RH6002:,|} 5}
                                            """;
                                    }
                                }
                                """";
        const string fixedData = """"
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         _ = $"""
                                             {a,/* c */5}|{a /* c */,5}
                                             """;
                                     }
                                 }
                                 """";

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a comma with an end-of-line comment or a comment that spans lines on one side is reported for its other
    /// side only, and that the fix leaves the comment and the line break unchanged, inside an interpolated string that spans
    /// lines
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH6002-006")]
    [Requirement("SHARED-SPACING-002")]
    public async Task VerifyFixKeepsACommentThatEndsOrSpansTheLine(string endOfLine)
    {
        const string testData = """"
                                class C
                                {
                                    static int N(int a, int b) => a;

                                    string S(int a, int b) => $"""
                                        {N(a {|RH6002:,|} // c
                                          b)}
                                        {N(a // c
                                          {|RH6002:,|}b)}
                                        {N(a {|RH6002:,|} /* x
                                          y */b)}
                                        {N(a /* x
                                          y */ {|RH6002:,|}b)}
                                        """;
                                }
                                """";
        const string fixedData = """"
                                 class C
                                 {
                                     static int N(int a, int b) => a;

                                     string S(int a, int b) => $"""
                                         {N(a, // c
                                           b)}
                                         {N(a // c
                                           , b)}
                                         {N(a, /* x
                                           y */b)}
                                         {N(a /* x
                                           y */ , b)}
                                         """;
                                 }
                                 """";

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a preprocessor directive on the line-broken side of a comma survives the code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6002-006")]
    public async Task VerifyDirectiveOnLineBrokenSideSurvivesFix()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(
                                        int x ,
                                #if FEATURE
                                        int y)
                                #endif
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method(
                                         int x,
                                 #if FEATURE
                                         int y)
                                 #endif
                                     {
                                     }
                                 }
                                 """;

        var fixedSource = await ApplyCodeFixAsync(NormalizeToCarriageReturnLineFeed(testData), "FEATURE");

        Assert.AreEqual(NormalizeToCarriageReturnLineFeed(fixedData), fixedSource);
    }

    /// <summary>
    /// Verifies that Fix All normalizes multiple comma diagnostics in one iteration
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyMultipleCommaDiagnosticsAreFixedInOneFixAllIteration()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(int x {|#0:,|}  int y, int z)
                                    {
                                        Method(x, y {|#1:,|}  z);
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method(int x, int y, int z)
                                     {
                                         Method(x, y, z);
                                     }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     static config => config.NumberOfFixAllIterations = 1,
                     Diagnostics(RH6002CommasMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies that array-rank commas do not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6002-003")]
    public async Task VerifyArrayRankCommasDoNotProduceDiagnostics()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    public int[,] Method()
                                    {
                                        return new int[1, 1];
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the comma in an unbound generic type does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6002-003")]
    public async Task VerifyUnboundGenericCommaDoesNotProduceDiagnostics()
    {
        const string testData = """
                                using System;
                                using System.Collections.Generic;

                                internal class TestClass
                                {
                                    public Type Method()
                                    {
                                        return typeof(Dictionary<,>);
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the commas in an unbound generic type with multiple omitted type arguments do not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6002-003")]
    public async Task VerifyUnboundGenericMultipleCommasDoNotProduceDiagnostics()
    {
        const string testData = """
                                using System;

                                internal class TestClass
                                {
                                    public Type Method()
                                    {
                                        return typeof(Func<,,>);
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a bound generic type with a missing space after the comma is still detected
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6002-002")]
    public async Task VerifyBoundGenericCommaIsStillDetected()
    {
        const string testData = """
                                using System.Collections.Generic;

                                internal class TestClass
                                {
                                    public Dictionary<int{|#0:,|}string> Method()
                                    {
                                        return null;
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;

                                 internal class TestClass
                                 {
                                     public Dictionary<int, string> Method()
                                     {
                                         return null;
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH6002CommasMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a compact interpolation-alignment comma does not produce a diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6002-003")]
    public async Task VerifyCompactInterpolationAlignmentCommaDoesNotProduceDiagnostics()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    string Method(string value)
                                    {
                                        return $"{value,-10}";
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a space after an interpolation-alignment comma is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6002-003")]
    [Requirement("SHARED-DIAG-003")]
    public async Task VerifySpaceAfterInterpolationAlignmentCommaIsDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    string Method(string value)
                                    {
                                        return $"{value{|#0:,|} -10}";
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     string Method(string value)
                                     {
                                         return $"{value,-10}";
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH6002CommasMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a space before an interpolation-alignment comma is still detected and fixed, so the
    /// new zero-after-space owner does not regress coverage of the before-comma gap
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6002-001")]
    [Requirement("RH6002-003")]
    [Requirement("SHARED-DIAG-003")]
    public async Task VerifySpaceBeforeInterpolationAlignmentCommaIsStillDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    string Method(string value)
                                    {
                                        return $"{value {|#0:,|}-10}";
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     string Method(string value)
                                     {
                                         return $"{value,-10}";
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH6002CommasMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies a comma inside an interpolation hole and a comma missing its space before a literal are reported as
    /// code, while the <c> ,</c> in the text of a literal and of a comment is content, and comment-looking text inside a
    /// literal starts no comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DIAG-003")]
    public async Task VerifyCommasInHoleAndBetweenLiteralsAreReportedButNotInLiteralOrCommentText()
    {
        const string testData = """
                                class C
                                {
                                    string s = $"a ,b{string.Concat("c" {|#0:,|} "d")}"; // e ,f
                                    string t = string.Concat("// c"{|#1:,|}"d");
                                }
                                """;

        await Verify(testData, Diagnostics(RH6002CommasMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies the commas of a cref inside a documentation comment are content and are not reported, neither one
    /// missing its following space nor one preceded by a space
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DIAG-003")]
    public async Task VerifyCommasInDocumentationCommentCrefsAreNotReported()
    {
        const string testData = """
                                class C
                                {
                                    /// <summary>See <see cref="M(int,int)"/> and <see cref="M(int ,int)"/>.</summary>
                                    void N()
                                    {
                                    }

                                    void M(int a, int b)
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the specification example: a comma that starts its line behind a documentation comment, and a comma in
    /// front of one, are not reported for the gap the comment breaks
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6002-001")]
    [Requirement("RH6002-002")]
    [Requirement("SHARED-BLANK-008")]
    public async Task VerifyCommasAroundStrayDocumentationCommentAreNotReported()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    internal void M(int a, int b)
                                    {
                                        M(a /// stray
                                          , b);
                                        M(a,   /// stray
                                          b);
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the whitespace in front of a documentation comment between an argument and a comma that starts its
    /// line behind the comment is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6002-001")]
    public async Task VerifyCommaStartingItsLineBehindStrayDocumentationCommentIsNotReported()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    internal void M(int a, int b)
                                    {
                                        M(a /// stray
                                          , b);
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the whitespace between a comma and a documentation comment behind it is not reported, because the
    /// next token starts its line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6002-002")]
    public async Task VerifyCommaInFrontOfStrayDocumentationCommentIsNotReported()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    internal void M(int a, int b)
                                    {
                                        M(a,   /// stray
                                          b);
                                    }
                                }
                                """;

        await Verify(testData);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    string Method(string a, string b)
                                    {
                                        return $"{a{|#0:,|} -10}{b{|#1:,|} 5}";
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     string Method(string a, string b)
                                     {
                                         return $"{a,-10}{b,5}";
                                     }
                                 }
                                 """;

        // Verifies that Fix All converges two interpolation-alignment commas in one document
        return new FixAllScenario(testData,
                                  fixedData,
                                  Diagnostics(RH6002CommasMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat, 2),
                                  static config => config.NumberOfFixAllIterations = 1);
    }

    #endregion // BatchCodeFixTestsBase
}