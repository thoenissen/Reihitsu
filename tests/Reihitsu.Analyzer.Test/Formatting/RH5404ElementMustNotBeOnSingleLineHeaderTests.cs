using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5404ElementMustNotBeOnSingleLineAnalyzer"/> and <see cref="RH5404ElementMustNotBeOnSingleLineCodeFixProvider"/>
/// that verify the fix keeps the declaration's header, the code in front of its opening brace
/// </summary>
[TestClass]
public class RH5404ElementMustNotBeOnSingleLineHeaderTests : BatchCodeFixTestsBase<RH5404ElementMustNotBeOnSingleLineAnalyzer, RH5404ElementMustNotBeOnSingleLineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the RH5404-003 example: the header keeps its code, an attribute list, a base list, and a constraint clause on its
    /// line included, also where the body is empty and the declaration becomes a semicolon declaration
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5404-003")]
    [Requirement("SHARED-FIX-006")]
    public async Task VerifySpecificationExampleOfTheHeaderIsKept(string endOfLine)
    {
        const string testCode = """
                                using System;

                                [Obsolete]  public  sealed  class {|RH5404:A|}<T>  :  IDisposable where T:class { public void Dispose() { } }

                                enum  {|RH5404:E|}  :  int { One, Two }

                                [Obsolete]  public  class {|RH5404:B|} { }
                                """;
        const string fixedCode = """
                                 using System;

                                 [Obsolete]  public  sealed  class A<T>  :  IDisposable where T:class
                                 {
                                     public void Dispose() { }
                                 }

                                 enum  E  :  int
                                 {
                                     One,
                                     Two
                                 }

                                 [Obsolete]  public  class B;
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix keeps the line break in front of the base list behind a primary constructor's parameter list over several
    /// lines, which formatting no longer joins
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5404-003")]
    [Requirement("FMT-BREAK-087")]
    public async Task VerifyBaseListOnItsOwnLineBehindAWrappedParameterListIsKept(string endOfLine)
    {
        const string testCode = """
                                interface IOrderCache;

                                class {|RH5404:OrderCache|}(int orders,
                                                 int logger)
                                    : IOrderCache { public int A = orders; public int B = logger; }
                                """;
        const string fixedCode = """
                                 interface IOrderCache;

                                 class OrderCache(int orders,
                                                  int logger)
                                     : IOrderCache
                                 {
                                     public int A = orders;
                                     public int B = logger;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the other side: a base list written behind the closing parenthesis stays there, since the fix keeps the header as
    /// written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5404-003")]
    public async Task VerifyBaseListBehindTheParenthesisOfAWrappedParameterListIsKept(string endOfLine)
    {
        const string testCode = """
                                interface IOrderCache;

                                class {|RH5404:OrderCache|}(int orders,
                                                 int logger) : IOrderCache { public int A = orders; public int B = logger; }
                                """;
        const string fixedCode = """
                                 interface IOrderCache;

                                 class OrderCache(int orders,
                                                  int logger) : IOrderCache
                                 {
                                     public int A = orders;
                                     public int B = logger;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the RH5404-003 example: an attribute list that holds several attributes stays one list on the header's line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5404-003")]
    public async Task VerifySpecificationExampleOfAnAttributeListThatHoldsSeveralAttributesIsKept(string endOfLine)
    {
        const string testCode = """
                                using System;

                                [Obsolete, Serializable] public class {|RH5404:A|} { public int X; }
                                """;
        const string fixedCode = """
                                 using System;

                                 [Obsolete, Serializable] public class A
                                 {
                                     public int X;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a documentation comment between the header's attribute list and its first modifier stays where it is, with
    /// the modifier it stands in front of, whether documentation comments are parsed or not
    /// </summary>
    /// <param name="parseDocumentation">Whether documentation comments are parsed as structured trivia</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(true, "\n", DisplayName = "Parsed, LF")]
    [DataRow(true, "\r\n", DisplayName = "Parsed, CRLF")]
    [DataRow(false, "\n", DisplayName = "Not parsed, LF")]
    [DataRow(false, "\r\n", DisplayName = "Not parsed, CRLF")]
    [Requirement("RH5404-003")]
    public async Task VerifyADocumentationCommentInTheHeaderStaysInFrontOfItsModifier(bool parseDocumentation, string endOfLine)
    {
        const string testCode = """
                                using System;

                                [Obsolete]
                                /// <summary>A</summary>
                                public  class {|RH5404:A|} { public int X; }
                                """;
        const string fixedCode = """
                                 using System;

                                 [Obsolete]
                                 /// <summary>A</summary>
                                 public  class A
                                 {
                                     public int X;
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testCode, endOfLine),
                     ConvertEndOfLine(fixedCode, endOfLine),
                     test =>
                     {
                         if (parseDocumentation == false)
                         {
                             test.SolutionTransforms.Add(ApplyDocumentationModeNoneToTestProject);
                         }
                     });
    }

    /// <summary>
    /// Verifies that a line break behind the colon of the base list, which formatting joins, is still joined inside the header,
    /// which otherwise keeps its code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5404-003")]
    [Requirement("FMT-PIPE-035")]
    public async Task VerifyALineBreakBehindTheColonOfTheBaseListIsJoined(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class {|RH5404:A|} :
                                    IDisposable { public void Dispose() { } }
                                """;
        const string fixedCode = """
                                 using System;

                                 class A : IDisposable
                                 {
                                     public void Dispose() { }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the change doc's example of a rare class: a header that spans lines with a tab in front of one of its lines
    /// withholds the fix, while the diagnostic stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5404-003")]
    [Requirement("SHARED-FIX-013")]
    public async Task VerifyNoFixIsOfferedForAHeaderThatSpansLinesWithATabInFrontOfALine(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class {|RH5404:A|} :
                                →IDisposable { public void Dispose() { } }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(ExpandWhitespaceMarkers(testCode), endOfLine));
    }

    /// <summary>
    /// Verifies that a record's parameter list that spans lines is kept in the header: its spacing and the column of its second
    /// line stay, and only the body is laid out
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5404-003")]
    public async Task VerifyARecordParameterListThatSpansLinesIsKept(string endOfLine)
    {
        const string testCode = """
                                record  {|RH5404:R|}(int  A,
                                          int B) { public int C => A; }
                                """;
        const string fixedCode = """
                                 record  R(int  A,
                                           int B)
                                 {
                                     public int C => A;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment in front of the opening brace of an empty type stays behind the header, which keeps its code, and
    /// that the braces go onto lines of their own and are not replaced by a semicolon
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5404-003")]
    public async Task VerifyACommentInFrontOfTheOpeningBraceOfAnEmptyTypeStaysBehindTheHeader(string endOfLine)
    {
        const string testCode = """
                                using System;

                                [Obsolete]  public  class {|RH5404:B|} /* c */ { }
                                """;
        const string fixedCode = """
                                 using System;

                                 [Obsolete]  public  class B /* c */
                                 {
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                public  class {|#0:A|} { int _a; }

                                public  struct {|#1:S|} { int _s; }
                                """;
        const string fixedCode = """
                                 public  class A
                                 {
                                     int _a;
                                 }

                                 public  struct S
                                 {
                                     int _s;
                                 }
                                 """;

        // Each fix lays out the braces and the members of its own declaration and keeps that declaration's header
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5404ElementMustNotBeOnSingleLineAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}