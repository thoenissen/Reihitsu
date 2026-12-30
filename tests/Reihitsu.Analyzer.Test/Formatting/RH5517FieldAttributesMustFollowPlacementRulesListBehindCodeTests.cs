using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Tests of <see cref="RH5517FieldAttributesMustFollowPlacementRulesAnalyzer"/> and its code fix for an attribute list that shares its line with the
/// code in front of it
/// </summary>
[TestClass]
public class RH5517FieldAttributesMustFollowPlacementRulesListBehindCodeTests : BatchCodeFixTestsBase<RH5517FieldAttributesMustFollowPlacementRulesAnalyzer, RH5517FieldAttributesMustFollowPlacementRulesCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the examples for fields and enum members: a list behind a member, behind an enum member with its comma, and behind the opening
    /// brace of a type and of an enum is reported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-031")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleListOfAFieldOrEnumMemberBehindCodeIsReported(string endOfLine)
    {
        const string testCode = """
                                class D { {|RH5517:[A]|}
                                    int _a; {|RH5517:[A]|}
                                    int _b;

                                    int P
                                    {
                                        get => 1;
                                    }
                                }

                                enum E
                                {
                                    V, {|RH5517:[A]|}
                                    W
                                }

                                enum F { {|RH5517:[A]|}
                                    V
                                }

                                sealed class A : System.Attribute;
                                """;

        await Verify(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies the example of two lists behind a field: the first is reported, and the second, which ends its line, is not
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-031")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleOnlyTheFirstOfTwoListsIsComparedWithTheCodeInFront(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int _a; {|RH5517:[A]|} [B]
                                    int _b;
                                }

                                sealed class A : System.Attribute;

                                sealed class B : System.Attribute;
                                """;

        await Verify(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies three lists behind a field: the first is reported for the field in front of it, the second, on a line of its own, is not
    /// reported, and the third is reported for the field behind it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-031")]
    [Requirement("SHARED-ATTR-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task AListOfThreeIsReportedOnlyForItsOwnGaps(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int _a; {|RH5517:[A]|}
                                    [B]
                                    {|RH5517:[A]|} int _b;
                                }

                                [System.AttributeUsage(System.AttributeTargets.All, AllowMultiple = true)]
                                sealed class A : System.Attribute;

                                sealed class B : System.Attribute;
                                """;

        await Verify(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies that the list of an enum member is reported behind the comma on its line, also where the comma starts that line, and that a list
    /// on a line of its own is not reported
    /// </summary>
    /// <param name="members">The members of the enum</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-031")]
    [DataRow("    V\n    , {|RH5517:[A]|}\n    W", DisplayName = "Comma that starts the line")]
    [DataRow("    V, {|RH5517:[A]|}\n    W", DisplayName = "Comma behind a member")]
    [DataRow("    V,\n    [A]\n    W", DisplayName = "List on a line of its own")]
    public async Task ListOfAnEnumMemberBehindACommaIsReportedWhereverTheCommaStands(string members)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await Verify(ConvertEndOfLine($"enum E\n{{\n{members}\n}}\n\nsealed class A : System.Attribute;", endOfLine));
        }
    }

    /// <summary>
    /// Verifies the example of the fix behind an opening brace, with the field on the next line and on the line of the list; the brace stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-032")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleFixBreaksTheLineBehindAnOpeningBrace(string endOfLine)
    {
        const string testCode = """
                                class D { {|RH5517:[A]|}
                                    int _a;
                                }

                                class F { {|RH5517:[A]|} int _b; }

                                sealed class A : System.Attribute;
                                """;
        const string fixedCode = """
                                 class D {
                                     [A]
                                     int _a;
                                 }

                                 class F {
                                     [A]
                                     int _b; }

                                 sealed class A : System.Attribute;
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the example of the fix behind a field and behind an enum member with its comma, which also breaks the line behind the list where
    /// the member shares it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-032")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleFixBreaksTheLineBehindAFieldAndAnEnumMember(string endOfLine)
    {
        const string testCode = """
                                class D
                                {
                                    int _a; {|RH5517:[A]|}
                                    int _b;
                                }

                                enum E
                                {
                                    V, {|RH5517:[A]|} W
                                }

                                sealed class A : System.Attribute;
                                """;
        const string fixedCode = """
                                 class D
                                 {
                                     int _a;
                                     [A]
                                     int _b;
                                 }

                                 enum E
                                 {
                                     V,
                                     [A]
                                     W
                                 }

                                 sealed class A : System.Attribute;
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that Fix All of two lists on the line of the opening brace starts every list and every field on its own line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-032")]
    [Requirement("SHARED-ATTR-026")]
    [Requirement("SHARED-FIX-002")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixAllPlacesTheListsOfTwoFieldsBehindTheBraceOnOneLine(string endOfLine)
    {
        const string testCode = """
                                class C { {|RH5517:[A]|} int _a; {|RH5517:[A]|} int _b; int _c; }

                                sealed class A : System.Attribute;
                                """;
        const string fixedCode = """
                                 class C {
                                     [A]
                                     int _a;
                                     [A]
                                     int _b;
                                     int _c; }

                                 sealed class A : System.Attribute;
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that Fix All of a list written twice behind a field starts both lists and the field on lines of their own
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-032")]
    [Requirement("SHARED-FIX-002")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixAllPlacesTheSameListTwiceBehindAField(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int _a; {|RH5517:[A]|} {|RH5517:[A]|} int _b;
                                }

                                [System.AttributeUsage(System.AttributeTargets.All, AllowMultiple = true)]
                                sealed class A : System.Attribute;
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int _a;
                                     [A]
                                     [A]
                                     int _b;
                                 }

                                 [System.AttributeUsage(System.AttributeTargets.All, AllowMultiple = true)]
                                 sealed class A : System.Attribute;
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the example of a comment in front of the list and behind it on the line the fix would split: both lists are reported, and no fix
    /// is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-031")]
    [Requirement("SHARED-ATTR-032")]
    [Requirement("SHARED-FIX-017")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleCommentOnTheLineWithholdsTheFix(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int _a; /* c */ {|RH5517:[A]|}
                                    int _b;

                                    int _c; {|RH5517:[A]|} // c
                                    int _d;
                                }

                                sealed class A : System.Attribute;
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies that a comment on the line of the list keeps the list reported for the code in front of it and withholds the fix, wherever on
    /// the line it stands, and in every documentation mode
    /// </summary>
    /// <param name="line">The line of the list, with markup for the diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-005")]
    [Requirement("SHARED-ATTR-032")]
    [Requirement("SHARED-FIX-017")]
    [DataRow("V, {|RH5517:[A]|} /* c */ W", DisplayName = "Between the list and the member")]
    [DataRow("V, {|RH5517:[A]|} /** c */ W", DisplayName = "Documentation comment behind the list, which documents nothing")]
    [DataRow("V, {|RH5517:[A]|} /** c */ [B]\n    W", DisplayName = "Documentation comment between two lists, which documents nothing")]
    [DataRow("V, {|RH5517:[A /* c */]|}\n    W", DisplayName = "Between the brackets")]
    [DataRow("V, {|RH5517:[A // c\n    ]|} W", DisplayName = "On the first line of a list over two lines")]
    public async Task CommentOnALineTheFixWouldChangeWithholdsIt(string line)
    {
        await VerifyNoCodeFixIsOfferedInEveryDocumentationMode($"enum E\n{{\n    {line}\n}}\n\nsealed class A : System.Attribute;\n\nsealed class B : System.Attribute;");
    }

    /// <summary>
    /// Verifies the example of a documentation comment in the gap: it documents the member behind it, so it does not withhold the fix, and it
    /// starts the new line in front of the list
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-032")]
    [Requirement("SHARED-FIX-007")]
    [Requirement("SHARED-FIX-017")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleDocumentationCommentInTheGapMovesWithTheList(string endOfLine)
    {
        const string testCode = """
                                enum E
                                {
                                    V, /** <summary>W</summary> */ {|RH5517:[A]|}
                                    W
                                }

                                sealed class A : System.Attribute;
                                """;
        const string fixedCode = """
                                 enum E
                                 {
                                     V,
                                     /** <summary>W</summary> */ [A]
                                     W
                                 }

                                 sealed class A : System.Attribute;
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a documentation comment in the gap stays behind the token in front of it, as an ordinary comment does, where the document
    /// is parsed without documentation comments: behind an opening brace and behind the comma of an enum member
    /// </summary>
    /// <param name="source">Source with markup for the diagnostic</param>
    /// <param name="fixedSource">Expected source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-032")]
    [Requirement("SHARED-FIX-007")]
    [DataRow("enum E\n{\n    V, /** c */ {|RH5517:[A]|}\n    W\n}", "enum E\n{\n    V, /** c */\n    [A]\n    W\n}", DisplayName = "Comma")]
    [DataRow("class C { /** c */ {|RH5517:[A]|} int _a; }", "class C { /** c */\n    [A]\n    int _a; }", DisplayName = "Opening brace")]
    public async Task DocumentationCommentInTheGapStaysBehindTheTokenInFrontWithoutDocumentationParsing(string source, string fixedSource)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await Verify(ConvertEndOfLine($"{source}\n\nsealed class A : System.Attribute;", endOfLine),
                         ConvertEndOfLine($"{fixedSource}\n\nsealed class A : System.Attribute;", endOfLine),
                         test => test.SolutionTransforms.Add(ApplyDocumentationModeNoneToTestProject));
        }
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                class C
                                {
                                    int _a; {|#0:[A]|}
                                    int _b; {|#1:[A]|} int _c;
                                }

                                sealed class A : System.Attribute;
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int _a;
                                     [A]
                                     int _b;
                                     [A]
                                     int _c;
                                 }

                                 sealed class A : System.Attribute;
                                 """;

        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5517FieldAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}