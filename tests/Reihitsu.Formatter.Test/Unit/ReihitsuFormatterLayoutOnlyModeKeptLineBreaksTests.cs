using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Unit;

/// <summary>
/// Tests the layout-only mode of the node-level entry point when the caller asks that the parts keep every line break inside
/// them: nothing inside a part is joined or moved, and the rest of the layout-only mode holds as written
/// </summary>
[TestClass]
public class ReihitsuFormatterLayoutOnlyModeKeptLineBreaksTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies the FMT-PIPE-038 example: with the class declaration as target and the code in front of its <c>where</c> clause
    /// and the code behind the clause as parts, the line break behind the base list's colon and the line break inside the
    /// indexer's parameter list stay, and only the clause starts its own line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-038")]
    public async Task SpecExampleClassDeclarationKeepsTheLineBreaksInsideItsParts()
    {
        const string input = """
                             using System;

                             class C<T> :
                                 IDisposable where T : class
                             {
                                 int this[int a,
                                          int b] => a;

                                 public void Dispose()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class C<T> :
                                    IDisposable
                                    where T : class
                                {
                                    int this[int a,
                                             int b] => a;

                                    public void Dispose()
                                    {
                                    }
                                }
                                """;

        await AssertFormatsConstrainedDeclarationAroundItsClauses(input, expected, keepsLineBreaksInParts: true);
    }

    /// <summary>
    /// Verifies the other side of the FMT-PIPE-038 example: where the caller does not ask for it, the same target and parts get
    /// the joins FMT-PIPE-035 makes inside a part, behind the base list's colon and inside the indexer's parameter list
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-038")]
    [Requirement("FMT-PIPE-035")]
    public async Task WithoutTheRequestTheLineBreaksInsideThePartsAreJoined()
    {
        const string input = """
                             using System;

                             class C<T> :
                                 IDisposable where T : class
                             {
                                 int this[int a,
                                          int b] => a;

                                 public void Dispose()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class C<T> : IDisposable
                                    where T : class
                                {
                                    int this[int a, int b] => a;

                                    public void Dispose()
                                    {
                                    }
                                }
                                """;

        await AssertFormatsConstrainedDeclarationAroundItsClauses(input, expected, keepsLineBreaksInParts: false);
    }

    /// <summary>
    /// Verifies the no-join bullet of FMT-PIPE-038: <c>out⏎var v</c> and the argument list <c>P(⏎1, 2)</c> inside a part keep
    /// their line breaks, and a line break with a blank line in front of an argument keeps the blank line of its gap
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-038")]
    public async Task LineBreaksThatFormattingJoinsInsideAPartStayWithTheBlankLinesOfTheirGap()
    {
        const string input = """
                             class C
                             {
                                 void M<T>() where T : class
                                 {
                                     Q(out
                                         var v);
                                     P(
                                         1, 2);
                                     P(

                                         3, 4);
                                 }

                                 void P(int x, int y)
                                 {
                                 }

                                 void Q(out int v)
                                 {
                                     v = 0;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M<T>()
                                        where T : class
                                    {
                                        Q(out
                                            var v);
                                        P(
                                            1, 2);
                                        P(

                                            3, 4);
                                    }

                                    void P(int x, int y)
                                    {
                                    }

                                    void Q(out int v)
                                    {
                                        v = 0;
                                    }
                                }
                                """;

        await AssertFormatsConstrainedDeclarationAroundItsClauses(input, expected, keepsLineBreaksInParts: true);
    }

    /// <summary>
    /// Verifies the move bullet of FMT-PIPE-038: in a chain the chain layout lays out, a line break behind <c>?.</c>, which the
    /// layout would move across two tokens, stays behind it and the part keeps its code instead of being laid out as in the
    /// other mode, and a line break behind <c>.</c>, which the layout would move across one token, stays as well
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-038")]
    public async Task LineBreaksThatTheChainLayoutMovesInsideAPartStay()
    {
        const string input = """
                             using System.Collections.Generic;
                             using System.Linq;

                             class C
                             {
                                 string M<T>(List<T> l) where T : class
                                 {
                                     var a = l
                                         .Where(x => x != null)
                                         .FirstOrDefault()?.
                                         ToString();
                                     var b = l
                                         .Where(x => x != null)
                                         .FirstOrDefault().
                                         ToString();

                                     return  a + b;
                                 }
                             }
                             """;
        const string expected = """
                                using System.Collections.Generic;
                                using System.Linq;

                                class C
                                {
                                    string M<T>(List<T> l)
                                        where T : class
                                    {
                                        var a = l
                                            .Where(x => x != null)
                                            .FirstOrDefault()?.
                                            ToString();
                                        var b = l
                                            .Where(x => x != null)
                                            .FirstOrDefault().
                                            ToString();

                                        return  a + b;
                                    }
                                }
                                """;

        await AssertFormatsConstrainedDeclarationAroundItsClauses(input, expected, keepsLineBreaksInParts: true);
    }

    /// <summary>
    /// Verifies the shift of FMT-PIPE-038's rest of the mode: a body written four columns right of its place moves left as one
    /// piece with its opening brace, and the line break inside its argument list stays, with the line behind it moving by the
    /// same shift
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-038")]
    public async Task LaterLinesOfAPartMoveByItsShiftWithTheirLineBreaksKept()
    {
        const string input = """
                             class C
                             {
                                 void M<T>() where T : class
                                     {
                                         P(
                                             1, 2);
                                     }

                                 void P(int x, int y)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M<T>()
                                        where T : class
                                    {
                                        P(
                                            1, 2);
                                    }

                                    void P(int x, int y)
                                    {
                                    }
                                }
                                """;

        await AssertFormatsConstrainedDeclarationAroundItsClauses(input, expected, keepsLineBreaksInParts: true);
    }

    /// <summary>
    /// Verifies the fallback of FMT-PIPE-038's rest of the mode: a body whose later line would start, by its shift, left of the
    /// indentation of the line on which the target starts is laid out as in the other mode, its wrapped argument list included
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-038")]
    public async Task APartWhoseLaterLineWouldStartLeftOfTheTargetsLineIsLaidOutAsInTheOtherMode()
    {
        const string input = """
                             class C
                             {
                                 class D<T> where T : class
                                             {
                                       int _x = M(
                                           1);
                                             }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    class D<T>
                                        where T : class
                                    {
                                        int _x = M(1);
                                    }
                                }
                                """;

        await AssertFormatsConstrainedDeclarationAroundItsClauses(input, expected, keepsLineBreaksInParts: true);
    }

    /// <summary>
    /// Verifies the shape bullet of FMT-PIPE-038's rest of the mode for a parameter list as target and its parameters as parts:
    /// the line break inside the first parameter, which FMT-PIPE-035 joins, stays, so the parameter still spans lines and every
    /// parameter goes onto its own line, while the line of <c>.V</c> keeps its column, because its part does not move
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-038")]
    public async Task ParameterListDecidesItsShapeOnAPartThatKeepsItsLineBreak()
    {
        const string input = """
                             class K
                             {
                                 public const int V = 1;
                             }

                             class C
                             {
                                 void M(int a = K
                                     .V, int b = 0, int c = 0)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class K
                                {
                                    public const int V = 1;
                                }

                                class C
                                {
                                    void M(int a = K
                                        .V,
                                           int b = 0,
                                           int c = 0)
                                    {
                                    }
                                }
                                """;

        foreach (var endOfLine in _lineEndings)
        {
            var expectedText = NormalizeLineEndings(expected, endOfLine);
            var firstPass = await FormatParameterListOfM(NormalizeLineEndings(input, endOfLine));

            Assert.AreEqual(expectedText, firstPass, $"Unexpected first pass under {DescribeLineEnding(endOfLine)} line endings.");

            var secondPass = await FormatParameterListOfM(firstPass);

            Assert.AreEqual(expectedText, secondPass, $"The second pass must not change the output under {DescribeLineEnding(endOfLine)} line endings.");
        }
    }

    /// <summary>
    /// Returns the constraint clauses of a type or method declaration, or an empty list for any other node
    /// </summary>
    /// <param name="node">The node</param>
    /// <returns>The constraint clauses</returns>
    private static SyntaxList<TypeParameterConstraintClauseSyntax> GetConstraintClauses(SyntaxNode node)
    {
        return node switch
               {
                   TypeDeclarationSyntax typeDeclaration => typeDeclaration.ConstraintClauses,
                   MethodDeclarationSyntax methodDeclaration => methodDeclaration.ConstraintClauses,
                   _ => default
               };
    }

    /// <summary>
    /// Formats the declaration that owns constraint clauses in the layout-only mode, with the code in front of its first clause
    /// and the code behind its last clause as parts and the lines above the parts left to the phases, as the RH5110 fix passes
    /// them, under LF and CRLF, and asserts the document's text after one pass, and that a second pass leaves it unchanged
    /// </summary>
    /// <param name="inputWithLf">Input with LF line endings</param>
    /// <param name="expectedWithLf">Expected output with LF line endings</param>
    /// <param name="keepsLineBreaksInParts">Whether the parts keep every line break inside them</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private async Task AssertFormatsConstrainedDeclarationAroundItsClauses(string inputWithLf, string expectedWithLf, bool keepsLineBreaksInParts)
    {
        foreach (var endOfLine in _lineEndings)
        {
            var expected = NormalizeLineEndings(expectedWithLf, endOfLine);
            var firstPass = await FormatConstrainedDeclaration(NormalizeLineEndings(inputWithLf, endOfLine), keepsLineBreaksInParts);

            Assert.AreEqual(expected, firstPass, $"Unexpected first pass under {DescribeLineEnding(endOfLine)} line endings.");

            var secondPass = await FormatConstrainedDeclaration(firstPass, keepsLineBreaksInParts);

            Assert.AreEqual(expected, secondPass, $"The second pass must not change the output under {DescribeLineEnding(endOfLine)} line endings.");
        }
    }

    /// <summary>
    /// Formats the one declaration in the given text that owns constraint clauses in the layout-only mode, with the code in
    /// front of its first clause and the code behind its last clause as parts
    /// </summary>
    /// <param name="text">Document text</param>
    /// <param name="keepsLineBreaksInParts">Whether the parts keep every line break inside them</param>
    /// <returns>The document's text after formatting</returns>
    private async Task<string> FormatConstrainedDeclaration(string text, bool keepsLineBreaksInParts)
    {
        using (var workspace = new AdhocWorkspace())
        {
            var project = workspace.AddProject("TestProject", LanguageNames.CSharp);
            var document = project.AddDocument("Test.cs", SourceText.From(text));
            var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);

            if (root == null)
            {
                Assert.Fail("Expected a syntax root.");
            }

            var target = root.DescendantNodes()
                             .Single(node => GetConstraintClauses(node).Count > 0);
            var clauses = GetConstraintClauses(target);
            var parts = new List<TextSpan>
                        {
                            TextSpan.FromBounds(target.SpanStart, clauses[0].GetFirstToken().GetPreviousToken().Span.End),
                            TextSpan.FromBounds(clauses[^1].GetLastToken().GetNextToken().SpanStart, target.Span.End)
                        };
            var result = await ReihitsuFormatter.FormatNodeInDocumentAsync(document,
                                                                           target,
                                                                           parts,
                                                                           keepsLinesAboveParts: false,
                                                                           keepsLineBreaksInParts: keepsLineBreaksInParts,
                                                                           TestContext.CancellationToken);

            return (await result.Output.GetTextAsync(TestContext.CancellationToken)).ToString();
        }
    }

    /// <summary>
    /// Formats the parameter list of the method <c>M</c> in the given text in the layout-only mode, with its parameters as parts
    /// that keep every line break inside them
    /// </summary>
    /// <param name="text">Document text</param>
    /// <returns>The document's text after formatting</returns>
    private async Task<string> FormatParameterListOfM(string text)
    {
        using (var workspace = new AdhocWorkspace())
        {
            var project = workspace.AddProject("TestProject", LanguageNames.CSharp);
            var document = project.AddDocument("Test.cs", SourceText.From(text));
            var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);

            if (root == null)
            {
                Assert.Fail("Expected a syntax root.");
            }

            var target = root.DescendantNodes()
                             .OfType<MethodDeclarationSyntax>()
                             .Single(method => method.Identifier.ValueText == "M")
                             .ParameterList;
            var parts = target.Parameters.Select(parameter => parameter.Span).ToList();
            var result = await ReihitsuFormatter.FormatNodeInDocumentAsync(document,
                                                                           target,
                                                                           parts,
                                                                           keepsLinesAboveParts: false,
                                                                           keepsLineBreaksInParts: true,
                                                                           TestContext.CancellationToken);

            return (await result.Output.GetTextAsync(TestContext.CancellationToken)).ToString();
        }
    }

    #endregion // Methods
}