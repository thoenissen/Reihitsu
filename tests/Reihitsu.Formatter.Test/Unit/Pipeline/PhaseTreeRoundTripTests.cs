using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Data;
using Reihitsu.Formatter.Test.Helpers;
using Reihitsu.Formatter.Utilities;

namespace Reihitsu.Formatter.Test.Unit.Pipeline;

/// <summary>
/// Tests that every phase returns a tree whose text, parsed again with the parse options of the tree the formatter was
/// given, is that tree (FMT-PIPE-021)
/// </summary>
[TestClass]
public class PhaseTreeRoundTripTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// The first example of FMT-PIPE-021: an expression-bodied method and an unbraced <c>if</c>/<c>else</c>, whose <c>if</c>
    /// body carries a trailing single-line comment
    /// </summary>
    private const string ConvertedAndBracedClass = """
                                                   class C
                                                   {
                                                       int Get() => 42;

                                                       void M(bool a)
                                                       {
                                                           if (a)
                                                               Foo(); // trailing
                                                           else
                                                               Bar();
                                                       }
                                                   }
                                                   """;

    /// <summary>
    /// The token-value example of FMT-PIPE-021: an interpolated raw string literal whose content lines, hole line, and closing
    /// line start in column 0
    /// </summary>
    private const string ColumnZeroInterpolatedLiteral = """"
                                                         class C
                                                         {
                                                             void M()
                                                             {
                                                                 var s = $"""
                                                         a {Call(1,
                                                         2)} b
                                                         """;
                                                             }
                                                         }
                                                         """";

    #endregion // Constants

    #region Tests

    /// <summary>
    /// Verifies that the output of every phase for the first example of FMT-PIPE-021 parses back to the phase's tree
    /// </summary>
    [TestMethod]
    [Requirement("FMT-PIPE-021")]
    public void EveryPhaseOfTheConvertedAndBracedClassParsesBackToItsTree()
    {
        foreach (var endOfLine in _lineEndings)
        {
            AssertEveryPhaseParsesBack(NormalizeLineEndings(ConvertedAndBracedClass, endOfLine), endOfLine, CSharpParseOptions.Default);
        }
    }

    /// <summary>
    /// Verifies that the structural-transform phase's output reads <c>int Get() {return 42;}</c>, with <c>return</c> and
    /// <c>42</c> as two tokens, as the first example of FMT-PIPE-021 states, and with the space behind the parameter list
    /// kept, because only the cleanup phase removes whitespace in front of a line break (FMT-CLEAN-010)
    /// </summary>
    [TestMethod]
    [Requirement("FMT-PIPE-021")]
    public void StructuralTransformPhaseOutputReadsTheCreatedReturnAndTheLiteralAsTwoTokens()
    {
        foreach (var endOfLine in _lineEndings)
        {
            var output = ObservedPipeline.GetPhaseOutput(NormalizeLineEndings(ConvertedAndBracedClass, endOfLine),
                                                         endOfLine,
                                                         "StructuralTransformPhase");
            var text = output.ToFullString();

            Assert.Contains("    int Get() {return 42;}" + endOfLine, text, $"Under {DescribeLineEnding(endOfLine)} line endings.");
            Assert.DoesNotContain("return42", text, $"Under {DescribeLineEnding(endOfLine)} line endings.");
        }
    }

    /// <summary>
    /// Verifies that in the structural-transform phase's output of the first example of FMT-PIPE-021 a line break stands
    /// between <c>// trailing</c> and the inserted <c>}</c>, so the brace is not part of the comment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-PIPE-021")]
    public void StructuralTransformPhaseOutputPutsTheInsertedBraceOutsideTheTrailingComment()
    {
        foreach (var endOfLine in _lineEndings)
        {
            var output = ObservedPipeline.GetPhaseOutput(NormalizeLineEndings(ConvertedAndBracedClass, endOfLine),
                                                         endOfLine,
                                                         "StructuralTransformPhase");
            var text = output.ToFullString();

            Assert.DoesNotContain("// trailing}", text, $"Under {DescribeLineEnding(endOfLine)} line endings.");

            var reparsedBody = CSharpSyntaxTree.ParseText(text, cancellationToken: TestContext.CancellationToken)
                                               .GetRoot(TestContext.CancellationToken)
                                               .DescendantNodes()
                                               .OfType<IfStatementSyntax>()
                                               .Single()
                                               .Statement as BlockSyntax;

            Assert.IsNotNull(reparsedBody, $"The reparsed if body should be a block under {DescribeLineEnding(endOfLine)} line endings.");
            Assert.IsFalse(reparsedBody.CloseBraceToken.IsMissing,
                           $"The reparsed if body should have its closing brace under {DescribeLineEnding(endOfLine)} line endings.");
            Assert.Contains("// trailing",
                            reparsedBody.Statements.Single().GetTrailingTrivia().ToFullString(),
                            $"The comment should trail the braced statement under {DescribeLineEnding(endOfLine)} line endings.");
        }
    }

    /// <summary>
    /// Verifies that a phase output in which the parser gives a line break and whitespace to the other of the two tokens
    /// around them is the same tree: the line-break phase writes the line break in front of the <c>{</c> it moves, behind
    /// the space that ends <c>if (a) </c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-PIPE-021")]
    public void LineBreakWrittenInFrontOfTheMovedBraceLeavesTheSameTree()
    {
        const string input = """
                             class C
                             {
                                 void M(bool a)
                                 {
                                     if (a) {
                                         M(a);
                                     }
                                 }
                             }
                             """;

        foreach (var endOfLine in _lineEndings)
        {
            AssertEveryPhaseParsesBack(NormalizeLineEndings(input, endOfLine), endOfLine, CSharpParseOptions.Default);

            var root = CSharpSyntaxTree.ParseText(NormalizeLineEndings(input, endOfLine), cancellationToken: TestContext.CancellationToken)
                                       .GetRoot(TestContext.CancellationToken);
            var openBrace = root.DescendantNodes().OfType<IfStatementSyntax>().Single().Statement.GetFirstToken();
            var closeParenthesis = openBrace.GetPreviousToken();
            var moved = root.ReplaceTokens([closeParenthesis, openBrace],
                                           (original, _) => original == openBrace
                                                                ? original.WithLeadingTrivia(SyntaxFactory.EndOfLine(endOfLine),
                                                                                             SyntaxFactory.Whitespace("        "))
                                                                : original);

            Assert.IsNull(PhaseTreeRoundTrip.FindDifference(moved, CSharpParseOptions.Default),
                          $"Under {DescribeLineEnding(endOfLine)} line endings.");
        }
    }

    /// <summary>
    /// Verifies that a tree in which <c>// leading</c> stands behind an opening brace on the brace's line, as leading trivia
    /// of the statement after it, is not the tree its text parses back to, in which the comment trails the brace
    /// </summary>
    [TestMethod]
    [Requirement("FMT-PIPE-021")]
    public void LeadingCommentBehindABraceOnTheBracesLineIsNotTheSameTree()
    {
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     {
                                         M();
                                     }
                                 }
                             }
                             """;

        foreach (var endOfLine in _lineEndings)
        {
            var root = CSharpSyntaxTree.ParseText(NormalizeLineEndings(input, endOfLine), cancellationToken: TestContext.CancellationToken)
                                       .GetRoot(TestContext.CancellationToken);
            var innerBlock = root.DescendantNodes().OfType<BlockSyntax>().Last();
            var statementToken = innerBlock.Statements.Single().GetFirstToken();
            var changed = root.ReplaceTokens([innerBlock.OpenBraceToken, statementToken],
                                             (original, _) => original == innerBlock.OpenBraceToken
                                                                  ? original.WithTrailingTrivia()
                                                                  : original.WithLeadingTrivia(SyntaxFactory.Comment("// leading"),
                                                                                               SyntaxFactory.EndOfLine(endOfLine),
                                                                                               SyntaxFactory.Whitespace("            ")));

            var difference = PhaseTreeRoundTrip.FindDifference(changed, CSharpParseOptions.Default);

            Assert.IsNotNull(difference, $"Under {DescribeLineEnding(endOfLine)} line endings.");
            Assert.Contains("// leading", difference, $"Under {DescribeLineEnding(endOfLine)} line endings.");
        }
    }

    /// <summary>
    /// Verifies that the output of every phase is parsed again with the preprocessor symbols of the tree the formatter was
    /// given: with <c>DEBUG</c> defined, the converted method under <c>#if DEBUG</c> is code, and every phase's output parses
    /// back to its tree with that symbol, while the same text parsed without it reads the method as disabled text
    /// </summary>
    [TestMethod]
    [Requirement("FMT-PIPE-021")]
    public void PhaseOutputIsParsedAgainWithThePreprocessorSymbolsOfTheGivenTree()
    {
        const string input = """
                             class C
                             {
                             #if DEBUG
                                 int Get() => 42;
                             #endif
                             }
                             """;
        var parseOptions = CSharpParseOptions.Default.WithPreprocessorSymbols("DEBUG");

        foreach (var endOfLine in _lineEndings)
        {
            var normalizedInput = NormalizeLineEndings(input, endOfLine);

            AssertEveryPhaseParsesBack(normalizedInput, endOfLine, parseOptions);

            var output = ObservedPipeline.GetPhaseOutput(normalizedInput, endOfLine, "StructuralTransformPhase", parseOptions);

            Assert.IsNotNull(PhaseTreeRoundTrip.FindDifference(output, CSharpParseOptions.Default),
                             $"Without DEBUG the method should read back as disabled text under {DescribeLineEnding(endOfLine)} line endings.");
        }
    }

    /// <summary>
    /// Verifies that every phase's output parses back to its tree for a <c>Preview</c> tree, whose language version the
    /// formatter clamps for its own decisions but the reparse keeps
    /// </summary>
    [TestMethod]
    [Requirement("FMT-PIPE-021")]
    public void PhaseOutputOfAPreviewTreeIsParsedAgainWithThePreviewLanguageVersion()
    {
        const string input = """
                             class C
                             {
                                 int Get() => 42;
                             }
                             """;
        var parseOptions = CSharpParseOptions.Default.WithLanguageVersion(LanguageVersion.Preview);

        foreach (var endOfLine in _lineEndings)
        {
            AssertEveryPhaseParsesBack(NormalizeLineEndings(input, endOfLine), endOfLine, parseOptions);
        }
    }

    /// <summary>
    /// Verifies the token-value example of FMT-PIPE-021: after the indentation phase moves the lines of an interpolated raw
    /// string literal whose lines start in column 0, the text token in front of the hole still stands for <c>a </c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-PIPE-021")]
    public void MovedInterpolatedTextTokenStillStandsForItsContent()
    {
        foreach (var endOfLine in _lineEndings)
        {
            var output = ObservedPipeline.GetPhaseOutput(NormalizeLineEndings(ColumnZeroInterpolatedLiteral, endOfLine),
                                                         endOfLine,
                                                         "IndentationPhase");
            var textToken = output.DescendantNodes()
                                  .OfType<InterpolatedStringExpressionSyntax>()
                                  .Single()
                                  .Contents
                                  .OfType<InterpolatedStringTextSyntax>()
                                  .First()
                                  .TextToken;
            var description = $"Under {DescribeLineEnding(endOfLine)} line endings:{Environment.NewLine}{output.ToFullString()}";

            Assert.AreNotEqual("a ", textToken.Text, $"The literal should have moved. {description}");
            Assert.AreEqual("a ", textToken.ValueText, description);
            Assert.IsNull(PhaseTreeRoundTrip.FindDifference(output, CSharpParseOptions.Default), description);
        }
    }

    /// <summary>
    /// Verifies the final output of the token-value example of FMT-PIPE-021, with every phase's tree, token values included,
    /// parsing back to itself
    /// </summary>
    [TestMethod]
    [Requirement("FMT-PIPE-021")]
    public void ColumnZeroInterpolatedLiteralMovesUnderItsOpeningQuotes()
    {
        const string expected = """"
                                class C
                                {
                                    void M()
                                    {
                                        var s = $"""
                                                 a {Call(1,
                                                         2)} b
                                                 """;
                                    }
                                }
                                """";

        AssertRuleResult(ColumnZeroInterpolatedLiteral, expected);
    }

    /// <summary>
    /// Verifies that every phase's tree keeps the values of the tokens of a moved interpolated raw string literal with an
    /// indented closing line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-PIPE-021")]
    public void MovedInterpolatedLiteralWithIndentedClosingLineKeepsItsTokenValues()
    {
        const string input = """"
                             class C
                             {
                                 void M()
                                 {
                                     var s = $"""
                                         a {Call(1,
                                         2)} b
                                         c
                                         """;
                                 }
                             }
                             """";

        AssertEveryLineEndingParsesBack(input);
    }

    /// <summary>
    /// Verifies that every phase's tree keeps the values of the tokens of an interpolated raw string literal with two dollar
    /// signs and two holes, whose lines start in column 0
    /// </summary>
    [TestMethod]
    [Requirement("FMT-PIPE-021")]
    public void MovedDoubleDollarInterpolatedLiteralAtColumnZeroKeepsItsTokenValues()
    {
        const string input = """"
                             class C
                             {
                                 void M(int x, int y)
                                 {
                                     var s = $$"""
                             {a} {{x}}
                             b {{y}} c
                             """;
                                 }
                             }
                             """";

        AssertEveryLineEndingParsesBack(input);
    }

    /// <summary>
    /// Verifies that every phase's tree keeps the value of a plain multi-line raw string literal whose lines start in column 0
    /// </summary>
    [TestMethod]
    [Requirement("FMT-PIPE-021")]
    public void MovedPlainRawLiteralAtColumnZeroKeepsItsValue()
    {
        const string input = """"
                             class C
                             {
                                 void M()
                                 {
                                     var s = """
                             a
                               b
                             """;
                                 }
                             }
                             """";

        AssertEveryLineEndingParsesBack(input);
    }

    /// <summary>
    /// Verifies that every phase's tree keeps the value of a UTF-8 multi-line raw string literal whose lines start in column 0
    /// </summary>
    [TestMethod]
    [Requirement("FMT-PIPE-021")]
    public void MovedUtf8RawLiteralAtColumnZeroKeepsItsValue()
    {
        const string input = """"
                             class C
                             {
                                 void M()
                                 {
                                     var s = """
                             a
                             """u8;
                                 }
                             }
                             """";

        AssertEveryLineEndingParsesBack(input);
    }

    /// <summary>
    /// Verifies that every phase's tree keeps the values of the tokens of an interpolated raw string literal that the
    /// indentation phase moves to the left
    /// </summary>
    [TestMethod]
    [Requirement("FMT-PIPE-021")]
    public void InterpolatedLiteralMovedToTheLeftKeepsItsTokenValues()
    {
        const string input = """"
                             class C
                             {
                                 void M()
                                 {
                                     var s = $"""
                                                         a {Call(1,
                                                         2)} b
                                                         """;
                                 }
                             }
                             """";

        AssertEveryLineEndingParsesBack(input);
    }

    /// <summary>
    /// Verifies the exception of FMT-PIPE-021: two <c>///</c> comments that only a removed blank line kept apart in the source may
    /// stay two, behind a brace and on lines of their own, while without the source the same tree is not the one its text gives
    /// </summary>
    /// <param name="line">The line of the source that ends with the first comment</param>
    [TestMethod]
    [Requirement("FMT-PIPE-021")]
    [DataRow("    { /// x")]
    [DataRow("    {\n        /// x")]
    public void TwoCommentsThatLoseTheBlankLineBetweenThemMayStayTwo(string line)
    {
        foreach (var endOfLine in _lineEndings)
        {
            var source = ParseRoot($"class C\n{{\n    void M()\n{line}\n\n        /// y\n        M();\n    }}\n}}", endOfLine);
            var changed = RemoveLineBreakTrivia(source, "M();");

            Assert.IsNull(PhaseTreeRoundTrip.FindDifference(changed, CSharpParseOptions.Default, source), DescribeLineEnding(endOfLine));
            Assert.IsNotNull(PhaseTreeRoundTrip.FindDifference(changed, CSharpParseOptions.Default), DescribeLineEnding(endOfLine));
        }
    }

    /// <summary>
    /// Verifies the exception of FMT-PIPE-021 for the reorder of using directives: behind the opening brace of a namespace, the
    /// comment that leads the new first directive may stay a comment of its own below the one behind the brace
    /// </summary>
    [TestMethod]
    [Requirement("FMT-PIPE-021")]
    [Requirement("FMT-USING-010")]
    public void CommentTheReorderPutsBelowTheOneBehindABraceMayStayOnItsOwn()
    {
        foreach (var endOfLine in _lineEndings)
        {
            var source = ParseRoot("namespace N\n{ /// t\n    using B;\n    /// v\n    using A;\n}", endOfLine);
            var changed = ParseRoot("namespace N\n{ /// t\n\n    /// v\n    using A;\n    using B;\n}", endOfLine);

            Assert.IsNull(PhaseTreeRoundTrip.FindDifference(RemoveLineBreakTrivia(changed, "using A;"), CSharpParseOptions.Default, source),
                          DescribeLineEnding(endOfLine));
        }
    }

    /// <summary>
    /// Verifies the exception of FMT-PIPE-021 for two <c>///</c> comments of different gaps of the source: they may stay two when a
    /// phase removed the blank line below the first one or the token between them, or when the reorder of using directives put them below
    /// each other and the first one stands behind a comment on its line, while without the source the same tree is not the
    /// one its text gives
    /// </summary>
    /// <param name="sourceText">The text the formatter was given</param>
    /// <param name="separatedText">The text of the phase's tree, with a blank line between the two comments, which the test removes</param>
    /// <param name="ownerText">The start of the code the two comments lead</param>
    [TestMethod]
    [Requirement("FMT-PIPE-021")]
    [DataRow("/// h\n\nusing B;\n/// v\nusing A;", "/// h\n\n/// v\nusing A;\nusing B;", "using A;", DisplayName = "Header with a blank line below it")]
    [DataRow("class C\n{\n} /// x\n;\n/// y\nclass D\n{\n}", "class C\n{\n} /// x\n\n/// y\nclass D\n{\n}", "class D", DisplayName = "Removed semicolon")]
    [DataRow("class C\n{\n} /// x\n;\n/// y\nclass D\n{\n};", "class C\n{\n} /// x\n\n/// y\nclass D\n{\n};", "class D", DisplayName = "Removed semicolon next to one that stays")]
    [DataRow("class C { } /// x\n;\n/// y\nstruct S\n{\n}", "class C; /// x\n\n/// y\nstruct S\n{\n}", "struct S", DisplayName = "Semicolon that replaces the braces")]
    [DataRow("namespace N\n{ /// x\n\n    /// h\n    using B;\n    /// v\n    using A;\n}", "namespace N\n{ /// x\n\n    /// h\n    /// v\n    using A;\n    using B;\n}", "using A;", DisplayName = "Joined comment below a blank line")]
    [DataRow("using B;\n/* l */ /// m\nusing C; /// t\nusing A;", "using A;\nusing B;\n/* l */ /// m\n\n/// t\nusing C;", "using C;", DisplayName = "Moved comment below the one behind a comment")]
    [DataRow("/** a */ /// b\nusing B;\n/// v\nusing A;", "/** a */ /// b\n\n/// v\nusing A;\nusing B;", "using A;", DisplayName = "Lead below a header behind a comment")]
    public void CommentsBetweenWhichAPhaseRemovedWhatTheSourceHadMayStayTwo(string sourceText, string separatedText, string ownerText)
    {
        foreach (var endOfLine in _lineEndings)
        {
            var source = ParseRoot(sourceText, endOfLine);
            var changed = RemoveLineBreakTrivia(ParseRoot(separatedText, endOfLine), ownerText);

            Assert.IsNull(PhaseTreeRoundTrip.FindDifference(changed, CSharpParseOptions.Default, source), DescribeLineEnding(endOfLine));
            Assert.IsNotNull(PhaseTreeRoundTrip.FindDifference(changed, CSharpParseOptions.Default), DescribeLineEnding(endOfLine));
        }
    }

    /// <summary>
    /// Verifies that the exception of FMT-PIPE-021 covers no other tree that holds two <c>///</c> comments above a using
    /// directive where its text holds one: comments the reorder puts in front of the same directive, and comments that were
    /// one in the source
    /// </summary>
    /// <param name="sourceText">The text the formatter was given</param>
    /// <param name="separatedText">The text of the phase's tree, with a blank line between the two comments, which the test removes</param>
    /// <param name="ownerText">The start of the code the two comments lead</param>
    [TestMethod]
    [Requirement("FMT-PIPE-021")]
    [Requirement("FMT-USING-010")]
    [DataRow("/// h\nusing B;\n/// v\nusing A;", "/// h\n\n/// v\nusing A;\nusing B;", "using A;", DisplayName = "Header and lead of the new first directive")]
    [DataRow("using B; /// h\n/// v\nusing A;", "using B; /// h\n\n/// v\nusing A;", "using A;", DisplayName = "One comment in the source")]
    [DataRow("using B; /// h\nusing C;\n/// v\nusing A;", "using B; /// h\n\n/// v\nusing A;\nusing C;", "using A;", DisplayName = "Behind a directive")]
    [DataRow("namespace N\n{ /// h\n    /// v\n    using A;\n}", "namespace N\n{ /// h\n\n    /// v\n    using A;\n}", "using A;", DisplayName = "One comment behind a brace in the source")]
    [DataRow("namespace N\n{\n    /// h\n    using B;\n    /// v\n    using A;\n}", "namespace N\n{\n    /// h\n\n    /// v\n    using A;\n    using B;\n}", "using A;", DisplayName = "Header below a brace")]
    [DataRow("/// h\nusing B;\n\n/// v\nusing A;", "/// h\n\n/// v\nusing A;\nusing B;", "using A;", DisplayName = "Header without a blank line above a lead with one")]
    [DataRow("/// h\nusing B;\n/// v\nusing A;\n\n/// h\n\nclass C\n{\n}", "/// h\n\n/// v\nusing A;\nusing B;\n\n/// h\n\nclass C\n{\n}", "using A;", DisplayName = "Header whose text stands above a blank line elsewhere")]
    [DataRow("using B; /* l */ /// h\nusing C;\n/// v\nusing A;", "using B; /* l */ /// h\n\n/// v\nusing A;\nusing C;", "using A;", DisplayName = "Behind a comment that trails a directive")]
    public void OtherAdjacentCommentsAboveAUsingDirectiveAreNotTheSameTree(string sourceText, string separatedText, string ownerText)
    {
        AssertAdjacentCommentsAreNotTheSameTree(sourceText, separatedText, ownerText);
    }

    /// <summary>
    /// Verifies that the exception of FMT-PIPE-021 does not cover a tree that holds two <c>///</c> comments where its text
    /// holds one when they stood in different gaps in front of code that is no using directive
    /// </summary>
    /// <param name="sourceText">The text the formatter was given</param>
    /// <param name="separatedText">The text of the phase's tree, with a blank line between the two comments, which the test removes</param>
    /// <param name="ownerText">The start of the code the two comments lead</param>
    [TestMethod]
    [Requirement("FMT-PIPE-021")]
    [DataRow("class C\n{ /// h\n    int b;\n    /// v\n    int a;\n}", "class C\n{ /// h\n\n    /// v\n    int a;\n    int b;\n}", "int a;", DisplayName = "Reordered members")]
    [DataRow("class C\n{ /// h\n\n    int b;\n    /// v\n    int a;\n}", "class C\n{ /// h\n\n    /// v\n    int a;\n    int b;\n}", "int a;", DisplayName = "Reordered members below a blank line")]
    [DataRow("class C\n{\n    class N\n    {\n    } /// h\n    ;\n    int b;\n    /// v\n    int a;\n}", "class C\n{\n    class N\n    {\n    } /// h\n\n    /// v\n    int a;\n    int b;\n}", "int a;", DisplayName = "Reordered members behind a removed semicolon")]
    public void AdjacentCommentsAboveAnotherMemberAreNotTheSameTree(string sourceText, string separatedText, string ownerText)
    {
        AssertAdjacentCommentsAreNotTheSameTree(sourceText, separatedText, ownerText);
    }

    /// <summary>
    /// Verifies that a tree with two <c>///</c> comments that may stay two is still compared in everything else: another comment that
    /// leads a token although its text trails the token in front is reported
    /// </summary>
    /// <param name="inserted">The text of the trivia inserted in front of the closing brace of the method's block</param>
    /// <param name="reported">The text the reported difference holds</param>
    [TestMethod]
    [Requirement("FMT-PIPE-021")]
    [DataRow("// on the line of the statement", "// on the line of the statement", DisplayName = "Comment on the wrong side")]
    [DataRow("/* a */", "/* a */", DisplayName = "Delimited comment on the wrong side")]
    public void OtherDifferenceNextToTwoCommentsThatMayStayTwoIsReported(string inserted, string reported)
    {
        foreach (var endOfLine in _lineEndings)
        {
            var source = ParseRoot("class C\n{\n    void M()\n    { /// x\n\n        /// y\n        M();\n    }\n}", endOfLine);
            var changed = RemoveLineBreakTrivia(source, "M();");
            var block = changed.DescendantNodes().OfType<BlockSyntax>().Single();
            var semicolon = block.Statements.Single().GetLastToken();

            changed = changed.ReplaceTokens([semicolon, block.CloseBraceToken],
                                            (original, _) => original == semicolon
                                                                 ? original.WithTrailingTrivia()
                                                                 : original.WithLeadingTrivia(SyntaxFactory.Comment(inserted),
                                                                                              SyntaxFactory.EndOfLine(endOfLine)));

            var difference = PhaseTreeRoundTrip.FindDifference(changed, CSharpParseOptions.Default, source);

            Assert.IsNotNull(difference, DescribeLineEnding(endOfLine));
            Assert.Contains(reported, difference, DescribeLineEnding(endOfLine));
        }
    }

    /// <summary>
    /// Verifies that of three <c>///</c> comments, two that may stay two do not excuse a third one that was no comment of the
    /// source
    /// </summary>
    [TestMethod]
    [Requirement("FMT-PIPE-021")]
    public void ThirdAdjacentCommentThatTheSourceDoesNotHoldIsReported()
    {
        foreach (var endOfLine in _lineEndings)
        {
            var source = ParseRoot("class C\n{\n    void M()\n    { /// x\n\n        /// y\n        M();\n    }\n}", endOfLine);
            var withThird = ParseRoot("class C\n{\n    void M()\n    { /// x\n\n        /// y\n\n        /// z\n        M();\n    }\n}", endOfLine);

            Assert.IsNotNull(PhaseTreeRoundTrip.FindDifference(RemoveLineBreakTrivia(withThird, "M();"), CSharpParseOptions.Default, source),
                             DescribeLineEnding(endOfLine));
            Assert.IsNull(PhaseTreeRoundTrip.FindDifference(RemoveLineBreakTrivia(withThird, "M();"), CSharpParseOptions.Default, withThird),
                          DescribeLineEnding(endOfLine));
        }
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Removes the blank lines from the leading trivia of the first token of a construct, so two <c>///</c> comments there stand
    /// directly below each other and stay two comments of the tree
    /// </summary>
    /// <param name="root">The root of the tree</param>
    /// <param name="ownerText">The start of the text of the construct</param>
    /// <returns>The root with the changed token</returns>
    private static SyntaxNode RemoveLineBreakTrivia(SyntaxNode root, string ownerText)
    {
        var token = root.DescendantNodes().First(node => node.ToString().StartsWith(ownerText, StringComparison.Ordinal)).GetFirstToken();

        Assert.IsGreaterThan(1,
                             token.LeadingTrivia.Count(trivia => trivia.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia)),
                             "The construct must have two comments in front of it.");

        return root.ReplaceToken(token,
                                 token.WithLeadingTrivia(token.LeadingTrivia.Where(trivia => trivia.IsKind(SyntaxKind.EndOfLineTrivia) == false)));
    }

    /// <summary>
    /// Parses a text with the given line ending
    /// </summary>
    /// <param name="text">The text with LF line endings</param>
    /// <param name="endOfLine">The line ending</param>
    /// <returns>The root of the tree</returns>
    private SyntaxNode ParseRoot(string text, string endOfLine)
    {
        return CSharpSyntaxTree.ParseText(NormalizeLineEndings(text, endOfLine), cancellationToken: TestContext.CancellationToken)
                               .GetRoot(TestContext.CancellationToken);
    }

    /// <summary>
    /// Asserts under LF and CRLF line endings that every phase's tree parses back to itself, token values included
    /// </summary>
    /// <param name="input">The input with LF line endings</param>
    private void AssertEveryLineEndingParsesBack(string input)
    {
        foreach (var endOfLine in _lineEndings)
        {
            AssertEveryPhaseParsesBack(NormalizeLineEndings(input, endOfLine), endOfLine, CSharpParseOptions.Default);
        }
    }

    /// <summary>
    /// Formats the input through the production pipeline and fails for every phase whose tree differs from the tree its
    /// text parses back to with the given parse options
    /// </summary>
    /// <param name="input">The input with the line ending already applied</param>
    /// <param name="endOfLine">The end-of-line sequence of the formatting context</param>
    /// <param name="parseOptions">The parse options of the tree the formatter is given</param>
    private void AssertEveryPhaseParsesBack(string input, string endOfLine, CSharpParseOptions parseOptions)
    {
        var tree = CSharpSyntaxTree.ParseText(input, parseOptions, cancellationToken: TestContext.CancellationToken);
        var context = new FormattingContext(endOfLine, languageVersion: LanguageVersionResolver.Resolve(tree.Options));
        var (_, failures) = PhaseTreeRoundTrip.ExecuteAndCompare(tree.GetRoot(TestContext.CancellationToken), context, parseOptions);

        Assert.IsEmpty(failures,
                       $"Under {DescribeLineEnding(endOfLine)} line endings:{Environment.NewLine}{string.Join(Environment.NewLine, failures)}");
    }

    /// <summary>
    /// Verifies that the round trip reports the leading trivia of the tree whose two comments lost the blank line between
    /// them, under LF and CRLF line endings
    /// </summary>
    /// <param name="sourceText">The text the formatter was given</param>
    /// <param name="separatedText">The text of the phase's tree, with a blank line between the two comments, which the method removes</param>
    /// <param name="ownerText">The start of the code the two comments lead</param>
    private void AssertAdjacentCommentsAreNotTheSameTree(string sourceText, string separatedText, string ownerText)
    {
        foreach (var endOfLine in _lineEndings)
        {
            var changed = RemoveLineBreakTrivia(ParseRoot(separatedText, endOfLine), ownerText);
            var difference = PhaseTreeRoundTrip.FindDifference(changed, CSharpParseOptions.Default, ParseRoot(sourceText, endOfLine));

            Assert.IsNotNull(difference, DescribeLineEnding(endOfLine));
            Assert.Contains("the leading trivia of", difference, DescribeLineEnding(endOfLine));
        }
    }

    #endregion // Methods
}