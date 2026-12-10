using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5113DeclarationSemicolonMustStayOnDeclarationLineAnalyzer"/>
/// </summary>
[TestClass]
public class RH5113DeclarationSemicolonMustStayOnDeclarationLineAnalyzerTests : BatchCodeFixTestsBase<RH5113DeclarationSemicolonMustStayOnDeclarationLineAnalyzer, RH5113DeclarationSemicolonMustStayOnDeclarationLineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifying diagnostics for field declaration with semicolon on a new line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5113-001")]
    [Requirement("RH5113-002")]
    [Requirement("RH5113-003")]
    public async Task VerifyDiagnosticsForFieldDeclarationWithSemicolonOnNewLine()
    {
        const string testData = """
                                namespace TestNamespace
                                {
                                    internal class TestClass
                                    {
                                        private int _value
                                            {|#0:;|}
                                    }
                                }
                                """;

        const string fixedData = """
                                 namespace TestNamespace
                                 {
                                     internal class TestClass
                                     {
                                         private int _value;
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5113DeclarationSemicolonMustStayOnDeclarationLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying diagnostics for constant field declaration with semicolon on a new line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5113-001")]
    [Requirement("RH5113-002")]
    [Requirement("RH5113-003")]
    public async Task VerifyDiagnosticsForConstantFieldDeclarationWithSemicolonOnNewLine()
    {
        const string testData = """
                                namespace TestNamespace
                                {
                                    internal class TestClass
                                    {
                                        private const int Limit = 10
                                            {|#0:;|}
                                    }
                                }
                                """;

        const string fixedData = """
                                 namespace TestNamespace
                                 {
                                     internal class TestClass
                                     {
                                         private const int Limit = 10;
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5113DeclarationSemicolonMustStayOnDeclarationLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying diagnostics for event field declaration with semicolon on a new line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5113-001")]
    [Requirement("RH5113-002")]
    [Requirement("RH5113-003")]
    public async Task VerifyDiagnosticsForEventFieldDeclarationWithSemicolonOnNewLine()
    {
        const string testData = """
                                namespace TestNamespace
                                {
                                    internal class TestClass
                                    {
                                        public event System.EventHandler Changed
                                            {|#0:;|}
                                    }
                                }
                                """;

        const string fixedData = """
                                 namespace TestNamespace
                                 {
                                     internal class TestClass
                                     {
                                         public event System.EventHandler Changed;
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5113DeclarationSemicolonMustStayOnDeclarationLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying diagnostics for delegate declaration with semicolon on a new line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5113-001")]
    [Requirement("RH5113-002")]
    [Requirement("RH5113-003")]
    public async Task VerifyDiagnosticsForDelegateDeclarationWithSemicolonOnNewLine()
    {
        const string testData = """
                                namespace TestNamespace
                                {
                                    internal class TestClass
                                    {
                                        public delegate void Handler(int value)
                                            {|#0:;|}
                                    }
                                }
                                """;

        const string fixedData = """
                                 namespace TestNamespace
                                 {
                                     internal class TestClass
                                     {
                                         public delegate void Handler(int value);
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5113DeclarationSemicolonMustStayOnDeclarationLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying diagnostics for field declaration with initializer and semicolon on a new line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5113-001")]
    [Requirement("RH5113-002")]
    [Requirement("RH5113-003")]
    public async Task VerifyDiagnosticsForFieldDeclarationWithInitializerAndSemicolonOnNewLine()
    {
        const string testData = """
                                namespace TestNamespace
                                {
                                    internal class TestClass
                                    {
                                        private int _value = 42
                                            {|#0:;|}
                                    }
                                }
                                """;

        const string fixedData = """
                                 namespace TestNamespace
                                 {
                                     internal class TestClass
                                     {
                                         private int _value = 42;
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5113DeclarationSemicolonMustStayOnDeclarationLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying no diagnostic is reported when the field declaration semicolon stays on the declaration line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5113-001")]
    public async Task VerifyNoDiagnosticForCompliantFieldDeclaration()
    {
        const string testData = """
                                namespace TestNamespace
                                {
                                    internal class TestClass
                                    {
                                        private int _value;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying no diagnostic is reported when the event field declaration semicolon stays on the declaration line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5113-001")]
    public async Task VerifyNoDiagnosticForCompliantEventFieldDeclaration()
    {
        const string testData = """
                                namespace TestNamespace
                                {
                                    internal class TestClass
                                    {
                                        public event System.EventHandler Changed;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying no diagnostic is reported when the delegate declaration semicolon stays on the declaration line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5113-001")]
    public async Task VerifyNoDiagnosticForCompliantDelegateDeclaration()
    {
        const string testData = """
                                namespace TestNamespace
                                {
                                    internal delegate void Handler(int value);
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying the code fix is offered when an unrelated single-line comment sits above the field but the join
    /// gap itself is comment-free
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5113-003")]
    public async Task VerifyCodeFixOfferedWhenUnrelatedCommentPrecedesField()
    {
        const string testData = """
                                namespace TestNamespace
                                {
                                    internal class TestClass
                                    {
                                        // The current value
                                        private int _value
                                            {|#0:;|}
                                    }
                                }
                                """;

        const string fixedData = """
                                 namespace TestNamespace
                                 {
                                     internal class TestClass
                                     {
                                         // The current value
                                         private int _value;
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5113DeclarationSemicolonMustStayOnDeclarationLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying no diagnostic is reported when a comment sits in the gap between the declaration and its
    /// terminating semicolon, because the formatter refuses to collapse the semicolon across that comment.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5113-001")]
    [Requirement("SHARED-JOIN-001")]
    public async Task VerifyNoDiagnosticWhenCommentSitsInSemicolonGap()
    {
        const string testData = """
                                namespace TestNamespace
                                {
                                    internal class TestClass
                                    {
                                        private int _value = 1 // note
                                            ;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying no diagnostic is reported when a preprocessor directive sits in the gap between the declaration and
    /// its terminating semicolon, because the formatter refuses to collapse the semicolon across that directive.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5113-001")]
    [Requirement("SHARED-JOIN-001")]
    public async Task VerifyNoDiagnosticWhenDirectiveSitsInSemicolonGap()
    {
        const string testData = """
                                namespace TestNamespace
                                {
                                    internal class TestClass
                                    {
                                        private int _value = 1
                                #if FEATURE
                                #endif
                                            ;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying diagnostics for a property declaration with an initializer whose terminating semicolon sits on a
    /// new line, so the rule covers the same member kinds the formatter joins.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5113-001")]
    [Requirement("RH5113-002")]
    [Requirement("RH5113-003")]
    public async Task VerifyDiagnosticsForPropertyDeclarationWithSemicolonOnNewLine()
    {
        const string testData = """
                                namespace TestNamespace
                                {
                                    internal class TestClass
                                    {
                                        public int Value { get; set; } = 1
                                            {|#0:;|}
                                    }
                                }
                                """;

        const string fixedData = """
                                 namespace TestNamespace
                                 {
                                     internal class TestClass
                                     {
                                         public int Value { get; set; } = 1;
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5113DeclarationSemicolonMustStayOnDeclarationLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying no diagnostic is reported for an expression-bodied property whose terminating semicolon sits on a
    /// new line, because the formatter deliberately leaves an expression body wrapped.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5113-001")]
    public async Task VerifyNoDiagnosticForExpressionBodiedPropertyWithSemicolonOnNewLine()
    {
        const string testData = """
                                namespace TestNamespace
                                {
                                    internal class TestClass
                                    {
                                        public int Value => 1
                                            ;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying no diagnostic is reported when a block comment ends in front of the semicolon on its line, because the
    /// gap in front of the semicolon holds it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5113-001")]
    [Requirement("SHARED-JOIN-001")]
    public async Task VerifyNoDiagnosticWhenCommentPrecedesTheSemicolon()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    private int _value = 1
                                        /* note */ ;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying no diagnostic is reported when disabled text sits in the gap in front of the semicolon
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5113-001")]
    [Requirement("SHARED-JOIN-001")]
    public async Task VerifyNoDiagnosticWhenDisabledTextSitsInSemicolonGap()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    private int _value = 1
                                #if false
                                        + 2
                                #endif
                                        ;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying the fix moves the semicolon behind the declaration under CRLF line endings and keeps them
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5113-003")]
    public async Task VerifyFieldDeclarationIsFixedWithCrLf()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    private int _value
                                        {|#0:;|}
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     private int _value;
                                 }
                                 """;

        await Verify(NormalizeToCarriageReturnLineFeed(testData), NormalizeToCarriageReturnLineFeed(fixedData), Diagnostics(RH5113DeclarationSemicolonMustStayOnDeclarationLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the fix, which moves only the semicolon, is still not offered in a file with a syntax error, while
    /// the diagnostic is still reported, and that it is offered once the syntax error is gone
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5113-004")]
    public async Task NoFixIsOfferedInAFileWithASyntaxError()
    {
        const string source = """
                              namespace TestNamespace
                              {
                                  internal class TestClass
                                  {
                                      private int _first
                                          ;
                                      private int _second
                                          ;
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOfferedOnceASyntaxErrorIsAdded(source);
    }

    /// <summary>
    /// Verifies the spec example: the fix moves only the semicolon behind the declaration, while the one-line
    /// documentation comment and the spacing of the declaration stay as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5113-003")]
    [Requirement("SHARED-FIX-006")]
    public async Task VerifyFixMovesOnlyTheSemicolonAndKeepsTheDocumentationComment(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    /// <summary>A</summary>
                                    int  _a
                                        {|RH5113:;|}
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     /// <summary>A</summary>
                                     int  _a;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a declaration whose semicolon the fix moves, and which shares its line with a member in front of
    /// it, starts on the next line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task VerifyFixGivesADeclarationThatSharesItsLineWithAMemberInFrontALineOfItsOwn(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int _b; int _a
                                        {|RH5113:;|}
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int _b;
                                     int _a;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a declaration whose semicolon the fix moves, and which shares its line with a member in front of it
    /// across a comment, starts on the next line, and the comment stays behind the member in front
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task VerifyFixSeparatesADeclarationFromAMemberInFrontAcrossAComment(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int _b; /* c */ int _a
                                        {|RH5113:;|}
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int _b; /* c */
                                     int _a;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that no blank line is inserted above a comment that leads the declaration whose semicolon the fix moves
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-006")]
    public async Task VerifyFixInsertsNoBlankLineAboveCommentThatLeadsTheDeclaration(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int _b;
                                    // c
                                    int _a
                                        {|RH5113:;|}
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int _b;
                                     // c
                                     int _a;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the spec example: a declaration whose variable declaration holds a comment, a shape the formatter refuses,
    /// is reported, and no fix is offered, although the gap in front of the semicolon holds no comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5113-004")]
    public async Task SpecExampleNoFixIsOfferedForADeclarationWithACommentInsideItsVariableDeclaration(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int /* c */ _a
                                        {|RH5113:;|}
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData.Replace("\r\n", "\n").Replace("\n", endOfLine));
    }

    /// <summary>
    /// Verifies the spec example: the same declaration without the comment is offered the fix, which moves the semicolon
    /// behind the declaration
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5113-004")]
    public async Task SpecExampleFixIsOfferedForTheDeclarationWithoutTheComment(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int _a
                                        {|RH5113:;|}
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int _a;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix is withheld for a field declaration with several declarators and a directive between them, a shape
    /// the formatter refuses, although the gap in front of the semicolon holds no directive
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-010")]
    [Requirement("FMT-UNSUP-010")]
    public async Task NoFixIsOfferedForACombinedFieldWithADirectiveBetweenItsDeclarators()
    {
        const string testData = """
                                class C
                                {
                                    private int _a,
                                #pragma warning disable CS0169
                                        _b
                                        {|RH5113:;|}
                                #pragma warning restore CS0169
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifies that Fix All of two reported fields, the second starting on the line of the first one's semicolon and a third
    /// field starting on the line of the second one's semicolon, gives the result of the single fixes one after another, in
    /// one iteration, with every field on a line of its own, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixAllOfTwoFieldsChainedAcrossLinesBeforeAThirdFieldEqualsTheSingleFixesInOneIteration(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int _a
                                        {|RH5113:;|} int _b
                                        {|RH5113:;|} int _c;
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int _a;
                                     int _b;
                                     int _c;
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                namespace TestNamespace
                                {
                                    internal class TestClass
                                    {
                                        private int _first
                                            {|#0:;|}
                                        private int _second
                                            {|#1:;|}
                                    }
                                }
                                """;

        const string fixedCode = """
                                 namespace TestNamespace
                                 {
                                     internal class TestClass
                                     {
                                         private int _first;
                                         private int _second;
                                     }
                                 }
                                 """;

        // Each fix only reformats its own field declaration node, and a field declaration can never nest inside
        // another field declaration, so the two declarations here can never share or abut a text span;
        // interference is structurally unreachable for this rule's fix, so this proves both occurrences are
        // corrected independently
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5113DeclarationSemicolonMustStayOnDeclarationLineAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}