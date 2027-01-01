using System.Collections.Immutable;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Tests where <see cref="RH5123FirstStatementOfSwitchSectionMustStartOnItsOwnLineCodeFixProvider"/> puts the first
/// statement of a switch section, and where it offers no fix
/// </summary>
[TestClass]
public class RH5123FirstStatementOfSwitchSectionMustStartOnItsOwnLineCodeFixTests : BatchCodeFixTestsBase<RH5123FirstStatementOfSwitchSectionMustStartOnItsOwnLineAnalyzer, RH5123FirstStatementOfSwitchSectionMustStartOnItsOwnLineCodeFixProvider>
{
    #region Properties

    /// <summary>
    /// Test context
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Tests

    /// <summary>
    /// Verifies that the fix moves only the line on which the statement starts, one level below the line of the first
    /// label of its section, and that the later lines of the statement and the code behind it stay as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5123-004")]
    [Requirement("SHARED-STMT-007")]
    public async Task OnlyTheLineOnWhichTheStatementStartsMoves(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(int x, bool b)
                                    {
                                        switch (x)
                                        {
                                            case 1: {|RH5123:A();|} break;
                                            case 2: {|RH5123:if (b)
                                                {
                                                    A();
                                                }|}
                                                break;
                                            case 3: {|RH5123:{
                                                A();
                                                break;
                                            }|}
                                            case 4: {|RH5123:B(1,
                                                      2);|}
                                                break;
                                            case 5: case 6: {|RH5123:A();|}
                                                break;
                                        }
                                    }

                                    void A()
                                    {
                                    }

                                    void B(int x, int y)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int x, bool b)
                                     {
                                         switch (x)
                                         {
                                             case 1:
                                                 A(); break;
                                             case 2:
                                                 if (b)
                                                 {
                                                     A();
                                                 }
                                                 break;
                                             case 3:
                                                 {
                                                 A();
                                                 break;
                                             }
                                             case 4:
                                                 B(1,
                                                       2);
                                                 break;
                                             case 5: case 6:
                                                 A();
                                                 break;
                                         }
                                     }

                                     void A()
                                     {
                                     }

