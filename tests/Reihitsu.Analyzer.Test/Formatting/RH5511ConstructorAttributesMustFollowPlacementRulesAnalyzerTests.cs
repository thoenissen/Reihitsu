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
    /// Verifies that the code fix is offered for a list whose line comment keeps its <c>]</c> on the next line, moves the token
    /// behind the list onto the next line, and leaves the comment between the same two tokens, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5511-003")]
    [Requirement("SHARED-ATTR-029")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyCodeFixKeepsACommentBetweenTheListsBrackets(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    {|RH5511:[A // c
                                    ]|} C()
                                    {
                                    }
                                }

                                sealed class A : System.Attribute;
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     [A // c
                                     ]
                                     C()
                                     {
                                     }
                                 }

                                 sealed class A : System.Attribute;
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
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
    /// Verifies that no fix is offered for an attribute list on a tab-indented line, because RH5601 reports the tab
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-015")]
    public async Task VerifyNoCodeFixIsOfferedOnATabIndentedLine()
    {
        const string testData = "internal class Example\n{\n\tprivate int _pad; {|RH5511:[First]|} internal Example() { }\n}\nsealed class FirstAttribute : System.Attribute\n{\n}\n";

        await VerifyNoCodeFixIsOffered(testData);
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
    [Requirement("SHARED-ATTR-032")]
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

                                     class D {
                                         [A]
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
    /// Verifies the specification example of an ordinary comment in the gap on each side of the constructor: a comment that
    /// RH5104 reports stands on a line that the fix would change, so the diagnostic is reported and no code fix is offered,
    /// under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-ATTR-026")]
    [Requirement("SHARED-FIX-017")]
    public async Task VerifySpecificationExampleOfACommentInTheGapOnEachSideWithholdsTheFix(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  int _x; /* c */ {|RH5511:[A]|} C() { } /* d */ int _y;
                              }

                              class AAttribute : System.Attribute
                              {
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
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

        await Verify(ConvertEndOfLine(testData, endOfLine),
                     ConvertEndOfLine(fixedData, endOfLine),
                     test => test.SolutionTransforms.Add((solution, projectId) => ApplyDocumentationModeToTestProject(solution,
                                                                                                                      projectId,
                                                                                                                      documentationMode)));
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

        await Verify(ConvertEndOfLine(testData, endOfLine),
                     ConvertEndOfLine(fixedData, endOfLine),
                     test => test.SolutionTransforms.Add(ApplyDocumentationModeNoneToTestProject));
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
    /// Verifies that the code fix indents the member correctly when the attribute list's line is itself the continuation of a
    /// multi-line documentation comment that started on an earlier line. Nesting depth does not read that line's text at all,
    /// so the comment's own internal alignment cannot influence the result
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyCodeFixIndentsCorrectlyWhenLineBeginsInsideMultiLineComment()
    {
        const string source = """
                              internal class Example
                              {
                                  /** note
                                         continued */ {|RH5511:[First]|} internal Example() { }
                              }
                              sealed class FirstAttribute : System.Attribute
                              {
                              }
                              """;
        const string fixedSource = """
                                   internal class Example
                                   {
                                       /** note
                                              continued */ [First]
                                       internal Example() { }
                                   }
                                   sealed class FirstAttribute : System.Attribute
                                   {
                                   }
                                   """;

        await Verify(source, fixedSource);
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
    /// Verifies that a multi-line comment that starts behind another declaration and ends in front of the attribute list
    /// withholds the fix: a comment that RH5104 reports stands on a line that the fix would change, so the diagnostic is
    /// reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-017")]
    public async Task VerifyAMultiLineCommentBehindAnotherDeclarationWithholdsTheFix()
    {
        const string source = """
                              internal class Example
                              {
                                  internal int Field; /* note
                                     continued */ {|RH5511:[First]|} internal Example() { }
                              }
                              sealed class FirstAttribute : System.Attribute
                              {
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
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

    /// <summary>
    /// Verifies the example of SHARED-ATTR-028: a <c>param:</c> or <c>typevar:</c> list of every constructor, static ones
    /// included that shares its line with the declaration is reported, and that no other list is
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5511-001")]
    [Requirement("SHARED-ATTR-028")]
    public async Task VerifyDiagnosticForParamAndTypevarListsOnTheDeclarationsOfTheRule()
    {
        await Verify(ParamAndTypevarAttributeListSources.MarkedFor(ParamAndTypevarAttributeListSources.Placement, "RH5511"));
    }

    /// <summary>
    /// Verifies the specification example: a list that shares its line only with the code in front of it is reported, behind a
    /// member
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5511-001")]
    [Requirement("SHARED-ATTR-031")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleListBehindCodeOnItsLineIsReported(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int _a; {|RH5511:[A]|}
                                    C()
                                    {
                                    }
                                }

                                sealed class A : System.Attribute;
                                """;

        await Verify(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: the fix starts the list on its own line at the indentation of the declaration, and the declaration on
    /// the next one
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5511-003")]
    [Requirement("SHARED-ATTR-032")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleFixGivesAListBehindCodeALineOfItsOwn(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int _a; {|RH5511:[A]|} C()
                                    {
                                    }
                                }

                                sealed class A : System.Attribute;
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int _a;
                                     [A]
                                     C()
                                     {
                                     }
                                 }

                                 sealed class A : System.Attribute;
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
    [DataRow("{|RH5511:[System.Obsolete]|} C() { } /** c\n        d */ int _a;")]
    [DataRow("{|RH5511:[System.Obsolete]|} C()\n    {\n    } /* c\n        d */ int _a;")]
    [DataRow("int _a; /** c\n        d */ {|RH5511:[System.Obsolete]|} C() { }")]
    [DataRow("int _a; /* c\n        d */ [System.CLSCompliant(false)]\n    {|RH5511:[System.Obsolete]|} C() { }")]
    [Requirement("SHARED-ATTR-026")]
    [Requirement("SHARED-FIX-020")]
    public async Task NoFixIsOfferedWhereOnlyACommentOnSeveralLinesSeparatesTheMemberFromAnotherOne(string members)
    {
        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed($"class C\n{{\n    {members}\n}}");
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