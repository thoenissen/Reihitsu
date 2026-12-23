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
/// Test methods for <see cref="RH5417FunctionAndAccessorBodyBracesMustNotShareLineCodeFixProvider"/> on a member whose line,
/// after the fix, is shared with the closing brace of the type, the extension block, or the namespace that holds it, as
/// SHARED-FIX-007 (<i>The closing brace of the list</i>) states
/// </summary>
[TestClass]
public class RH5417FunctionAndAccessorBodyBracesMustNotShareLineClosingBraceTests : BatchCodeFixTestsBase<RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzer, RH5417FunctionAndAccessorBodyBracesMustNotShareLineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the RH5417-003 example: the closing brace of the type behind the fixed member on its line gets a line of its
    /// own, in the column of the line on which the type starts, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5417-003")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixGivesTheClosingBraceOfTheTypeBehindTheMemberALineOfItsOwn(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M() {|RH5417:{|} } }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M()
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the SHARED-FIX-007 example: the fixed member is separated from the member in front of it, and the closing
    /// brace of the type behind it gets a line of its own, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixSeparatesTheMemberInFrontAndTheClosingBraceBehind(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int _a; void M() {|RH5417:{|} } }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int _a;
                                     void M()
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the SHARED-FIX-007 example of several closing braces behind the fixed member: each brace starts a line of its
    /// own, outward, in the column of the line on which the declaration that owns it starts, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixGivesSeveralClosingBracesBehindTheMemberLinesOfTheirOwn(string endOfLine)
    {
        const string testCode = """
                                namespace N
                                {
                                    class C
                                    {
                                        void M() {|RH5417:{|} } } }
                                """;
        const string fixedCode = """
                                 namespace N
                                 {
                                     class C
                                     {
                                         void M()
                                         {
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the SHARED-FIX-007 example of a type whose opening brace stands on its head line: the closing brace starts in
    /// the column of the line on which the type starts, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixGivesTheClosingBraceOfATypeWithItsOpeningBraceOnItsHeadLineALineOfItsOwn(string endOfLine)
    {
        const string testCode = """
                                class C {
                                    void M() {|RH5417:{|} } }
                                """;
        const string fixedCode = """
                                 class C {
                                     void M()
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the SHARED-FIX-007 example of a type whose head spans two lines and whose opening brace stands on the second:
    /// the closing brace starts in the column of the line on which the type starts, not in the column of the line that holds
    /// the opening brace, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixGivesTheClosingBraceOfATypeWithAWrappedHeadTheColumnOfTheTypesFirstLine(string endOfLine)
    {
        const string testCode = """
                                class C : System.Exception,
                                    System.IDisposable {
                                    public void Dispose() {|RH5417:{|} } }
                                """;
        const string fixedCode = """
                                 class C : System.Exception,
                                     System.IDisposable {
                                     public void Dispose()
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the closing brace of a type whose opening brace is indented away from the type's line starts in the
    /// column of the line on which the type starts, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixGivesTheClosingBraceTheColumnOfTheTypesLineAndNotOfTheOpeningBracesLine(string endOfLine)
    {
        const string testCode = """
                                class C
                                  {
                                    void M() {|RH5417:{|} } }
                                """;
        const string fixedCode = """
                                 class C
                                   {
                                     void M()
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a type with an attribute list on a line of its own starts on the line of that attribute list, so its
    /// closing brace starts in that line's column and not in the column of the line that holds the keyword, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixGivesTheClosingBraceOfATypeWithAttributesTheColumnOfItsFirstAttributeList(string endOfLine)
    {
        const string testCode = """
                                [System.Obsolete]
                                  class C
                                {
                                    void M() {|RH5417:{|} } }
                                """;
        const string fixedCode = """
                                 [System.Obsolete]
                                   class C
                                 {
                                     void M()
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the whitespace of the line on which the owner of a moved brace starts is repeated as written, a tab
    /// included, for each brace of a chain, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixRepeatsATabInFrontOfTheOwnersLineForTheMovedBrace(string endOfLine)
    {
        const string testCode = "namespace N\n{\n\tclass C\n\t{\n\t\tvoid M() {|RH5417:{|} } } }";
        const string fixedCode = "namespace N\n{\n\tclass C\n\t{\n\t\tvoid M()\n  {\n  }\n\t}\n}";

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the closing brace of every kind of type declaration whose member list holds a method with a body gets a
    /// line of its own, under LF and CRLF
    /// </summary>
    /// <param name="typeKeyword">The keywords that declare the type</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("struct")]
    [DataRow("interface")]
    [DataRow("record")]
    [DataRow("record struct")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixGivesTheClosingBraceOfEachKindOfTypeALineOfItsOwn(string typeKeyword)
    {
        var testCode = typeKeyword + " T\n{\n    void M() {|RH5417:{|} } }";
        var fixedCode = typeKeyword + " T\n{\n    void M()\n    {\n    }\n}";

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, "\n");
        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, "\r\n");
    }

    /// <summary>
    /// Verifies that the closing brace of an extension block and of the type around it each start a line of their own, under
    /// LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixGivesTheClosingBracesOfAnExtensionBlockAndItsTypeLinesOfTheirOwn(string endOfLine)
    {
        const string testCode = """
                                static class E
                                {
                                    extension(int x)
                                    {
                                        public void M() {|RH5417:{|} } } }
                                """;
        const string fixedCode = """
                                 static class E
                                 {
                                     extension(int x)
                                     {
                                         public void M()
                                         {
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the closing brace of a type in a file-scoped namespace gets a line of its own, and nothing else moves,
    /// under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixGivesTheClosingBraceOfATypeInAFileScopedNamespaceALineOfItsOwn(string endOfLine)
    {
        const string testCode = """
                                namespace N;

                                class C
                                {
                                    void M() {|RH5417:{|} } }
                                """;
        const string fixedCode = """
                                 namespace N;

                                 class C
                                 {
                                     void M()
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the closing brace of an accessor list's member, a property, gets the type's closing brace behind it a
    /// line of its own, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixGivesTheClosingBraceBehindAPropertysAccessorListALineOfItsOwn(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int P { get {|RH5417:{|} return 1; } } }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int P
                                     {
                                         get
                                         {
                                             return 1;
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the semicolon behind the moved closing brace of a type stays behind it, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixKeepsTheSemicolonBehindTheMovedClosingBrace(string endOfLine)
    {
        const string testCode = """
                                struct S
                                {
                                    void M() {|RH5417:{|} } };
                                """;
        const string fixedCode = """
                                 struct S
                                 {
                                     void M()
                                     {
                                     }
                                 };
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the SHARED-FIX-007 example of an ordinary comment in the gap: it belongs to the member's closing brace and
    /// stays behind it, and the type's closing brace starts the next line, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixKeepsACommentInTheGapBehindTheMemberAndMovesTheClosingBrace(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M() {|RH5417:{|} } /* c */ }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M()
                                     {
                                     } /* c */
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that an end-of-line comment behind the moved closing brace stays behind it, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixKeepsAnEndOfLineCommentBehindTheMovedClosingBrace(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M() {|RH5417:{|} } } // c
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M()
                                     {
                                     }
                                 } // c
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a <c>/** */</c> comment in the gap goes with the closing brace to the next line where the document is
    /// parsed with documentation comments, since it is that brace's leading trivia, and stays behind the member where it is
    /// not, since it is then an ordinary comment that the member's closing brace owns, under LF and CRLF
    /// </summary>
    /// <param name="documentationMode">The documentation mode the source is parsed with</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <param name="fixedLastLines">The expected last two lines of the result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(DocumentationMode.Parse, "\n", "    }\n/** c */ }", DisplayName = "Parse, LF")]
    [DataRow(DocumentationMode.Parse, "\r\n", "    }\n/** c */ }", DisplayName = "Parse, CRLF")]
    [DataRow(DocumentationMode.Diagnose, "\n", "    }\n/** c */ }", DisplayName = "Diagnose, LF")]
    [DataRow(DocumentationMode.None, "\n", "    } /** c */\n}", DisplayName = "None, LF")]
    [DataRow(DocumentationMode.None, "\r\n", "    } /** c */\n}", DisplayName = "None, CRLF")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixPlacesTheLineBreakInFrontOfTheBraceByTheOwnerOfADelimitedDocumentationComment(DocumentationMode documentationMode,
                                                                                                       string endOfLine,
                                                                                                       string fixedLastLines)
    {
        const string testCode = """
                                class C
                                {
                                    void M() {|RH5417:{|} } /** c */ }
                                """;
        var fixedCode = "class C\n{\n    void M()\n    {\n" + fixedLastLines;

        await Verify(ConvertEndOfLine(testCode, endOfLine),
                     ConvertEndOfLine(fixedCode, endOfLine),
                     test => test.SolutionTransforms.Add((solution, projectId) => ApplyDocumentationModeToTestProject(solution,
                                                                                                                      projectId,
                                                                                                                      documentationMode)));
    }

    /// <summary>
    /// Verifies the SHARED-FIX-007 example of a member of the list around behind the moved closing brace of a nested type:
    /// the nested type's brace starts a line of its own, and the member and the outer brace stay behind it, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixKeepsAMemberOfTheOuterListBehindTheMovedClosingBraceOfANestedType(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    class D
                                    {
                                        void N() {|RH5417:{|} } } int _x; }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     class D
                                     {
                                         void N()
                                         {
                                         }
                                     } int _x; }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the SHARED-FIX-007 example on the other side: a closing brace behind another member than the fixed one stays
    /// behind that member, which the fix separates from the fixed member, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixKeepsAClosingBraceBehindAnotherMemberThanTheFixedOne(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M() {|RH5417:{|} } int _x; }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M()
                                     {
                                     }
                                     int _x; }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that where the fixed member is the first of three on its line, the closing brace behind the last of them
    /// stays behind it, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixKeepsTheClosingBraceBehindTheLastOfThreeMembersOnTheFixedMembersLine(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M() {|RH5417:{|} } int _y; int _x; }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M()
                                     {
                                     }
                                     int _y; int _x; }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the SHARED-FIX-007 example on the other side: across a gap whose only line break lies inside a multi-line
    /// comment, the closing brace does not share the member's line and stays, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixKeepsAClosingBraceBehindAMultiLineComment(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M() {|RH5417:{|} } /* a
                                    b */ }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M()
                                     {
                                     } /* a
                                     b */ }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that where the fixed member's chain starts on a line that begins with the tail of a multi-line comment, the
    /// closing brace stays behind the member, as the members on its lines do, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixKeepsTheClosingBraceWhereTheChainStartsOnTheTailOfAComment(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    /* a
                                    b */ void M() {|RH5417:{|} } }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     /* a
                                     b */ void M()
                                     {
                                     } }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a closing brace behind a conditional directive in the gap starts its own line already, and the fix
    /// keeps the directive and the brace as written, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixKeepsADirectiveInTheGapInFrontOfTheClosingBrace(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M() {|RH5417:{|} }
                                #if DEBUG
                                    int _x;
                                #endif
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M()
                                     {
                                     }
                                 #if DEBUG
                                     int _x;
                                 #endif
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the closing brace of a type that starts on a line beginning with the continuation of a sibling's
    /// wrapped initializer gets a line of its own in the column of the sibling's line, where the type's chain starts on
    /// a line that begins with a member, and so does the brace outward from it, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixGivesTheClosingBraceOfATypeThatStartsBehindTheContinuationOfASiblingsInitializerTheColumnOfTheSiblingsLine(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int _a = 1 +
                                        2; class D
                                    {
                                        void N() {|RH5417:{|} } } }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int _a = 1 +
                                         2; class D
                                     {
                                         void N()
                                         {
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the closing brace of a type gets a line of its own where a member in front of the type stands on
    /// the type's line but does not start it, because the line begins with the continuation of a sibling's wrapped
    /// initializer: the type's chain starts on the sibling's line, which begins with a member, so the brace takes that
    /// line's column, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixGivesTheClosingBraceOfATypeThatStartsBehindAMemberThatDoesNotStartItsLineTheColumnOfTheChainsLine(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int _a = 1 +
                                        2; int _b; class D
                                    {
                                        void N() {|RH5417:{|} } } }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int _a = 1 +
                                         2; int _b; class D
                                     {
                                         void N()
                                         {
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the closing brace of a type that starts on a line beginning with a statement of a sibling's body
    /// gets a line of its own in the column of the line on which the sibling starts, where the type's chain starts, and
    /// so does the brace outward from it, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixGivesTheClosingBraceOfATypeThatStartsBehindAStatementOfASiblingsBodyTheColumnOfTheSiblingsLine(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void K()
                                    {
                                        System.Console.WriteLine(); } class D
                                    {
                                        void N() {|RH5417:{|} } } }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void K()
                                     {
                                         System.Console.WriteLine(); } class D
                                     {
                                         void N()
                                         {
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the closing brace of a type that starts on a line beginning with the closing brace of a sibling's
    /// body gets a line of its own in the column of the line on which the sibling starts, where the type's chain
    /// starts, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixGivesTheClosingBraceOfATypeThatStartsBehindTheClosingBraceOfASiblingsBodyTheColumnOfTheSiblingsLine(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void K()
                                    {
                                    } class D
                                    {
                                        void N() {|RH5417:{|} } } }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void K()
                                     {
                                     } class D
                                     {
                                         void N()
                                         {
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the closing brace of a type that starts on a line beginning with a member of a nested sibling
    /// type, which is no member of the type's own list, gets a line of its own in the column of the line on which the
    /// sibling type starts, where the type's chain starts, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixGivesTheClosingBraceOfATypeThatStartsBehindAMemberNestedInASiblingTheColumnOfTheSiblingsLine(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    class B
                                    {
                                        int _b; } class D
                                    {
                                        void N() {|RH5417:{|} } } }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     class B
                                     {
                                         int _b; } class D
                                     {
                                         void N()
                                         {
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the closing brace of a type that starts on the later line of a sibling's verbatim string gets a
    /// line of its own in the column of the line on which the sibling starts, where the type's chain starts, under LF
    /// and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixGivesTheClosingBraceOfATypeThatStartsBehindTheLastLineOfAVerbatimStringTheColumnOfTheSiblingsLine(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    string _s = @"a
                                b"; class D
                                    {
                                        void N() {|RH5417:{|} } } }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     string _s = @"a
                                 b"; class D
                                     {
                                         void N()
                                         {
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the closing brace of a type that starts on a line beginning with the tail of a multi-line comment
    /// stays behind the fixed member, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixKeepsTheClosingBraceOfATypeThatStartsBehindTheTailOfAMultiLineComment(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int _x; /* a
                                b */ class D
                                    {
                                        void N() {|RH5417:{|} } } }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int _x; /* a
                                 b */ class D
                                     {
                                         void N()
                                         {
                                         } } }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the closing brace of a type that starts on a line beginning with the tail of a multi-line comment
    /// stays behind the fixed member also where that tail stands in the column of the members, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixKeepsTheClosingBraceOfATypeThatStartsBehindTheTailOfAMultiLineCommentInTheMemberColumn(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int _x; /* a
                                    b */ class D
                                    {
                                        void N() {|RH5417:{|} } } }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int _x; /* a
                                     b */ class D
                                     {
                                         void N()
                                         {
                                         } } }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the closing brace of a type that starts on the line of the header and opening brace of the type
    /// around it stays behind the fixed member, and so does the brace of the type around it, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixKeepsTheClosingBraceOfATypeThatStartsBehindTheOneLineHeaderOfTheTypeAroundIt(string endOfLine)
    {
        const string testCode = """
                                class C { class D
                                    {
                                        void N() {|RH5417:{|} } } }
                                """;
        const string fixedCode = """
                                 class C { class D
                                     {
                                         void N()
                                         {
                                         } } }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the closing brace of a type that starts on the line of the header and opening brace of the
    /// namespace around it stays behind the fixed member, and so does the namespace's brace, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixKeepsTheClosingBraceOfATypeThatStartsBehindTheOneLineHeaderOfTheNamespaceAroundIt(string endOfLine)
    {
        const string testCode = """
                                namespace N { class D
                                    {
                                        void M() {|RH5417:{|} } } }
                                """;
        const string fixedCode = """
                                 namespace N { class D
                                     {
                                         void M()
                                         {
                                         } } }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that, outward from the fixed member, each closing brace gets a line of its own in the column of the
    /// line where its owner's chain starts: the nested type starts its line, and the type around it starts behind the
    /// continuation of a sibling's wrapped initializer, so its brace takes the column of the sibling's line, under LF
    /// and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixGivesEachClosingBraceOutwardFromANestedTypeTheColumnOfTheLineWhereItsOwnersChainStarts(string endOfLine)
    {
        const string testCode = """
                                class B
                                {
                                    int _a = 1 +
                                        2; class C
                                    {
                                        class D
                                        {
                                            void N() {|RH5417:{|} } } } }
                                """;
        const string fixedCode = """
                                 class B
                                 {
                                     int _a = 1 +
                                         2; class C
                                     {
                                         class D
                                         {
                                             void N()
                                             {
                                             }
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the closing brace of a type that starts its line behind a comment whose text starts on that line
    /// gets a line of its own, in the column of that line, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixGivesTheClosingBraceOfATypeBehindACommentThatStartsItsLineALineOfItsOwn(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    /* c */ class D
                                    {
                                        void N() {|RH5417:{|} } } }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     /* c */ class D
                                     {
                                         void N()
                                         {
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the closing brace of a type that starts behind a member of its list that starts the line gets a
    /// line of its own, in the column of that line, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixGivesTheClosingBraceOfATypeBehindAMemberThatStartsItsLineALineOfItsOwn(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int _x; class D
                                    {
                                        void N() {|RH5417:{|} } } }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int _x; class D
                                     {
                                         void N()
                                         {
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the SHARED-FIX-007 example of a namespace and a type written on one line around a nested type: the nested
    /// type starts its line, so its brace moves; the line of the type around it begins with the namespace's header, so that
    /// type's brace and the namespace's brace stay behind the moved brace, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixMovesTheClosingBraceOfANestedTypeAndKeepsTheBracesBehindItWhereTheNextOwnerStartsBehindANamespaceHeader(string endOfLine)
    {
        const string testCode = """
                                namespace N { class C
                                {
                                    class D
                                    {
                                        void M() {|RH5417:{|} } } } }
                                """;
        const string fixedCode = """
                                 namespace N { class C
                                 {
                                     class D
                                     {
                                         void M()
                                         {
                                         }
                                     } } }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that Fix All over two members on one line in front of the type's closing brace gives, in one iteration, the
    /// result of the single fixes in document order: each member and the brace on a line of its own, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixAllGivesTwoMembersAndTheClosingBraceOnOneLineLinesOfTheirOwn(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M() {|RH5417:{|} } void N() {|RH5417:{|} } }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M()
                                     {
                                     }
                                     void N()
                                     {
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that Fix All over a member of a nested type and a member of the outer type behind the nested type's closing
    /// brace gives, in one iteration, the result of the single fixes in document order: the nested type's brace, the outer
    /// member, and the outer brace each on lines of their own, in the columns of their lists, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixAllAcrossANestedTypeGivesEachClosingBraceALineOfItsOwn(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    class D
                                    {
                                        void N() {|RH5417:{|} } } void P() {|RH5417:{|} } }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     class D
                                     {
                                         void N()
                                         {
                                         }
                                     }
                                     void P()
                                     {
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that Fix All over two members of one list, the second in a nested type that starts on the continuation line
    /// of the first member's wrapped parameter list, gives in one iteration the result of the single fixes in document
    /// order: the first member and the nested type are separated, and the nested type's closing brace and the brace behind
    /// it each get a line of their own, in the column of the line where their owner's chain starts, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixAllGivesTheClosingBraceOfATypeThatStartsBehindASiblingsWrappedParameterListALineOfItsOwn(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void K(
                                        int a) {|RH5417:{|} } class D
                                    {
                                        void N() {|RH5417:{|} } } }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void K(int a)
                                     {
                                     }
                                     class D
                                     {
                                         void N()
                                         {
                                         }
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the single fixes of two members of one list, the second in a nested type that starts on the
    /// continuation line of the first member's wrapped parameter list, give the result of Fix All in either order: the
    /// nested type's chain starts on the first member's line, which begins with a member, both before and after the first
    /// member's fix, so the nested type's closing brace moves in either order, under LF and CRLF
    /// </summary>
    /// <param name="order">The names of the methods in the order their fixes are applied</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("KN", "\n")]
    [DataRow("KN", "\r\n")]
    [DataRow("NK", "\n")]
    [DataRow("NK", "\r\n")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("SHARED-FIX-007")]
    public async Task EveryOrderOfTheSingleFixesGivesTheClosingBraceOfATypeThatStartsBehindASiblingsWrappedParameterListALineOfItsOwn(string order,
                                                                                                                                      string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void K(
                                        int a) { } class D
                                    {
                                        void N() { } } }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void K(int a)
                                     {
                                     }
                                     class D
                                     {
                                         void N()
                                         {
                                         }
                                     }
                                 }
                                 """;

        var actual = await ApplyCodeFixesAtInOrderAsync(ConvertEndOfLine(testData, endOfLine),
                                                        RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzer.DiagnosticId,
                                                        order.Select(name => (Func<SyntaxNode, Location>)(root => root.DescendantNodes()
                                                                                                                      .OfType<MethodDeclarationSyntax>()
                                                                                                                      .Single(method => method.Identifier.ValueText
                                                                                                                                        == name.ToString())
                                                                                                                      .Body
                                                                                                                      .OpenBraceToken
                                                                                                                      .GetLocation()))
                                                             .ToArray());

        Assert.AreEqual(ConvertEndOfLine(fixedData, endOfLine), actual, $"The fixes applied in the order {order} must give the result of Fix All.");

        await Verify(actual);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                class C
                                {
                                    void M() {|#0:{|} } void N() {|#1:{|} } }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M()
                                     {
                                     }
                                     void N()
                                     {
                                     }
                                 }
                                 """;

        // Both members and the type's closing brace share one line; the single fixes and Fix All give each of them a line of
        // its own, the brace behind the last member included
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}