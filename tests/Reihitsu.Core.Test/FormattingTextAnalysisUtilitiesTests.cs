using System.Collections.Generic;
using System.Linq;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Reihitsu.Core.Test;

/// <summary>
/// Unit tests for <see cref="FormattingTextAnalysisUtilities"/>
/// </summary>
[TestClass]
public class FormattingTextAnalysisUtilitiesTests
{
    #region Properties

    /// <summary>
    /// Test context for the current test
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Tests

    /// <summary>
    /// Verifies that the lines of literals and of interpolated variants are non-formattable consistently
    /// </summary>
    [TestMethod]
    public void GetNonFormattableLineIndicesReturnsLinesForAllSupportedStringVariants()
    {
        var source = string.Join("\n",
                                 "internal class Sample",
                                 "{",
                                 "    private static void Test(int value)",
                                 "    {",
                                 "        var regular = \"regular\";",
                                 "        var utf8 = \"utf8\"u8;",
                                 "        var regularInterpolated = $\"regular {value}\";",
                                 "        var verbatim = @\"line 1",
                                 "                         line 2\";",
                                 "        var verbatimInterpolated = $@\"line {value}",
                                 "                                      line 2\";",
                                 "        var raw = \"\"\"",
                                 "                  raw line",
                                 "                  \"\"\";",
                                 "        var rawInterpolated = $$\"\"\"",
                                 "                               raw {{value}}",
                                 "                               \"\"\";",
                                 "        var singleLineRaw = \"\"\"single\"\"\";",
                                 "        var singleLineRawInterpolated = $\"\"\"value {value}\"\"\";",
                                 "    }",
                                 "}");
        var syntaxTree = CSharpSyntaxTree.ParseText(source, cancellationToken: TestContext.CancellationToken);
        var root = syntaxTree.GetRoot(TestContext.CancellationToken);
        var sourceText = syntaxTree.GetText(TestContext.CancellationToken);
        var expectedLineIndices = GetLineIndicesForVariables(sourceText,
                                                             root,
                                                             "regular",
                                                             "utf8",
                                                             "regularInterpolated",
                                                             "verbatim",
                                                             "verbatimInterpolated",
                                                             "raw",
                                                             "rawInterpolated",
                                                             "singleLineRaw",
                                                             "singleLineRawInterpolated");
        var actualLineIndices = FormattingTextAnalysisUtilities.GetNonFormattableLineIndices(root, sourceText);

        Assert.AreSequenceEqual(expectedLineIndices.ToArray(), actualLineIndices.ToArray(), SequenceOrder.InAnyOrder);
    }