                                     void B(int x, int y)
                                     {
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the column follows the line on which the first label of the section starts, whichever column the
    /// last label stands in and whether the label spans lines
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5123-004")]
    [Requirement("SHARED-STMT-007")]
    public async Task FirstLabelOfTheSectionGivesTheColumn(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int M(int x, int y, bool b)
                                    {
                                        switch ((object)x)
                                        {
                                            case 1:
                                          case 2:
                                              case 3: {|RH5123:y++;|}
                                                break;
                                              case 4: {|RH5123:y--;|}
                                                break;
                                            case int i when i
                                                            > 9: {|RH5123:return i;|}
                                        }

                                        return 0;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int M(int x, int y, bool b)
                                     {
                                         switch ((object)x)
                                         {
                                             case 1:
                                           case 2:
                                               case 3:
                                                 y++;
                                                 break;
                                               case 4:
                                                   y--;
                                                 break;
                                             case int i when i
                                                             > 9:
                                                 return i;
                                         }

                                         return 0;
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the whole gap between the label and the statement is replaced, also when it is empty or holds
    /// several spaces
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5123-004")]
    public async Task GapWithoutWhitespaceAndWithSeveralSpacesIsReplaced(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int M(int x, int y, bool b)
                                    {
                                        switch (x)
                                        {
                                            case 1:{|RH5123:y++;|} break;
                                            case 2:    {|RH5123:return 2;|}
                                            default:{|RH5123:{ return 3; }|}
                                        }

                                        return 0;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int M(int x, int y, bool b)
                                     {
                                         switch (x)
                                         {
                                             case 1:
                                                 y++; break;
                                             case 2:
                                                 return 2;
                                             default:
                                                 { return 3; }
                                         }

                                         return 0;
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a multi-line string keeps its content, and that the gap behind a <c>goto</c> label and behind an
    /// attribute list stays as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5123-004")]
    public async Task StatementsWithGapsAndLinesOfTheirOwnStayAsWritten(string endOfLine)
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    int M(int x, int y, bool b)
                                    {
                                        switch (x)
                                        {
                                            case 1: {|RH5123:var s = @"a
                                          b";|}
                                                return s.Length;
                                            case 2: {|RH5123:L:  x++;|}
                                                if (b) goto L;
                                                break;
                                            case 3: {|RH5123:[Obsolete]  void K() { }|}
                                                K();
                                                break;
                                        }

                                        return 0;
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 class C
                                 {
                                     int M(int x, int y, bool b)
                                     {
                                         switch (x)
                                         {
                                             case 1:
                                                 var s = @"a
                                           b";
                                                 return s.Length;
                                             case 2:
                                                 L:  x++;
                                                 if (b) goto L;
                                                 break;
                                             case 3:
                                                 [Obsolete]  void K() { }
                                                 K();
                                                 break;
                                         }

                                         return 0;
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a nested <c>switch</c> moves with its own line only, and that its statements take their column
    /// from the lines of their own labels
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5123-004")]
    [Requirement("SHARED-FIX-002")]
    public async Task FixAllMovesTheFirstStatementsOfNestedSwitches(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int M(int x, int y, bool b)
                                    {
                                        switch (x) {
                                            case 1: {|RH5123:switch (y) {
                                                case 2: {|RH5123:return 2;|} }|} break; }

                                        return 0;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int M(int x, int y, bool b)
                                     {
                                         switch (x) {
                                             case 1:
                                                 switch (y) {
                                                 case 2:
                                                     return 2; } break; }

                                         return 0;
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the statements of the sections around disabled text move, and that the disabled text stays as
    /// written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5123-004")]
    public async Task SectionsAroundDisabledTextAreFixed(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int M(int x, int y, bool b)
                                    {
                                        switch (x)
                                        {
                                            case 1: {|RH5123:return 1;|}
                                #if X
                                            case 7: return 7;
                                #endif
                                            case 2: {|RH5123:return 2;|}
                                        }

                                        return 0;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int M(int x, int y, bool b)
                                     {
                                         switch (x)
                                         {
                                             case 1:
                                                 return 1;
                                 #if X
                                             case 7: return 7;
                                 #endif
                                             case 2:
                                                 return 2;
                                         }

                                         return 0;
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the first statements in a <c>switch</c> among the top-level statements of a file move one level
    /// below their labels
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5123-004")]
    public async Task StatementInATopLevelSwitchIsMoved(string endOfLine)
    {
        const string testData = """
                                int x = args.Length;

                                switch (x)
                                {
                                    case 1: {|RH5123:x++;|} break;
                                    case 2: {|RH5123:break;|}
                                }
                                """;
        const string fixedData = """
                                 int x = args.Length;

                                 switch (x)
                                 {
                                     case 1:
                                         x++; break;
                                     case 2:
                                         break;
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testData, endOfLine),
                     ConvertEndOfLine(fixedData, endOfLine),
                     static test => test.TestState.OutputKind = OutputKind.ConsoleApplication);
    }

    /// <summary>
    /// Verifies that the fix is offered without a comment inside an interpolated string that spans lines
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5123-004")]
    [Requirement("RH5123-005")]
    public async Task StatementInAnInterpolatedStringThatSpansLinesIsMoved(string endOfLine)
    {
        const string testData = """"
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string N(int x) => $"""
                                        {F(() =>
                                        {
                                            switch (x)
                                            {
                                                case 1: {|RH5123:return 1;|}
                                                case 2: {|RH5123:return 2;|}
                                            }

                                            return 0;
                                        })}
                                        """;
                                }
                                """";
        const string fixedData = """"
                                 using System;

                                 class C
                                 {
                                     static int F(Func<int> f) => f();

                                     string N(int x) => $"""
                                         {F(() =>
                                         {
                                             switch (x)
                                             {
                                                 case 1:
                                                     return 1;
                                                 case 2:
                                                     return 2;
                                             }

                                             return 0;
                                         })}
                                         """;
                                 }
                                 """";

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a tab in front of the first character of the line of the label, which begins inside a comment,
    /// becomes one space in the indentation of the statement, and that the label is behind no code on that line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5123-004")]
    [Requirement("RH5123-006")]
    [Requirement("SHARED-FIX-016")]
    public async Task TabOnTheLineOfTheLabelBecomesASpaceInTheColumn(string endOfLine)
    {
        const string testData = """"
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string N(int x) => $"""
                                        {F(() =>
                                        {
                                            switch (x)
                                            { /* a
                                →*/ case 1: {|RH5123:return 1;|}
                                            }

                                            return 0;
                                        })}
                                        """;
                                }
                                """";
        const string fixedData = """"
                                 using System;

                                 class C
                                 {
                                     static int F(Func<int> f) => f();

                                     string N(int x) => $"""
                                         {F(() =>
                                         {
                                             switch (x)
                                             { /* a
                                 →*/ case 1:
                                      return 1;
                                             }

                                             return 0;
                                         })}
                                         """;
                                 }
                                 """";

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(testData), ExpandWhitespaceMarkers(fixedData), endOfLine);
    }

    /// <summary>
    /// Verifies that no fix is offered when a comment, in ordinary code and inside an interpolated string that spans
    /// lines, or an empty statement stands in front of the statement
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5123-005")]
    public async Task FixIsWithheldForACommentOrAStraySemicolonInFrontOfTheStatement(string endOfLine)
    {
        const string testData = """"
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1: /* c */ {|RH5123:break;|}
                                            case 2: ; {|RH5123:break;|}
                                        }
                                    }

                                    string N(int x) => $"""
                                        {F(() =>
                                        {
                                            switch (x)
                                            {
                                                case 1: /* c */ {|RH5123:return 1;|}
                                            }

                                            return 0;
                                        })}
                                        """;
                                }
                                """";

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that no fix is offered when a <c>/** */</c> comment, in ordinary code and inside an interpolated string
    /// that spans lines, or several empty statements stand in front of the statement
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5123-005")]
    public async Task FixIsWithheldForADocumentationStyleCommentInFrontOfTheStatement(string endOfLine)
    {
        const string testData = """"
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1: /** c */ {|RH5123:break;|}
                                            case 2: ; ; {|RH5123:break;|}
                                        }
                                    }

                                    string N(int x) => $"""
                                        {F(() =>
                                        {
                                            switch (x)
                                            {
                                                case 1: /** c */ {|RH5123:return 1;|}
                                            }

                                            return 0;
                                        })}
                                        """;
                                }
                                """";

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that no fix is offered when a comment stands behind the statement or in front of the label on the line
    /// the fix splits
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-017")]
    public async Task FixIsWithheldForACommentOnTheLineTheFixSplits(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int M(int x, int y, bool b)
                                    {
                                        switch (x)
                                        {
                                            case 1: {|RH5123:return 1;|} // c
                                            /* d */ case 2: {|RH5123:return 2;|}
                                        }

                                        return 0;
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that no fix is offered while the first label of the section stands behind the opening brace or a
    /// statement on its line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5123-006")]
    public async Task FixIsWithheldWhileTheFirstLabelStandsBehindOtherCode(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int M(int x)
                                    {
                                        switch (x) { case 1: {|RH5123:return 1;|}
                                            case 2:
                                                return 2; case 3: {|RH5123:return 3;|}
                                        }

                                        return 0;
                                    }

                                    void N(int x) { switch (x) { case 1: {|RH5123:break;|} } }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that the first label of the section decides, not the last: no fix is offered when the first one stands
    /// behind other code and the last one starts its line, and a suppressed RH5122 changes nothing
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5123-006")]
    public async Task FixIsWithheldWhenOnlyALaterLabelStartsItsLine(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int M(int x, int y, bool b)
                                    {
                                #pragma warning disable RH5122
                                        switch (x) { case 1:
                                            case 2:
                                            case 3: {|RH5123:y++;|}
                                                return 3; case 4:
                                            case 5: {|RH5123:return 5;|}
                                        }
                                #pragma warning restore RH5122

                                        return 0;
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that Fix All decides every fix on the starting document. A Fix All that registers each fix on the result of
    /// the fix in front of it parses the document once per diagnostic, which costs the square of their number
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task FixAllRegistersNoFixOnAChangedDocument()
    {
        const int sectionCount = 20;

        var sections = Enumerable.Range(0, sectionCount).Select(static index => $"            case {index}: return {index};\n");
        var source = $"class C\n{{\n    int M(int x)\n    {{\n        switch (x)\n        {{\n{string.Concat(sections)}        }}\n\n        return 0;\n    }}\n}}\n";

        using (var workspace = new AdhocWorkspace())
        {
            var document = workspace.AddProject("Test", LanguageNames.CSharp).AddDocument("Test.cs", SourceText.From(source));
            var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);

            Assert.IsNotNull(root, "The document must have a syntax root.");

            var descriptor = new RH5123FirstStatementOfSwitchSectionMustStartOnItsOwnLineAnalyzer().SupportedDiagnostics[0];
            var diagnostics = root.DescendantNodes()
                                  .OfType<SwitchSectionSyntax>()
                                  .Select(section => Microsoft.CodeAnalysis.Diagnostic.Create(descriptor, section.Statements[0].GetLocation()))
                                  .ToImmutableArray();

            Assert.HasCount(sectionCount, diagnostics, "Every section must hold a diagnostic.");

            var codeFixProvider = new RecordingCodeFixProvider(new RH5123FirstStatementOfSwitchSectionMustStartOnItsOwnLineCodeFixProvider());
            var fixAllContext = new FixAllContext(document,
                                                  codeFixProvider,
                                                  FixAllScope.Document,
                                                  nameof(RH5123FirstStatementOfSwitchSectionMustStartOnItsOwnLineCodeFixProvider),
                                                  codeFixProvider.FixableDiagnosticIds,
                                                  new FixedDiagnosticProvider(document, diagnostics),
                                                  TestContext.CancellationToken);
            var action = await codeFixProvider.GetFixAllProvider().GetFixAsync(fixAllContext);

            Assert.IsNotNull(action, "The Fix All must be offered.");

            var operations = await action.GetOperationsAsync(TestContext.CancellationToken);
            var changedDocument = operations.OfType<ApplyChangesOperation>()
                                            .Single()
                                            .ChangedSolution
                                            .GetDocument(document.Id);

            Assert.IsNotNull(changedDocument, "The Fix All must keep the document.");

            var changedText = await changedDocument.GetTextAsync(TestContext.CancellationToken);

            Assert.HasCount(source.Count(static character => character == '\n') + sectionCount + 1, changedText.Lines, "Every statement must move.");
            Assert.IsEmpty(codeFixProvider.RegisteredTexts.Where(text => text != source), "No fix may be registered on a changed document.");
        }
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                class C
                                {
                                    int M(int x, int y, bool b)
                                    {
                                        switch (x)
                                        {
                                            case 1: case 2: {|#0:{
                                                x++;
                                                break;
                                            }|}
                                            case 3: {|#1:y++;|} break;
                                            default: {|#2:return 4;|}
                                        }

                                        return 0;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int M(int x, int y, bool b)
                                     {
                                         switch (x)
                                         {
                                             case 1: case 2:
                                                 {
                                                 x++;
                                                 break;
                                             }
                                             case 3:
                                                 y++; break;
                                             default:
                                                 return 4;
                                         }

                                         return 0;
                                     }
                                 }
                                 """;

        return new FixAllScenario(testData,
                                  fixedData,
                                  Diagnostics(RH5123FirstStatementOfSwitchSectionMustStartOnItsOwnLineAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    #endregion // BatchCodeFixTestsBase
}