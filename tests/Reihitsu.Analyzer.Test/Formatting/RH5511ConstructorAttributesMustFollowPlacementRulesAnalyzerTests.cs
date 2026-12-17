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
/// Test methods for <see cref="RH5511ConstructorAttributesMustFollowPlacementRulesAnalyzer"/> and <see cref="RH5511ConstructorAttributesMustFollowPlacementRulesCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5511ConstructorAttributesMustFollowPlacementRulesAnalyzerTests : BatchCodeFixTestsBase<RH5511ConstructorAttributesMustFollowPlacementRulesAnalyzer, RH5511ConstructorAttributesMustFollowPlacementRulesCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that policy violations are detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5511-001")]
    [Requirement("RH5511-002")]
    [Requirement("RH5511-003")]
    public async Task VerifyDiagnosticAndCodeFixForPolicyViolation()
    {
        const string testData = """
                                internal class Example
                                {
                                    {|#0:[First]|} internal Example() { }
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                sealed class SecondAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     [First]
                                     internal Example() { }
                                 }
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 sealed class SecondAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5511ConstructorAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that compliant code is not flagged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5511-001")]
    public async Task VerifyNoDiagnosticForCompliantCode()
    {
        const string testData = """
                                internal class Example
                                {
                                    [First]
                                    internal Example() { }
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                sealed class SecondAttribute : System.Attribute
                                {
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that commented violations are still reported without offering an unsafe code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5511-004")]
    [Requirement("SHARED-ATTR-011")]
    public async Task VerifyDiagnosticWithoutCodeFixWhenCommentsArePresent()
    {
        const string testData = """
                                internal class Example
                                {
                                    {|#0:[First /* keep */]|} internal Example() { }
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                sealed class SecondAttribute : System.Attribute
                                {
                                }
                                """;
        const string codeFixData = """
                                   internal class Example
                                   {
                                       [First /* keep */] internal Example() { }
                                   }
                                   sealed class FirstAttribute : System.Attribute
                                   {
                                   }
                                   sealed class SecondAttribute : System.Attribute
                                   {
                                   }
                                   """;

        await Verify(testData,
                     Diagnostics(RH5511ConstructorAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));

        var actions = await GetCodeFixActionsAsync(codeFixData,
                                                   RH5511ConstructorAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<AttributeListSyntax>()
                                                               .First()
                                                               .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifies that no code fix is offered when the enclosing class is missing its closing brace. The
    /// indentation level cannot be computed from a scope the parser has not closed yet, and this is ordinary
    /// mid-edit source rather than a defect to correct
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5511-004")]
    [Requirement("SHARED-ATTR-012")]
    public async Task VerifyNoCodeFixWhenEnclosingTypeIsMissingClosingBrace()
    {
        const string codeFixData = """
                                   internal class Example
                                   {
                                       [First] internal Example() { }
                                   """;

        var actions = await GetCodeFixActionsAsync(codeFixData,
                                                   RH5511ConstructorAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<AttributeListSyntax>()
                                                               .First()
                                                               .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifies that the code fix gives the attribute list and the member lines of their own, at the attribute list's
    /// syntactic nesting depth, when another declaration precedes the list on the same physical line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-007")]
    public async Task VerifyCodeFixIndentsAtNestingDepthWhenPrecededByOtherSourceOnSameLine()
    {
        const string testData = """
                                internal class Example
                                {
                                    private int _pad; {|#0:[First]|} internal Example() { }
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     private int _pad;
                                     [First]
                                     internal Example() { }
                                 }
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5511ConstructorAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the code fix indents the member at the attribute list's syntactic nesting depth rather than
    /// at a preceding directive's own indentation
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5511-003")]
    [Requirement("SHARED-ATTR-008")]
    public async Task VerifyCodeFixIndentsAtNestingDepthRatherThanPrecedingDirectiveIndentation()
    {
        const string testData = """
                                internal class Example
                                {
                                        #pragma warning disable 1591
                                    {|#0:[First]|} internal Example() { }
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 internal class Example
                                 {
                                         #pragma warning disable 1591
                                     [First]
                                     internal Example() { }
                                 }
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5511ConstructorAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the code fix indents the member at the attribute list's canonical nesting depth rather than
    /// matching whatever non-canonical depth the list itself already happens to sit at
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5511-003")]
    [Requirement("SHARED-ATTR-008")]
    public async Task VerifyCodeFixUsesCanonicalIndentationRegardlessOfTheAttributeListsOwnDepth()
    {
        const string testData = """
                                internal class Example
                                {
                                        {|#0:[First]|} internal Example() { }
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 internal class Example
                                 {
                                         [First]
                                     internal Example() { }
                                 }
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5511ConstructorAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the code fix always emits spaces for the computed indentation of the attribute list and the member,
    /// even when another declaration on the same line is itself tab-indented, and leaves that declaration's tab as written
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-007")]
    public async Task VerifyCodeFixUsesSpacesRegardlessOfSurroundingTabIndentation()
    {
        const string testData = "internal class Example\n{\n\tprivate int _pad; {|#0:[First]|} internal Example() { }\n}\nsealed class FirstAttribute : System.Attribute\n{\n}\n";
        const string fixedData = "internal class Example\n{\n\tprivate int _pad;\n    [First]\n    internal Example() { }\n}\nsealed class FirstAttribute : System.Attribute\n{\n}\n";

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5511ConstructorAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the specification example: on lines indented off the depth, the fix starts every line it writes between the
    /// constructor and a member on its line at the depth of the class body, in front of the list and behind the
    /// declaration, and the lines it does not start keep their whitespace, one fix at a time and with Fix All, under LF
    /// and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-ATTR-026")]
    public async Task VerifySpecificationExampleOfMembersOnALineIndentedOffTheDepth(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                        int _x; {|RH5511:[A]|} C() { }
                                }

                                class D
                                {
                                        {|RH5511:[A]|} D() { } int _y;
                                }

                                class AAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                         int _x;
                                     [A]
                                     C() { }
                                 }

                                 class D
                                 {
                                         [A]
                                     D() { }
                                     int _y;
                                 }

                                 class AAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: on tab-indented lines, the fix starts every line it writes between the
    /// constructor and a member on its line with spaces at the depth of the class body, in front of the list and behind the
    /// declaration, and the lines it does not start keep their tab, one fix at a time and with Fix All, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-ATTR-026")]
    public async Task VerifySpecificationExampleOfMembersOnATabIndentedLine(string endOfLine)
    {
        var testData = ExpandWhitespaceMarkers("""
                                               class C
                                               {
                                               →int _x; {|RH5511:[A]|} C() { }
                                               }

                                               class D
                                               {
                                               →{|RH5511:[A]|} D() { } int _y;
                                               }

                                               class AAttribute : System.Attribute
                                               {
                                               }
                                               """);
        var fixedData = ExpandWhitespaceMarkers("""
                                                class C
                                                {
                                                →int _x;
                                                    [A]
                                                    C() { }
                                                }

                                                class D
                                                {
                                                →[A]
                                                    D() { }
                                                    int _y;
                                                }

                                                class AAttribute : System.Attribute
                                                {
                                                }
                                                """);

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: on the line of a type written on one line, which begins with the type's header,
    /// the fix separates the constructor from the member in front of the list and from the member behind the declaration
    /// all the same, at the depth of the class body, one fix at a time and with Fix All, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-ATTR-026")]
    public async Task VerifySpecificationExampleOfMembersOfATypeWrittenOnOneLine(string endOfLine)
    {
        const string testData = """
                                namespace N
                                {
                                    class C { int _x; {|RH5511:[A]|} C() { } }

                                    class D { {|RH5511:[A]|} D() { } int _y; }

                                    class AAttribute : System.Attribute
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 namespace N
                                 {
                                     class C { int _x;
                                         [A]
                                         C() { } }

                                     class D { [A]
                                         D() { }
                                         int _y; }

                                     class AAttribute : System.Attribute
                                     {
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: an ordinary comment in the gap on each side of the constructor stays behind the
    /// token in front of it, and the list and the member behind the declaration start the next line at the depth of the
    /// class body, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-ATTR-026")]
    [Requirement("SHARED-FIX-007")]
    public async Task VerifySpecificationExampleOfACommentInTheGapOnEachSide(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int _x; /* c */ {|RH5511:[A]|} C() { } /* d */ int _y;
                                }

                                class AAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int _x; /* c */
                                     [A]
                                     C() { } /* d */
                                     int _y;
                                 }

                                 class AAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: a documentation comment in the gap on each side of the constructor belongs to the
    /// token behind it and starts the next line with it, at the depth of the class body, where the document is parsed with
    /// documentation comments, under LF and CRLF
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(DocumentationMode.Parse, "\n")]
    [DataRow(DocumentationMode.Parse, "\r\n")]
    [DataRow(DocumentationMode.Diagnose, "\n")]
    [DataRow(DocumentationMode.Diagnose, "\r\n")]
    [Requirement("SHARED-ATTR-026")]
    [Requirement("SHARED-FIX-007")]
    public async Task VerifySpecificationExampleOfADocumentationCommentInTheGapOnEachSide(DocumentationMode documentationMode, string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int _x; /** c */ {|RH5511:[A]|} C() { } /** d */ int _y;
                                }

                                class AAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int _x;
                                     /** c */ [A]
                                     C() { }
                                     /** d */ int _y;
                                 }

                                 class AAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testData, endOfLine), ConvertEndOfLine(fixedData, endOfLine), test => test.SolutionTransforms.Add((solution, projectId) => ApplyDocumentationModeToTestProject(solution, projectId, documentationMode)));
    }

    /// <summary>
    /// Verifies that a documentation comment in the gap on each side of the constructor stays behind the token in front of
    /// it, as an ordinary comment does, where the document is parsed without documentation comments, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-ATTR-026")]
    [Requirement("SHARED-FIX-007")]
    public async Task VerifyDocumentationCommentsInTheGapStayBehindTheTokenInFrontWithoutDocumentationParsing(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int _x; /** c */ {|RH5511:[A]|} C() { } /** d */ int _y;
                                }

                                class AAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int _x; /** c */
                                     [A]
                                     C() { } /** d */
                                     int _y;
                                 }

                                 class AAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testData, endOfLine), ConvertEndOfLine(fixedData, endOfLine), test => test.SolutionTransforms.Add(ApplyDocumentationModeNoneToTestProject));
    }

    /// <summary>
    /// Verifies that on a line that begins with the continuation of a sibling's wrapped initializer, the fix separates the
    /// constructor from the member in front of the list and from the member behind the declaration, at the depth of the
    /// class body, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-ATTR-026")]
    public async Task VerifyCodeFixSeparatesBothSidesOnALineThatBeginsWithTheContinuationOfASiblingsInitializer(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    private int _x = F(
                                        1); {|RH5511:[A]|} C() { } int _y;

                                    private static int F(int value) => value;
                                }

                                class AAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     private int _x = F(
                                         1);
                                     [A]
                                     C() { }
                                     int _y;

                                     private static int F(int value) => value;
                                 }

                                 class AAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the member behind the declaration, on a tab-indented line on which nothing stands in front of the list,
    /// starts its line with spaces at the depth of the class body, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-ATTR-026")]
    public async Task VerifyCodeFixIndentsTheMemberBehindTheDeclarationWithSpacesOnATabIndentedLine(string endOfLine)
    {
        const string testData = "internal class Example\n{\n\t{|RH5511:[First]|} internal Example() { } private int _pad;\n}\nsealed class FirstAttribute : System.Attribute\n{\n}\n";
        const string fixedData = "internal class Example\n{\n\t[First]\n    internal Example() { }\n    private int _pad;\n}\nsealed class FirstAttribute : System.Attribute\n{\n}\n";

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the code fix indents the member at the attribute list's syntactic nesting depth when the
    /// attribute list itself spans multiple lines, using the depth rather than the column of either line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5511-003")]
    [Requirement("SHARED-ATTR-004")]
    [Requirement("SHARED-ATTR-008")]
    public async Task VerifyCodeFixIndentsAtNestingDepthForMultiLineAttributeList()
    {
        const string testData = """
                                internal class Example
                                {
                                    {|#0:[First(
                                        1)]|} internal Example() { }
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                    internal FirstAttribute(int value) { }
                                }
                                """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     [First(
                                         1)]
                                     internal Example() { }
                                 }
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                     internal FirstAttribute(int value) { }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5511ConstructorAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the code fix indents the member correctly when the attribute list's line is itself the
    /// continuation of a multi-line comment that started on an earlier line. Nesting depth does not read that
    /// line's text at all, so the comment's own internal alignment cannot influence the result
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyCodeFixIndentsCorrectlyWhenLineBeginsInsideMultiLineComment()
    {
        const string testData = """
                                internal class Example
                                {
                                    /* note
                                           continued */ {|#0:[First]|} internal Example() { }
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     /* note
                                            continued */ [First]
                                     internal Example() { }
                                 }
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5511ConstructorAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the code fix indents the member correctly when the attribute list's line is itself the
    /// continuation of a multi-line verbatim string literal that started on an earlier line. Unlike a comment,
    /// this continuation is part of a token's own span rather than trivia, but nesting depth is unaffected either way
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-007")]
    public async Task VerifyCodeFixIndentsCorrectlyWhenLineBeginsInsideMultiLineVerbatimString()
    {
        const string testData = """
                                internal class Example
                                {
                                    private const string Text = @"a
                                          b"; {|#0:[First]|} internal Example() { }
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     private const string Text = @"a
                                           b";
                                     [First]
                                     internal Example() { }
                                 }
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5511ConstructorAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the code fix indents the member correctly when another declaration precedes a multi-line
    /// comment on the comment's own starting line, leaving the attribute list's leading trivia empty
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyCodeFixIndentsCorrectlyWhenTokenPrecedesMultiLineCommentOnSameLine()
    {
        const string testData = """
                                internal class Example
                                {
                                    internal int Field; /* note
                                       continued */ {|#0:[First]|} internal Example() { }
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     internal int Field; /* note
                                        continued */ [First]
                                     internal Example() { }
                                 }
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5511ConstructorAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the code fix indents the member correctly when a second attribute list starts on the
    /// continuation line of a first, multi-line attribute list. The second list's own first token begins its
    /// physical line, but that line is a syntactic continuation of the multi-line list, not the declaration's own
    /// indentation
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-004")]
    [Requirement("SHARED-ATTR-007")]
    [Requirement("SHARED-ATTR-008")]
    public async Task VerifyCodeFixIndentsCorrectlyWhenSecondAttributeListStartsOnMultiLineListsContinuationLine()
    {
        const string testData = """
                                internal class Example
                                {
                                    {|#0:[First(
                                        1)]|} {|#1:[Second]|} internal Example() { }
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                    internal FirstAttribute(int value) { }
                                }
                                sealed class SecondAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     [First(
                                         1)]
                                     [Second]
                                     internal Example() { }
                                 }
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                     internal FirstAttribute(int value) { }
                                 }
                                 sealed class SecondAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5511ConstructorAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies that the code fix indents the member correctly when the attribute list follows a multi-line
    /// parameter list that ends on the attribute's own physical line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-007")]
    public async Task VerifyCodeFixIndentsCorrectlyWhenAttributeListFollowsMultiLineParameterList()
    {
        const string testData = """
                                internal class Example
                                {
                                    internal void M(int a,
                                                    int b) { } {|#0:[First]|} internal Example() { }
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     internal void M(int a,
                                                     int b) { }
                                     [First]
                                     internal Example() { }
                                 }
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5511ConstructorAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the code fix indents the member correctly when the attribute list follows a multi-line field
    /// initializer that ends on the attribute's own physical line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-007")]
    public async Task VerifyCodeFixIndentsCorrectlyWhenAttributeListFollowsMultiLineInitializer()
    {
        const string testData = """
                                internal class Example
                                {
                                    private int Pad =
                                        1 + 2; {|#0:[First]|} internal Example() { }
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     private int Pad =
                                         1 + 2;
                                     [First]
                                     internal Example() { }
                                 }
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5511ConstructorAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that an attribute list with the type specifier on a constructor resolves to the constructor target
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5511-001")]
    [Requirement("SHARED-ATTR-001")]
    public async Task VerifyDiagnosticAndCodeFixForTypeSpecifier()
    {
        const string testData = """
                                internal class Example
                                {
                                    {|#0:[type: First]|} internal Example() { }
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     [type: First]
                                     internal Example() { }
                                 }
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5511ConstructorAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that an attribute list of a static constructor is checked
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5511-001")]
    public async Task VerifyDiagnosticAndCodeFixForStaticConstructor()
    {
        const string testData = """
                                internal class Example
                                {
                                    {|#0:[First]|} static Example() { }
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     [First]
                                     static Example() { }
                                 }
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5511ConstructorAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that Fix All of the lists of two constructors on one line gives the result of the single fixes one after another, in
    /// one iteration, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-ATTR-026")]
    [Requirement("SHARED-FIX-002")]
    public async Task FixAllOfTheListsOfTwoConstructorsOnOneLineEqualsTheSingleFixesInOneIteration(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    {|RH5511:[A]|} C() { } {|RH5511:[A]|} C(int x) { }
                                }

                                class AAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     [A]
                                     C() { }
                                     [A]
                                     C(int x) { }
                                 }

                                 class AAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that Fix All of the lists of two constructors on one line with a comment in the gap between them gives the
    /// result of the single fixes one after another, in one iteration, and the comment stays behind the first constructor,
    /// under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-ATTR-026")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixAllOfTheListsOfTwoConstructorsOnOneLineAcrossACommentEqualsTheSingleFixesInOneIteration(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    {|RH5511:[A]|} C() { } /* c */ {|RH5511:[A]|} C(int x) { }
                                }

                                class AAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     [A]
                                     C() { } /* c */
                                     [A]
                                     C(int x) { }
                                 }

                                 class AAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix, whose rule states its own shared-line handling, separates the constructor from the member in
    /// front of it and keeps the closing brace of the type behind the constructor, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixSeparatesTheMemberInFrontAndKeepsTheClosingBraceBehindTheConstructor(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    int _x; {|RH5511:[Obsolete]|} C() { } }
                                """;
        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     int _x;
                                     [Obsolete]
                                     C() { } }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                internal class Example
                                {
                                    {|#0:[First]|} {|#1:[Second]|} internal Example() { }
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                sealed class SecondAttribute : System.Attribute
                                {
                                }
                                """;

        const string fixedCode = """
                                 internal class Example
                                 {
                                     [First]
                                     [Second]
                                     internal Example() { }
                                 }
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 sealed class SecondAttribute : System.Attribute
                                 {
                                 }
                                 """;

        // The two attribute lists already share one line: under WellKnownFixAllProviders.BatchFixer both fixes
        // are computed against the same original document. The second list's own leading trivia is empty there
        // (the intervening whitespace belongs to the first list's close bracket's trailing trivia instead),
        // which used to make its derived indentation zero-width
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5511ConstructorAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}