    /// <summary>
    /// Verifies that every line of a multi-line verbatim UTF-8 string literal is non-formattable, including content
    /// lines that start with <c>///</c>, hold only whitespace, or are empty, while the lines around it are not
    /// </summary>
    /// <param name="endOfLine">Line ending used in the source</param>
    [TestMethod]
    [Requirement("SHARED-DIAG-003")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public void GetNonFormattableLineIndicesReturnsAllLinesOfMultiLineVerbatimUtf8Literal(string endOfLine)
    {
        var source = string.Join(endOfLine,
                                 "internal class Sample",
                                 "{",
                                 "    private static void Test()",
                                 "    {",
                                 "        System.ReadOnlySpan<byte> value = @\"first",
                                 "///no space",
                                 "    ",
                                 string.Empty,
                                 "last\"u8;",
                                 "        System.Console.WriteLine(value.Length);",
                                 "    }",
                                 "}");

        AssertNonFormattableLineIndices(source, SyntaxKind.Utf8StringLiteralToken, 4, 5, 6, 7, 8);
    }

    /// <summary>
    /// Verifies that every line of a multi-line raw UTF-8 string literal is non-formattable, including content
    /// lines that start with <c>///</c>, hold only whitespace, or are empty, while the lines around it are not
    /// </summary>
    /// <param name="endOfLine">Line ending used in the source</param>
    [TestMethod]
    [Requirement("SHARED-DIAG-003")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public void GetNonFormattableLineIndicesReturnsAllLinesOfMultiLineRawUtf8Literal(string endOfLine)
    {
        var source = string.Join(endOfLine,
                                 "internal class Sample",
                                 "{",
                                 "    private static void Test()",
                                 "    {",
                                 "        System.ReadOnlySpan<byte> value = \"\"\"",
                                 "            first",
                                 "            ///no space",
                                 "                ",
                                 string.Empty,
                                 "            last",
                                 "            \"\"\"u8;",
                                 "        System.Console.WriteLine(value.Length);",
                                 "    }",
                                 "}");

        AssertNonFormattableLineIndices(source, SyntaxKind.Utf8MultiLineRawStringLiteralToken, 4, 5, 6, 7, 8, 9, 10);
    }

    /// <summary>
    /// Verifies that the start of a trailing whitespace run is found and stops at the lower bound
    /// </summary>
    [TestMethod]
    public void GetLeadingWhitespaceRunStartReturnsRunStart()
    {
        var sourceText = SourceText.From("ab \t cd");

        Assert.AreEqual(2, FormattingTextAnalysisUtilities.GetLeadingWhitespaceRunStart(sourceText, 5, 0));
        Assert.AreEqual(2, FormattingTextAnalysisUtilities.GetLeadingWhitespaceRunStart(sourceText, 5, 2));
    }

    /// <summary>
    /// Verifies that the position is returned unchanged when no whitespace precedes it
    /// </summary>
    [TestMethod]
    public void GetLeadingWhitespaceRunStartReturnsPositionWhenNoWhitespace()
    {
        var sourceText = SourceText.From("abcd");

        Assert.AreEqual(2, FormattingTextAnalysisUtilities.GetLeadingWhitespaceRunStart(sourceText, 2, 0));
    }

    /// <summary>
    /// Verifies that a span containing only spaces and tabs is treated as whitespace-only
    /// </summary>
    [TestMethod]
    public void IsWhitespaceOnlyReturnsTrueForSpacesAndTabs()
    {
        var sourceText = SourceText.From("a \t b");

        Assert.IsTrue(FormattingTextAnalysisUtilities.IsWhitespaceOnly(sourceText, TextSpan.FromBounds(1, 4)));
    }

    /// <summary>
    /// Verifies that an empty span is treated as whitespace-only, matching the unconditional deletion of an
    /// empty reported span
    /// </summary>
    [TestMethod]
    public void IsWhitespaceOnlyReturnsTrueForEmptySpan()
    {
        var sourceText = SourceText.From("abcd");

        Assert.IsTrue(FormattingTextAnalysisUtilities.IsWhitespaceOnly(sourceText, new TextSpan(2, 0)));
    }

    /// <summary>
    /// Verifies that a span containing a non-whitespace character is not whitespace-only
    /// </summary>
    [TestMethod]
    public void IsWhitespaceOnlyReturnsFalseWhenSpanContainsNonWhitespace()
    {
        var sourceText = SourceText.From("a b");

        Assert.IsFalse(FormattingTextAnalysisUtilities.IsWhitespaceOnly(sourceText, TextSpan.FromBounds(0, 3)));
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Gets the line indices occupied by the initializer spans of the specified variables
    /// </summary>
    /// <param name="sourceText">Source text</param>
    /// <param name="root">Syntax root</param>
    /// <param name="variableNames">Variable names</param>
    /// <returns>The occupied line indices</returns>
    private static HashSet<int> GetLineIndicesForVariables(SourceText sourceText, SyntaxNode root, params string[] variableNames)
    {
        var variableNamesSet = new HashSet<string>(variableNames);
        var lineIndices = new HashSet<int>();

        foreach (var variable in root.DescendantNodes().OfType<VariableDeclaratorSyntax>())
        {
            if (variableNamesSet.Contains(variable.Identifier.ValueText) == false)
            {
                continue;
            }

            Assert.IsNotNull(variable.Initializer);

            foreach (var lineIndex in GetIntersectingLineIndices(sourceText, variable.Initializer.Value.FullSpan))
            {
                lineIndices.Add(lineIndex);
            }
        }

        return lineIndices;
    }

    /// <summary>
    /// Gets the line indices touched by the specified span
    /// </summary>
    /// <param name="sourceText">Source text</param>
    /// <param name="span">Span to map</param>
    /// <returns>The touched line indices</returns>
    private static IEnumerable<int> GetIntersectingLineIndices(SourceText sourceText, TextSpan span)
    {
        var startLineIndex = sourceText.Lines.GetLineFromPosition(span.Start).LineNumber;
        var endPosition = span.Length == 0 ? span.End : span.End - 1;
        var endLineIndex = sourceText.Lines.GetLineFromPosition(endPosition).LineNumber;

        return Enumerable.Range(startLineIndex, endLineIndex - startLineIndex + 1);
    }

    /// <summary>
    /// Asserts that the source holds exactly one UTF-8 string literal with the expected token kind and that the
    /// non-formattable line indices are exactly the expected ones
    /// </summary>
    /// <param name="source">Source code</param>
    /// <param name="expectedTokenKind">Expected kind of the literal's token</param>
    /// <param name="expectedLineIndices">Expected non-formattable line indices</param>
    private void AssertNonFormattableLineIndices(string source, SyntaxKind expectedTokenKind, params int[] expectedLineIndices)
    {
        var syntaxTree = CSharpSyntaxTree.ParseText(source, cancellationToken: TestContext.CancellationToken);
        var root = syntaxTree.GetRoot(TestContext.CancellationToken);
        var sourceText = syntaxTree.GetText(TestContext.CancellationToken);

        Assert.IsEmpty(syntaxTree.GetDiagnostics(TestContext.CancellationToken));

        var literal = root.DescendantNodes()
                          .OfType<LiteralExpressionSyntax>()
                          .Single();

        Assert.AreEqual(SyntaxKind.Utf8StringLiteralExpression, literal.Kind());
        Assert.AreEqual(expectedTokenKind, literal.Token.Kind());

        var actualLineIndices = FormattingTextAnalysisUtilities.GetNonFormattableLineIndices(root, sourceText);

        Assert.AreSequenceEqual(expectedLineIndices, actualLineIndices.ToArray(), SequenceOrder.InAnyOrder);
    }

    #endregion // Methods
}