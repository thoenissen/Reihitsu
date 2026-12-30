using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.CodeAnalysis.Text;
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
    #region Constants

    /// <summary>
    /// The result of every order of the single fixes of three fields whose semicolons each begin the next line, and of Fix
    /// All
    /// </summary>
    private const string FieldsChainedBehindTheirSemicolonsFixed = """
                                                                   class C
                                                                   {
                                                                       int _a = 1;
                                                                       int _b = 2;
                                                                       int _c = 3;
                                                                   }
                                                                   """;

    #endregion // Constants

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

        await Verify(NormalizeToCarriageReturnLineFeed(testData),
                     NormalizeToCarriageReturnLineFeed(fixedData),
                     Diagnostics(RH5113DeclarationSemicolonMustStayOnDeclarationLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the spec example: in a file whose syntax error lies outside the declaration, the fix is offered and moves
    /// the semicolon behind the declaration, and the broken code stays as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5113-006")]
    public async Task SpecExampleFixIsOfferedInAFileWithASyntaxErrorOutsideTheDeclaration(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    private int _a
                                        {|RH5113:;|}

                                    void M(
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     private int _a;

                                     void M(
                                 }
                                 """;

        await VerifyCodeFixInAFileWithASyntaxError(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the spec example: a merge-conflict marker in front of the declaration's first token is no syntax error of
    /// the declaration, so the fix is offered, and the markers stay as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5113-006")]
    public async Task SpecExampleFixIsOfferedForADeclarationBelowAMergeConflictMarker(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                <<<<<<< HEAD
                                    int _a
                                        {|RH5113:;|}
                                =======
                                    int _b;
                                >>>>>>> other
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                 <<<<<<< HEAD
                                     int _a;
                                 =======
                                     int _b;
                                 >>>>>>> other
                                 }
                                 """;

        await VerifyCodeFixInAFileWithASyntaxError(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the spec example: an unterminated string literal in front of the gap is a syntax error of the declaration,
    /// so the fix is withheld while the diagnostic is still reported; the other unterminated literal kinds, whose token also
    /// ends at the line break, are withheld alike
    /// </summary>
    /// <param name="initializer">Unterminated literal that ends the declaration's initializer</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\"abc", "\n")]
    [DataRow("\"abc", "\r\n")]
    [DataRow("'a", "\n")]
    [DataRow("'a", "\r\n")]
    [DataRow("$\"abc", "\n")]
    [DataRow("$\"abc", "\r\n")]
    [DataRow("\"\"\"abc", "\n")]
    [DataRow("\"\"\"abc", "\r\n")]
    [DataRow("$\"\"\"abc", "\n")]
    [DataRow("$\"\"\"abc", "\r\n")]
    [Requirement("RH5113-006")]
    public async Task SpecExampleNoFixIsOfferedForADeclarationEndingInAnUnterminatedLiteral(string initializer, string endOfLine)
    {
        var testData = """
                       class C
                       {
                           object _a = INITIALIZER
                               {|RH5113:;|}
                       }
                       """.Replace("INITIALIZER", initializer);

        await VerifyNoCodeFixIsOfferedForADeclarationWithASyntaxError(testData, endOfLine);
    }

    /// <summary>
    /// Verifies that an unterminated string literal that ends the initializer of a property is a syntax error of the
    /// declaration, so the fix is withheld for a property as for a field
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5113-006")]
    public async Task NoFixIsOfferedForAPropertyWhoseInitializerEndsInAnUnterminatedLiteral(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    string P { get; } = "abc
                                        {|RH5113:;|}
                                }
                                """;

        await VerifyNoCodeFixIsOfferedForADeclarationWithASyntaxError(testData, endOfLine);
    }

    /// <summary>
    /// Verifies the spec example: the parser keeps the <c>]</c> in the gap as trivia of the <c>)</c> it inserted as missing,
    /// so the fix, which would delete it, is withheld while the diagnostic is still reported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5113-006")]
    public async Task SpecExampleNoFixIsOfferedForADeclarationWhoseGapHoldsTriviaOfAMissingToken(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int _a = M(1
                                        ] {|RH5113:;|}
                                }
                                """;

        await VerifyNoCodeFixIsOfferedForADeclarationWithASyntaxError(testData, endOfLine);
    }

    /// <summary>
    /// Verifies the spec example: the parser skipped the <c>)</c> in the gap, so the fix, which would delete it, is withheld
    /// while the diagnostic is still reported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5113-006")]
    public async Task SpecExampleNoFixIsOfferedForADeclarationWhoseGapHoldsASkippedToken(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int _a
                                        ) {|RH5113:;|}
                                }
                                """;

        await VerifyNoCodeFixIsOfferedForADeclarationWithASyntaxError(testData, endOfLine);
    }

    /// <summary>
    /// Verifies the spec example: an initializer without a value holds a missing expression in front of the gap, a syntax
    /// error of the declaration, so the fix is withheld although the gap holds only whitespace
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5113-006")]
    public async Task SpecExampleNoFixIsOfferedForADeclarationWhoseInitializerHasNoValue(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int _a =
                                        {|RH5113:;|}
                                }
                                """;

        await VerifyNoCodeFixIsOfferedForADeclarationWithASyntaxError(testData, endOfLine);
    }

    /// <summary>
    /// Verifies that a merge-conflict marker in the gap in front of the semicolon is a syntax error of the declaration, so
    /// the fix, which would delete it, is withheld while the diagnostic is still reported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5113-006")]
    public async Task NoFixIsOfferedForADeclarationWhoseGapHoldsAMergeConflictMarker(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int _a
                                <<<<<<< HEAD
                                        {|RH5113:;|}
                                }
                                """;

        await VerifyNoCodeFixIsOfferedForADeclarationWithASyntaxError(testData, endOfLine);
    }

    /// <summary>
    /// Verifies that a syntax error at the start of the declaration, far from the gap in front of the semicolon, is a syntax
    /// error of the declaration, so the fix is withheld while the diagnostic is still reported: the checked span reaches from
    /// the declaration's first token, not only from the token in front of the gap
    /// </summary>
    /// <param name="declarationStart">Broken start of the declaration, in front of its identifier</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("[A int", "\n")]
    [DataRow("[A int", "\r\n")]
    [DataRow("(int)", "\n")]
    [DataRow("(int)", "\r\n")]
    [Requirement("RH5113-006")]
    public async Task NoFixIsOfferedForADeclarationWithASyntaxErrorAtItsFirstTokens(string declarationStart, string endOfLine)
    {
        var testData = """
                       class C
                       {
                           DECLARATION_START _a
                               {|RH5113:;|}
                       }
                       """.Replace("DECLARATION_START", declarationStart);

        await AssertEverySyntaxErrorLiesInFrontOfTheIdentifier(testData, "_a", endOfLine);
        await VerifyNoCodeFixIsOfferedForADeclarationWithASyntaxError(testData, endOfLine);
    }

    /// <summary>
    /// Verifies that a token the parser skipped behind the semicolon, kept as the semicolon's trailing trivia, is not part of
    /// the declaration's checked span, so the fix is offered and leaves the skipped token as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5113-006")]
    public async Task FixIsOfferedForADeclarationWhoseSemicolonIsFollowedByASkippedTokenInItsTrailingTrivia(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int _a
                                        {|RH5113:;|} )
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int _a; )
                                 }
                                 """;

        await AssertTheSemicolonOfTheFieldHoldsASkippedTokenInItsTrailingTrivia(testData, endOfLine);
        await VerifyCodeFixInAFileWithASyntaxError(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix is offered for an event field, a property, and a delegate in a file whose syntax error lies
    /// outside them, as for a field
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5113-006")]
    public async Task FixIsOfferedForEveryDeclarationKindInAFileWithASyntaxErrorOutsideIt(string endOfLine)
    {
        const string testData = """
                                using System;

                                delegate void D()
                                    {|RH5113:;|}

                                class C
                                {
                                    event Action E
                                        {|RH5113:;|}
                                    int P { get; } = 5
                                        {|RH5113:;|}

                                    void M(
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 delegate void D();

                                 class C
                                 {
                                     event Action E;
                                     int P { get; } = 5;

                                     void M(
                                 }
                                 """;

        await VerifyCodeFixInAFileWithASyntaxError(testData, fixedData, endOfLine, 3);
    }

    /// <summary>
    /// Verifies that the fix is offered for a declaration whose semicolon shares its line with a broken member behind it,
    /// and gives that member a line of its own, with the broken code kept as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5113-006")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixIsOfferedForADeclarationWhoseSemicolonSharesItsLineWithABrokenMember(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int _a
                                        {|RH5113:;|} void M(
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int _a;
                                     void M(
                                 }
                                 """;

        await VerifyCodeFixInAFileWithASyntaxError(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that Fix All, in a document that holds a declaration without a syntax error and one that holds an
    /// unterminated string literal, moves only the semicolon of the first one, in one iteration, and that the second one
    /// stays reported without a fix
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5113-006")]
    [Requirement("SHARED-FIX-002")]
    public async Task FixAllInAFileWithASyntaxErrorFixesOnlyTheDeclarationsWithoutOne(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int _a
                                        {|RH5113:;|}

                                    string _b = "abc
                                        {|RH5113:;|}
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int _a;

                                     string _b = "abc
                                         {|RH5113:;|}
                                 }
                                 """;
        var source = ConvertEndOfLine(testData, endOfLine);
        var fixedSource = ConvertEndOfLine(fixedData, endOfLine);

        await Verify(source,
                     fixedSource,
                     test =>
                     {
                         test.CompilerDiagnostics = CompilerDiagnostics.None;
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.NumberOfIncrementalIterations = 1;
                         test.NumberOfFixAllIterations = 1;
                     });

        var singleFixed = await ApplyCodeFixAsync(RemoveMarkup(source));

        Assert.AreEqual(RemoveMarkup(fixedSource), singleFixed);
        Assert.IsNull(await TryApplyCodeFixAsync(singleFixed), "No code fix may be offered for the declaration that holds the unterminated literal.");
    }

    /// <summary>
    /// Verifies that a malformed documentation comment in front of the declaration's first token, which the parser reports
    /// as a warning, does not withhold the fix in a file whose syntax error lies outside the declaration
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5113-006")]
    public async Task FixIsOfferedBelowAMalformedDocumentationCommentInAFileWithASyntaxError(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    /// <summary>A</summar>
                                    int _a
                                        {|RH5113:;|}

                                    void M(
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     /// <summary>A</summar>
                                     int _a;

                                     void M(
                                 }
                                 """;

        await VerifyCodeFixInDocumentationMode(testData, fixedData, endOfLine, DocumentationMode.Diagnose, CompilerDiagnostics.None, false);
    }

    /// <summary>
    /// Verifies that a malformed documentation comment between the declaration's modifier and its type, a warning inside
    /// the declaration, does not withhold the fix in a file whose syntax error lies outside the declaration, because only
    /// an error counts
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5113-006")]
    public async Task FixIsOfferedForADeclarationThatHoldsAWarningInAFileWithASyntaxError(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    private /// <summary>A</summar>
                                    int _a
                                        {|RH5113:;|}

                                    void M(
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     private /// <summary>A</summar>
                                     int _a;

                                     void M(
                                 }
                                 """;

        await VerifyCodeFixInDocumentationMode(testData, fixedData, endOfLine, DocumentationMode.Diagnose, CompilerDiagnostics.None, true);
    }

    /// <summary>
    /// Verifies that the fix stays offered in a file without a syntax error below a malformed documentation comment, which the
    /// parser reports as a warning
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5113-003")]
    public async Task FixIsOfferedBelowAMalformedDocumentationCommentInAFileWithoutASyntaxError(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    /// <summary>A</summar>
                                    int _a
                                        {|RH5113:;|}
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     /// <summary>A</summar>
                                     int _a;
                                 }
                                 """;

        await VerifyCodeFixInDocumentationMode(testData, fixedData, endOfLine, DocumentationMode.Diagnose, CompilerDiagnostics.Errors, false);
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
    /// Verifies that a declaration whose semicolon the fix would move, and which shares its line with a member in front of it
    /// across a comment, gets no fix: a comment that RH5104 reports stands on a line that the fix would change, so the
    /// diagnostic is reported and no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-017")]
    public async Task VerifyACommentBetweenTheDeclarationAndAMemberInFrontWithholdsTheFix(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  int _b; /* c */ int _a
                                      {|RH5113:;|}
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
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
    /// Verifies the spec example: the fix is offered for a declaration whose variable declaration holds a comment, a shape
    /// the formatter refuses, and moves only the semicolon, with the comment kept as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5113-005")]
    public async Task SpecExampleFixIsOfferedForADeclarationWithACommentInsideItsVariableDeclaration(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int /* c */ _a,
                                            _b
                                        {|RH5113:;|}
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int /* c */ _a,
                                             _b;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix is offered for a declaration whose variable declaration holds a <c>/** */</c> comment, whether the
    /// parser reads it as documentation or not, and moves only the semicolon, with the comment kept as written
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the document</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(DocumentationMode.Parse, "\n")]
    [DataRow(DocumentationMode.Parse, "\r\n")]
    [DataRow(DocumentationMode.Diagnose, "\n")]
    [DataRow(DocumentationMode.Diagnose, "\r\n")]
    [DataRow(DocumentationMode.None, "\n")]
    [DataRow(DocumentationMode.None, "\r\n")]
    [Requirement("RH5113-005")]
    public async Task FixIsOfferedForADeclarationWithADocumentationStyleCommentInsideItsVariableDeclaration(DocumentationMode documentationMode,
                                                                                                            string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int /** c */ _a,
                                            _b
                                        {|RH5113:;|}
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int /** c */ _a,
                                             _b;
                                 }
                                 """;

        await VerifyCodeFixInDocumentationMode(testData, fixedData, endOfLine, documentationMode, CompilerDiagnostics.Errors, null);
    }

    /// <summary>
    /// Verifies the fix is offered for the declaration without the comment, and moves the semicolon behind the declaration
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5113-003")]
    public async Task FixIsOfferedForTheDeclarationWithoutTheComment(string endOfLine)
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
    /// Verifies the spec example: the fix is offered for a field declaration with several declarators and a directive between
    /// them, a shape the formatter refuses, and moves only the semicolon, with the directives kept as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5113-005")]
    public async Task SpecExampleFixIsOfferedForACombinedFieldWithADirectiveBetweenItsDeclarators(string endOfLine)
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
        const string fixedData = """
                                 class C
                                 {
                                     private int _a,
                                 #pragma warning disable CS0169
                                         _b;
                                 #pragma warning restore CS0169
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the spec example: the fix is offered for a property whose initializer holds a comment behind its <c>=</c>,
    /// a shape the formatter refuses, and moves only the semicolon, with the comment kept as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5113-005")]
    public async Task SpecExampleFixIsOfferedForAPropertyWithACommentBehindTheEqualsOfItsInitializer(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int P { get; } =
                                        /* five */
                                        5
                                        {|RH5113:;|}
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int P { get; } =
                                         /* five */
                                         5;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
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

    /// <summary>
    /// Verifies that every order of the single fixes of three fields whose semicolons each begin the next line, the next
    /// field starting behind the semicolon, gives the result of Fix All: each field's chain starts on the line of the first
    /// field, which begins with a member, under LF and CRLF
    /// </summary>
    /// <param name="order">The names of the fields in the order their fixes are applied</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("abc", "\n")]
    [DataRow("abc", "\r\n")]
    [DataRow("acb", "\n")]
    [DataRow("acb", "\r\n")]
    [DataRow("bac", "\n")]
    [DataRow("bac", "\r\n")]
    [DataRow("bca", "\n")]
    [DataRow("bca", "\r\n")]
    [DataRow("cab", "\n")]
    [DataRow("cab", "\r\n")]
    [DataRow("cba", "\n")]
    [DataRow("cba", "\r\n")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("SHARED-FIX-007")]
    public async Task EveryOrderOfTheSingleFixesOfFieldsChainedBehindTheirSemicolonsGivesTheResultOfFixAll(string order, string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int _a = 1
                                        ; int _b = 2
                                        ; int _c = 3
                                        ;
                                }
                                """;

        var actual = await ApplyCodeFixesAtInOrderAsync(ConvertEndOfLine(testData, endOfLine),
                                                        RH5113DeclarationSemicolonMustStayOnDeclarationLineAnalyzer.DiagnosticId,
                                                        order.Select(name => (Func<SyntaxNode, Location>)(root => root.DescendantNodes()
                                                                                                                      .OfType<FieldDeclarationSyntax>()
                                                                                                                      .Single(field => field.Declaration.Variables.Single().Identifier.ValueText
                                                                                                                                       == "_" + name)
                                                                                                                      .SemicolonToken
                                                                                                                      .GetLocation()))
                                                             .ToArray());

        Assert.AreEqual(ConvertEndOfLine(FieldsChainedBehindTheirSemicolonsFixed, endOfLine),
                        actual,
                        $"The fixes applied in the order {order} must give the result of Fix All.");

        await Verify(actual);
    }

    /// <summary>
    /// Verifies that Fix All of three fields whose semicolons each begin the next line, the next field starting behind the
    /// semicolon, gives the result of the single fixes in document order, in one iteration, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixAllOfThreeFieldsChainedBehindTheirSemicolonsEqualsTheSingleFixesInOneIteration(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int _a = 1
                                        {|RH5113:;|} int _b = 2
                                        {|RH5113:;|} int _c = 3
                                        {|RH5113:;|}
                                }
                                """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, FieldsChainedBehindTheirSemicolonsFixed, endOfLine);
    }

    /// <summary>
    /// Verifies the change doc's example: the closing brace of the type behind the semicolon that the fix moves onto the
    /// declaration's line gets a line of its own, in the column of the line on which the type starts, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixGivesTheClosingBraceThatTheMovedSemicolonReachesALineOfItsOwn(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int _a;
                                    int _b
                                        {|RH5113:;|} }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int _a;
                                     int _b;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that no fix is offered where only a comment that spans several lines separates the changed member from another member,
    /// under LF and CRLF
    /// </summary>
    /// <param name="members">Members of the type, with markup for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("int _q\n        {|RH5113:;|} /** c\n        d */ int _a;")]
    [DataRow("int _q\n        {|RH5113:;|} /** c\n        d */ /** e\n        f */ int _a;")]
    [DataRow("int _a; int _q\n        {|RH5113:;|} /** c\n        d */ int _b;")]
    [DataRow("int _a; /** c\n        d */ int _q\n        {|RH5113:;|}")]
    [DataRow("int _a; /** c\n        d */ int _q\n        {|RH5113:;|} int _b;")]
    [DataRow("int _a; /* c\n        d */ [System.Obsolete]\n    int _q\n        {|RH5113:;|}")]
    [Requirement("RH5113-005")]
    [Requirement("SHARED-FIX-020")]
    public async Task NoFixIsOfferedWhereOnlyACommentOnSeveralLinesSeparatesTheMemberFromAnotherOne(string members)
    {
        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed($"class C\n{{\n    {members}\n}}");
    }

    /// <summary>
    /// Verifies that the fix stays offered behind an opening brace, a comment that starts a line of its own, and a line break
    /// behind the comment, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-020")]
    public async Task FixIsOfferedWhereTheMemberInFrontDoesNotShareTheLineOfTheComment(string endOfLine)
    {
        const string source = """
                              class C
                              { /** a
                                      b */ int _p
                                      {|RH5113:;|}

                                  int _a;
                                  /** c
                                      d */ int _q
                                      {|RH5113:;|}

                                  int _b; /** e
                                      f */
                                  int _r
                                      {|RH5113:;|}
                              }
                              """;

        const string fixedSource = """
                                   class C
                                   { /** a
                                           b */ int _p;

                                       int _a;
                                       /** c
                                           d */ int _q;

                                       int _b; /** e
                                           f */
                                       int _r;
                                   }
                                   """;

        await VerifyEachCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix stays offered where a line comment or a directive stands between the comment and the member behind
    /// it, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-020")]
    public async Task FixIsOfferedWhereALineCommentOrADirectiveEndsTheLineOfTheComment(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  int _q
                                      {|RH5113:;|} /** c
                                      d */ // e
                                  int _b;

                                  int _t
                                      {|RH5113:;|} /** c
                                      d */
                              #pragma warning disable CS0169
                                  int _e;
                              }
                              """;

        const string fixedSource = """
                                   class C
                                   {
                                       int _q; /** c
                                           d */ // e
                                       int _b;

                                       int _t; /** c
                                           d */
                                   #pragma warning disable CS0169
                                       int _e;
                                   }
                                   """;

        await VerifyEachCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Verifies, in a document that holds a syntax error, the diagnostics marked in the source and the result of the code
    /// fix with every line break of both texts written as <paramref name="endOfLine"/>, and asserts that applying the fix
    /// once per marked diagnostic to the source without markup returns exactly the expected text, line endings included
    /// </summary>
    /// <param name="source">The source text with markup for every expected diagnostic</param>
    /// <param name="fixedSource">The expected fixed source text, without markup</param>
    /// <param name="endOfLine">Line break of both texts</param>
    /// <param name="fixCount">Number of marked diagnostics, each of which the fix corrects</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyCodeFixInAFileWithASyntaxError(string source, string fixedSource, string endOfLine, int fixCount = 1)
    {
        var sourceWithEndOfLine = ConvertEndOfLine(source, endOfLine);
        var fixedSourceWithEndOfLine = ConvertEndOfLine(fixedSource, endOfLine);
        var currentSource = RemoveMarkup(sourceWithEndOfLine);

        Assert.Contains(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error,
                        CSharpSyntaxTree.ParseText(currentSource).GetDiagnostics(),
                        "The source must hold a syntax error.");

        await Verify(sourceWithEndOfLine, fixedSourceWithEndOfLine, test => test.CompilerDiagnostics = CompilerDiagnostics.None);

        for (var fixIndex = 0; fixIndex < fixCount; fixIndex++)
        {
            currentSource = await ApplyCodeFixAsync(currentSource);
        }

        Assert.AreEqual(fixedSourceWithEndOfLine, currentSource);
    }

    /// <summary>
    /// Asserts, with every line break written as <paramref name="endOfLine"/>, that the source holds a syntax error and that
    /// every syntax error of it ends in front of the identifier, so none lies at or next to the gap behind the identifier
    /// </summary>
    /// <param name="source">The source text with markup</param>
    /// <param name="identifierText">Text of the identifier, which occurs once in the source</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task AssertEverySyntaxErrorLiesInFrontOfTheIdentifier(string source, string identifierText, string endOfLine)
    {
        var tree = CSharpSyntaxTree.ParseText(RemoveMarkup(ConvertEndOfLine(source, endOfLine)));
        var root = await tree.GetRootAsync();
        var identifier = root.DescendantTokens().Single(token => token.ValueText == identifierText);
        var errors = tree.GetDiagnostics().Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error).ToList();

        Assert.IsNotEmpty(errors, "The source must hold a syntax error.");
        Assert.IsTrue(errors.TrueForAll(diagnostic => diagnostic.Location.SourceSpan.End <= identifier.SpanStart),
                      "Every syntax error must lie in front of the identifier.");
    }

    /// <summary>
    /// Asserts, with every line break written as <paramref name="endOfLine"/>, that the semicolon of the one field of the
    /// source holds a skipped token in its trailing trivia
    /// </summary>
    /// <param name="source">The source text with markup</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task AssertTheSemicolonOfTheFieldHoldsASkippedTokenInItsTrailingTrivia(string source, string endOfLine)
    {
        var root = await CSharpSyntaxTree.ParseText(RemoveMarkup(ConvertEndOfLine(source, endOfLine))).GetRootAsync();
        var semicolon = root.DescendantNodes().OfType<FieldDeclarationSyntax>().Single().SemicolonToken;

        Assert.Contains(trivia => trivia.IsKind(SyntaxKind.SkippedTokensTrivia),
                        semicolon.TrailingTrivia,
                        "The skipped token must be trailing trivia of the semicolon.");
    }

    /// <summary>
    /// Verifies, with every line break written as <paramref name="endOfLine"/>, that the source holds a syntax error inside
    /// the declaration that owns the reported semicolon, that the analyzer reports exactly the diagnostics marked in it, and
    /// that the code fix registers no action for any of them
    /// </summary>
    /// <param name="source">The source text with markup for every expected diagnostic</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyNoCodeFixIsOfferedForADeclarationWithASyntaxError(string source, string endOfLine)
    {
        var sourceWithEndOfLine = ConvertEndOfLine(source, endOfLine);
        var tree = CSharpSyntaxTree.ParseText(RemoveMarkup(sourceWithEndOfLine));
        var root = await tree.GetRootAsync();
        var declaration = root.DescendantNodes()
                              .OfType<MemberDeclarationSyntax>()
                              .Last(node => node is BaseFieldDeclarationSyntax or BasePropertyDeclarationSyntax or DelegateDeclarationSyntax);
        var declarationSpan = TextSpan.FromBounds(declaration.SpanStart, declaration.GetLastToken().Span.End);

        Assert.Contains(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error
                                      && declarationSpan.IntersectsWith(diagnostic.Location.SourceSpan),
                        tree.GetDiagnostics(),
                        "The declaration must hold a syntax error.");

        await VerifyNoCodeFixIsOffered(sourceWithEndOfLine, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies, in the given documentation mode and with every line break written as <paramref name="endOfLine"/>, the
    /// diagnostic marked in the source and the result of the code fix, and asserts that the fix applied to the source without
    /// markup returns exactly the expected text, line endings included
    /// </summary>
    /// <param name="source">The source text with markup for the one expected diagnostic, on the last semicolon of the text that is not missing</param>
    /// <param name="fixedSource">The expected fixed source text, without markup</param>
    /// <param name="endOfLine">Line break of both texts</param>
    /// <param name="documentationMode">Documentation mode of the document</param>
    /// <param name="compilerDiagnostics">Compiler diagnostics the verification compares</param>
    /// <param name="warningInsideDeclaration">
    /// <see langword="null"/> when the source need not hold a parser warning; otherwise, whether the warning the source must
    /// hold lies inside the reported declaration, from its first token through its semicolon, or in front of it. The
    /// declaration holds no syntax error in either case
    /// </param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyCodeFixInDocumentationMode(string source,
                                                               string fixedSource,
                                                               string endOfLine,
                                                               DocumentationMode documentationMode,
                                                               CompilerDiagnostics compilerDiagnostics,
                                                               bool? warningInsideDeclaration)
    {
        var sourceWithEndOfLine = ConvertEndOfLine(source, endOfLine);
        var fixedSourceWithEndOfLine = ConvertEndOfLine(fixedSource, endOfLine);
        var plainSource = RemoveMarkup(sourceWithEndOfLine);

        if (warningInsideDeclaration != null)
        {
            var tree = CSharpSyntaxTree.ParseText(plainSource, new CSharpParseOptions(documentationMode: documentationMode));
            var root = await tree.GetRootAsync();
            var declaration = root.DescendantNodes().OfType<FieldDeclarationSyntax>().Single();
            var declarationSpan = TextSpan.FromBounds(declaration.SpanStart, declaration.SemicolonToken.Span.End);
            var diagnostics = tree.GetDiagnostics().ToList();

            Assert.Contains(diagnostic => diagnostic.Severity == DiagnosticSeverity.Warning
                                          && declarationSpan.Contains(diagnostic.Location.SourceSpan) == warningInsideDeclaration.Value,
                            diagnostics,
                            "The source must hold the parser warning where the test expects it.");
            Assert.DoesNotContain(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error
                                                && declarationSpan.IntersectsWith(diagnostic.Location.SourceSpan),
                                  diagnostics,
                                  "The declaration must hold no syntax error.");
        }

        await Verify(sourceWithEndOfLine,
                     fixedSourceWithEndOfLine,
                     test =>
                     {
                         test.CompilerDiagnostics = compilerDiagnostics;
                         test.SolutionTransforms.Add((solution, projectId) => ApplyDocumentationModeToTestProject(solution,
                                                                                                                  projectId,
                                                                                                                  documentationMode));
                     });

        var actions = await GetCodeFixActionsAsync(plainSource,
                                                   RH5113DeclarationSemicolonMustStayOnDeclarationLineAnalyzer.DiagnosticId,
                                                   root => root.DescendantTokens()
                                                               .Last(token => token.IsKind(SyntaxKind.SemicolonToken) && token.IsMissing == false)
                                                               .GetLocation(),
                                                   documentationMode);

        Assert.IsNotEmpty(actions, "The code fix must be offered.");

        var operations = await actions[0].GetOperationsAsync(CancellationToken.None);
        var changedDocument = operations.OfType<ApplyChangesOperation>().Single().ChangedSolution.Projects.Single().Documents.Single();
        var text = await changedDocument.GetTextAsync(CancellationToken.None);

        Assert.AreEqual(fixedSourceWithEndOfLine, text.ToString());
    }

    #endregion // Methods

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