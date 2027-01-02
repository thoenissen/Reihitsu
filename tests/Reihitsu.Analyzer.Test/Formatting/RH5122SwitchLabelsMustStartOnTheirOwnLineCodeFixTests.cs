using System;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Tests where <see cref="RH5122SwitchLabelsMustStartOnTheirOwnLineCodeFixProvider"/> puts a <c>case</c> or
/// <c>default</c> label, and where it offers no fix
/// </summary>
[TestClass]
public class RH5122SwitchLabelsMustStartOnTheirOwnLineCodeFixTests : BatchCodeFixTestsBase<RH5122SwitchLabelsMustStartOnTheirOwnLineAnalyzer, RH5122SwitchLabelsMustStartOnTheirOwnLineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that the fix moves only the line on which the label starts: the code behind the label stays on its
    /// line, a label that spans lines keeps its later line, and no blank line is inserted
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5122-003")]
    public async Task OnlyTheLineOfTheLabelMoves(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1: {|RH5122:case  2:|}  return 1; {|RH5122:case 3:|} return 3; {|RH5122:case
                                                4:|}
                                                return 4;
                                        }

                                        return 0;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int M(int x)
                                     {
                                         switch (x)
                                         {
                                             case 1:
                                             case  2:  return 1;
                                             case 3: return 3;
                                             case
                                                 4:
                                                 return 4;
                                         }

                                         return 0;
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the column of the label: that of the closest label above that starts its line, whichever column it
    /// stands in, and otherwise one level below the line of the opening brace
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5122-004")]
    public async Task LabelStandsUnderTheClosestLabelThatStartsItsLine(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1: {|RH5122:case 2:|}
                                                return 1; {|RH5122:case 3:|}
                                                return 3;
                                        }

                                        switch (x)
                                        {
                                        case 1: {|RH5122:case 2:|}
                                            return 1; {|RH5122:case 3:|}
                                            return 3;
                                        }

                                        switch (x) { {|RH5122:case 1:|} {|RH5122:case 2:|}
                                                return 1;
                                        }

                                        return 0;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int M(int x)
                                     {
                                         switch (x)
                                         {
                                             case 1:
                                             case 2:
                                                 return 1;
                                             case 3:
                                                 return 3;
                                         }

                                         switch (x)
                                         {
                                         case 1:
                                         case 2:
                                             return 1;
                                         case 3:
                                             return 3;
                                         }

                                         switch (x) {
                                             case 1:
                                             case 2:
                                                 return 1;
                                         }

                                         return 0;
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a label above in another column than its siblings gives the column, that a label of a nested
    /// <c>switch</c> gives none, and that the line of the opening brace counts when other code starts it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5122-004")]
    public async Task OnlyALabelOfTheSameSwitchGivesTheColumn(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int M(int x, int y, bool b)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                return 1;
                                              case 2: {|RH5122:case 3:|}
                                                return 3;
                                        }

                                        switch (x)
                                        {
                                            case 1:
                                                switch (y)
                                                {
                                                    case 5:
                                                        return 5;
                                                }

                                                return 1; {|RH5122:case 2:|}
                                                return 2;
                                        }

                                        while (b) switch (x) { {|RH5122:case 1:|}
                                                return 1;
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
                                               case 2:
                                               case 3:
                                                 return 3;
                                         }

                                         switch (x)
                                         {
                                             case 1:
                                                 switch (y)
                                                 {
                                                     case 5:
                                                         return 5;
                                                 }

                                                 return 1;
                                             case 2:
                                                 return 2;
                                         }

                                         while (b) switch (x) {
                                             case 1:
                                                 return 1;
                                         }

                                         return 0;
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the label of a <c>switch</c> nested on the same line takes its column from the line the outer
    /// label starts once it has moved
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5122-004")]
    [Requirement("SHARED-FIX-002")]
    public async Task FixAllMovesTheLabelsOfNestedSwitchesInDocumentOrder(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int M(int x, int y)
                                    {
                                        switch (x) { {|RH5122:case 1:|} switch (y) { {|RH5122:case 2:|} return 2; } break; }

                                        return 0;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int M(int x, int y)
                                     {
                                         switch (x) {
                                             case 1: switch (y) {
                                                 case 2: return 2; } break; }

                                         return 0;
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the label of a nested <c>switch</c>, fixed on its own, takes its column from the line on which the
    /// opening brace stands at that time
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5122-004")]
    public async Task InnerLabelFixedAloneStandsOneLevelBelowTheLineOfItsBrace(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int M(int x, int y)
                                    {
                                        switch (x) { case 1: switch (y) { case 2: return 2; } break; }

                                        return 0;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int M(int x, int y)
                                     {
                                         switch (x) { case 1: switch (y) {
                                             case 2: return 2; } break; }

                                         return 0;
                                     }
                                 }
                                 """;

        var source = ConvertEndOfLine(testData, endOfLine);

        Assert.AreEqual(ConvertEndOfLine(fixedData, endOfLine),
                        await TryApplyCodeFixAtAsync(source,
                                                     RH5122SwitchLabelsMustStartOnTheirOwnLineAnalyzer.DiagnosticId,
                                                     static root => GetLabelLocation(root, 1)));
    }

    /// <summary>
    /// Verifies that the order in which the fixes of the labels of one <c>switch</c> run does not change the result
    /// </summary>
    /// <param name="order">Indices of the labels in the order in which they are fixed</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(new[] { 0, 1, 2 })]
    [DataRow(new[] { 0, 2, 1 })]
    [DataRow(new[] { 1, 0, 2 })]
    [DataRow(new[] { 1, 2, 0 })]
    [DataRow(new[] { 2, 0, 1 })]
    [DataRow(new[] { 2, 1, 0 })]
    [Requirement("RH5122-004")]
    public async Task LabelsOfOneSwitchGetOneColumnInEveryOrder(int[] order)
    {
        const string testData = """
                                class C
                                {
                                    int M(int x, int y, bool b)
                                    {
                                        switch (x) { case 1: case 2:
                                                return 2; case 3:
                                                return 3;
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
                                         switch (x) {
                                             case 1:
                                             case 2:
                                                 return 2;
                                             case 3:
                                                 return 3;
                                         }

                                         return 0;
                                     }
                                 }
                                 """;

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            var result = await ApplyCodeFixesAtInOrderAsync(ConvertEndOfLine(testData, endOfLine),
                                                            RH5122SwitchLabelsMustStartOnTheirOwnLineAnalyzer.DiagnosticId,
                                                            [
                                                                .. order.Select(static index => (Func<SyntaxNode, Location>)(root => GetLabelLocation(root,
                                                                                                                                                      index)))
                                                            ]);

            Assert.AreEqual(ConvertEndOfLine(fixedData, endOfLine), result);
        }
    }

    /// <summary>
    /// Verifies that the whole gap in front of the label is replaced, also when it is empty or holds several spaces,
    /// for every kind of label and for a <c>switch</c> whose opening brace starts its line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5122-003")]
    [Requirement("RH5122-004")]
    public async Task GapWithoutWhitespaceAndWithSeveralSpacesIsReplaced(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int M(int x, int y, bool b)
                                    {
                                        switch ((object)x)
                                        { {|RH5122:case 1:|}{|RH5122:case long:|}   {|RH5122:case int i when i > 2:|}
                                                return 1;{|RH5122:default:|}
                                                return 0;
                                        }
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
                                             case long:
                                             case int i when i > 2:
                                                 return 1;
                                             default:
                                                 return 0;
                                         }
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a label behind a comment does not start its line and gives no column, and that the next label
    /// above gives it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5122-004")]
    public async Task LabelBehindACommentGivesNoColumn(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int M(int x, int y, bool b)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                return 1;
                                          /* c */ case 2:
                                                return 2; {|RH5122:case 3:|}
                                                return 3;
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
                                           /* c */ case 2:
                                                 return 2;
                                             case 3:
                                                 return 3;
                                         }

                                         return 0;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the labels of the sections around disabled text move, and that the disabled text stays as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5122-003")]
    [Requirement("RH5122-004")]
    public async Task LabelsAroundDisabledTextAreMoved(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int M(int x, int y, bool b)
                                    {
                                        switch (x)
                                        {
                                            case 1: {|RH5122:case 2:|}
                                                return 2;
                                #if X
                                          case 7: case 8:
                                                return 8;
                                #endif
                                            case 3: {|RH5122:default:|}
                                                return 3;
                                        }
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
                                             case 2:
                                                 return 2;
                                 #if X
                                           case 7: case 8:
                                                 return 8;
                                 #endif
                                             case 3:
                                             default:
                                                 return 3;
                                         }
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the labels of a <c>switch</c> among the top-level statements of a file move one level below its
    /// line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5122-004")]
    public async Task LabelOfATopLevelSwitchIsMoved(string endOfLine)
    {
        const string testData = """
                                int x = args.Length;

                                switch (x) { {|RH5122:case 1:|} {|RH5122:case 2:|}
                                    break;
                                }
                                """;
        const string fixedData = """
                                 int x = args.Length;

                                 switch (x) {
                                     case 1:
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
    [Requirement("RH5122-004")]
    [Requirement("RH5122-005")]
    public async Task LabelInAnInterpolatedStringThatSpansLinesIsMoved(string endOfLine)
    {
        const string testData = """"
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string N(int x) => $"""
                                        {F(() =>
                                        {
                                            switch (x) { {|RH5122:case 1:|}
                                                    return 1; {|RH5122:case 2:|}
                                                    return 2;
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
                                             switch (x) {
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
    /// Verifies that a tab in front of the first character of the line of the opening brace, which begins inside a
    /// comment, becomes one space in the indentation of the label
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5122-004")]
    [Requirement("SHARED-FIX-016")]
    public async Task TabOnTheLineOfTheBraceBecomesASpaceInTheColumn(string endOfLine)
    {
        const string testData = """"
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string N(int x) => $"""
                                        {F(() => /* a
                                →*/ { switch (x) { {|RH5122:case 1:|} return 1; }
                                            return 0; })}
                                        """;
                                }
                                """";
        const string fixedData = """"
                                 using System;

                                 class C
                                 {
                                     static int F(Func<int> f) => f();

                                     string N(int x) => $"""
                                         {F(() => /* a
                                 →*/ { switch (x) {
                                      case 1: return 1; }
                                             return 0; })}
                                         """;
                                 }
                                 """";

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(testData), ExpandWhitespaceMarkers(fixedData), endOfLine);
    }

    /// <summary>
    /// Verifies that no fix is offered when a comment, in ordinary code and inside an interpolated string that spans
    /// lines, or an empty statement stands in front of the label
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5122-005")]
    public async Task FixIsWithheldForACommentOrAStraySemicolonInFrontOfTheLabel(string endOfLine)
    {
        const string testData = """"
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    int M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1: /* c */ {|RH5122:case 2:|}
                                                return 1; ; {|RH5122:case 3:|}
                                                return 3;
                                        }

                                        return 0;
                                    }

                                    string N(int x) => $"""
                                        {F(() =>
                                        {
                                            switch (x)
                                            {
                                                case 1: /* c */ {|RH5122:case 2:|}
                                                    return 1;
                                            }

                                            return 0;
                                        })}
                                        """;
                                }
                                """";

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that no fix is offered when a <c>/** */</c> comment stands in front of the label, in ordinary code and
    /// inside an interpolated string that spans lines
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5122-005")]
    public async Task FixIsWithheldForADocumentationStyleCommentInFrontOfTheLabel(string endOfLine)
    {
        const string testData = """"
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    int M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1: /** c */ {|RH5122:case 2:|}
                                                return 1; ; ; {|RH5122:case 3:|}
                                                return 3;
                                        }

                                        return 0;
                                    }

                                    string N(int x) => $"""
                                        {F(() =>
                                        {
                                            switch (x)
                                            {
                                                case 1: /** c */ {|RH5122:case 2:|}
                                                    return 1;
                                            }

                                            return 0;
                                        })}
                                        """;
                                }
                                """";

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that a semicolon that is the body of a <c>while</c> does not withhold the fix
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5122-005")]
    public async Task FixIsOfferedBehindASemicolonThatEndsAnotherStatement(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                while (true) ; {|RH5122:case 2:|}
                                                return 2;
                                        }

                                        return 0;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int M(int x)
                                     {
                                         switch (x)
                                         {
                                             case 1:
                                                 while (true) ;
                                             case 2:
                                                 return 2;
                                         }

                                         return 0;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a semicolon that is the statement of a <c>goto</c> label does not withhold the fix, because it is
    /// no statement of the section itself
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5122-005")]
    public async Task FixIsOfferedBehindALabeledEmptyStatement(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int M(int x, int y, bool b)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                return 1;
                                                K: ; {|RH5122:case 2:|}
                                                return 2;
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
                                                 K: ;
                                             case 2:
                                                 return 2;
                                         }

                                         return 0;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that no fix is offered when a comment stands behind the label, or in front of the code the fix leaves,
    /// on the line the fix splits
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
                                            case 1: {|RH5122:case 2:|} // c
                                                return 2;
                                            case 3: /* d */ x++; return 3; {|RH5122:case 4:|}
                                                return 4;
                                        }

                                        return 0;
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that no fix is offered in a block that RH5403 reports, in a <c>switch</c> that is a body RH5405 reports
    /// on the line of its header, and in a method body that RH5417 reports
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5122-007")]
    public async Task FixIsWithheldInsideCodeReportedForStandingOnOneLine(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int M(int x, bool b)
                                    {
                                        while (b) { switch (x) { {|RH5122:case 1:|} {|RH5122:case 2:|} return 1; } }
                                        if (b) switch (x) { {|RH5122:case 1:|} return 1; }

                                        return 0;
                                    }

                                    void N(int x) { switch (x) { {|RH5122:case 1:|} break; } }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that no fix is offered in a body on one line of every kind that RH5417 reports
    /// </summary>
    /// <param name="code">The member with the body on one line</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("int N(int x) { switch (x) { {|RH5122:case 1:|} return 1; } return 0; }")]
    [DataRow("int P { get { switch (_c) { {|RH5122:case 1:|} return 1; } return 0; } }")]
    [DataRow("C(int x) { switch (x) { {|RH5122:case 1:|} break; } }")]
    [DataRow("void N() { int L(int x) { switch (x) { {|RH5122:case 1:|} return 1; } return 0; }\n        L(1);\n    }")]
    [DataRow("Func<int, int> N() => x => { switch (x) { {|RH5122:case 1:|} return 1; } return 0; };")]
    [DataRow("string N(int x) => $@\"a {new Func<int>(() => { switch (x) { {|RH5122:case 1:|} return 1; } return 0; })()} b\";")]
    [Requirement("RH5122-007")]
    public async Task FixIsWithheldInsideEveryFunctionBodyOnOneLine(string code)
    {
        const string template = """
                                using System;

                                class C
                                {
                                    int _c;

                                    @@
                                }
                                """;

        await VerifyNoCodeFixIsOffered(template.Replace("@@", code));
    }

    /// <summary>
    /// Verifies that no fix is offered when the reported block or body encloses the <c>switch</c> at a greater depth,
    /// or is the body of an <c>else</c>
    /// </summary>
    /// <param name="code">The code with the reported construct</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("while (b) { { switch (x) { {|RH5122:case 1:|} break; } } }")]
    [DataRow("while (b) { try { switch (x) { {|RH5122:case 1:|} break; } } finally { x++; } }")]
    [DataRow("if (b) while (b) switch (x) { {|RH5122:case 1:|} break; }")]
    [DataRow("if (b)\n        {\n            x++;\n        }\n        else switch (x) { {|RH5122:case 1:|} break; }")]
    [DataRow("while (b) { switch (x) { {|RH5122:case 1:|} switch (y) { {|RH5122:case 2:|} break; } break; } }")]
    [Requirement("RH5122-007")]
    public async Task FixIsWithheldAtAnyDepthInsideCodeReportedForStandingOnOneLine(string code)
    {
        const string template = """
                                class C
                                {
                                    void M(int x, int y, bool b)
                                    {
                                        @@
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(template.Replace("@@", code));
    }

    /// <summary>
    /// Verifies that no fix is offered in a block on one line for which RH5403 is turned off
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5122-007")]
    public async Task FixIsWithheldWhereTheOtherRuleIsTurnedOff(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int M(int x, int y, bool b)
                                    {
                                #pragma warning disable RH5403
                                        while (b) { switch (x) { {|RH5122:case 1:|} return 1; } }
                                #pragma warning restore RH5403
                                        return 0;
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that the fix is offered in a body of an <c>if</c> below its header and in the block of a <c>try</c> on
    /// one line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5122-007")]
    public async Task FixIsOfferedBelowTheHeaderOfAnIfAndInsideATryBlockOnOneLine(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int M(int x, bool b)
                                    {
                                        if (b)
                                            switch (x) { {|RH5122:case 1:|} return 1; }
                                        try { switch (x) { {|RH5122:case 1:|} return 1; } } finally { x++; }

                                        return 0;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int M(int x, bool b)
                                     {
                                         if (b)
                                             switch (x) {
                                                 case 1: return 1; }
                                         try { switch (x) {
                                             case 1: return 1; } } finally { x++; }

                                         return 0;
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix is offered in a <c>switch</c> that spans lines on the line of its <c>if</c> or
    /// <c>else</c>, and inside a block that spans lines
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5122-007")]
    public async Task FixIsOfferedWhereTheEnclosingCodeSpansLines(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int M(int x, int y, bool b)
                                    {
                                        if (b) switch (x) { {|RH5122:case 1:|}
                                                return 1;
                                        } else switch (x) { {|RH5122:case 2:|}
                                                return 2;
                                        }
                                        while (b) { switch (x) { {|RH5122:case 3:|} return 3; }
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
                                         if (b) switch (x) {
                                             case 1:
                                                 return 1;
                                         } else switch (x) {
                                             case 2:
                                                 return 2;
                                         }
                                         while (b) { switch (x) {
                                             case 3: return 3; }
                                         }

                                         return 0;
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Gets the location of a <c>case</c> or <c>default</c> label
    /// </summary>
    /// <param name="root">Syntax root</param>
    /// <param name="index">Index among the labels, in document order</param>
    /// <returns>The location of the label</returns>
    private static Location GetLabelLocation(SyntaxNode root, int index)
    {
        return root.DescendantNodes()
                   .OfType<SwitchLabelSyntax>()
                   .ElementAt(index)
                   .GetLocation();
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                class C
                                {
                                    int M(int x, int y, bool b)
                                    {
                                        switch (x) { {|#0:case 1:|}
                                                return 1; {|#1:case 2:|}
                                                switch (y) { {|#2:case 3:|}
                                                        return 3;
                                                }

                                                return 2; {|#3:default:|}
                                                return 0;
                                        }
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
                                                 return 1;
                                             case 2:
                                                 switch (y) {
                                                     case 3:
                                                         return 3;
                                                 }

                                                 return 2;
                                             default:
                                                 return 0;
                                         }
                                     }
                                 }
                                 """;

        return new FixAllScenario(testData, fixedData, Diagnostics(RH5122SwitchLabelsMustStartOnTheirOwnLineAnalyzer.DiagnosticId, MessageFormat, 4));
    }

    #endregion // BatchCodeFixTestsBase
}