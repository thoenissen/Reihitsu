using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Unit.Precheck;

/// <summary>
/// Tests for the unsupported shape of text the parser skips (FMT-UNSUP-027): the places in which it can stand, what stands next to it, text
/// that only looks like it, and every entry point with inputs that hold the text or stand next to it, each under LF and CRLF line endings
/// </summary>
[TestClass]
public class UnsupportedSkippedTextTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// The specification example with the text between two statements
    /// </summary>
    private const string TextBetweenStatements = """
                                                 class C
                                                 {
                                                     int M(int a)
                                                     {
                                                         a++;
                                                 #pragma foo
                                                         )
                                                         return a;
                                                     }
                                                 }
                                                 """;

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Verifies the specification examples: behind a using directive, between two statements, between two enum members, in front of the first token,
    /// and in front of the end of the file, the text refuses the input, and its line and column are reported
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="line">The zero-based line of the text</param>
    /// <param name="character">The zero-based character of the text</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-027")]
    [Requirement("FMT-UNSUP-001")]
    [DataRow("using System;\n#pragma foo\n)\nclass C;", 2, 0, DisplayName = "Behind a using directive")]
    [DataRow("enum E\n{\n    A,\n#pragma foo\n    )\n    // c\n    B\n}", 4, 4, DisplayName = "Between two enum members")]
    [DataRow("#pragma foo\n)\nusing System;", 1, 0, DisplayName = "In front of the first token")]
    [DataRow("using System.Text;\nusing System;\n#pragma foo\n) /// d", 3, 0, DisplayName = "In front of the end of the file")]
    public void SpecExampleSkippedTextIsUnsupported(string input, int line, int character)
    {
        AssertUnsupportedFor(SkippedTextReason, input, ")");
        AssertStartsAt(input, line, character);
    }

    /// <summary>
    /// Verifies the specification example of the other side: a token behind a directive on its line, in disabled text, or in a comment, and a
    /// malformed reference in a documentation comment do not refuse the input, which is formatted
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-027")]
    public void SpecExampleTextOfADirectiveACommentOrADisabledBranchIsSupported()
    {
        const string input = """
                             class A;
                             #pragma foo )
                             class B;
                             #if NEVER
                             )
                             #endif
                             // )
                             class D;
                             /// <summary>
                             /// <see cref="A B"/>
                             /// </summary>
                             class E;
                             """;
        const string expected = """
                                class A;

                                #pragma foo )
                                class B;

                                #if NEVER
                                )
                                #endif

                                // )
                                class D;

                                /// <summary>
                                /// <see cref="A B"/>
                                /// </summary>
                                class E;
                                """;

        AssertSupported(input);
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the text refuses the input whatever construct at the level of the file or of a namespace the token belongs to that owns it
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="occurrence">The zero-based occurrence of the closing parenthesis that is the skipped text</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-027")]
    [DataRow("[assembly: System.CLSCompliant(true)]\n#pragma foo\n)\nclass C;", 1, DisplayName = "File attribute list")]
    [DataRow("extern alias X;\n#pragma foo\n)\nusing System;", 0, DisplayName = "Extern alias directive")]
    [DataRow("namespace N;\n#pragma foo\n)\nclass C;", 0, DisplayName = "Head of a file-scoped namespace")]
    [DataRow("namespace N\n{\n#pragma foo\n)\n    class C;\n}", 0, DisplayName = "Opening brace")]
    [DataRow("class A\n{\n}\n#pragma foo\n)\nclass C;", 0, DisplayName = "Closing brace of a type")]
    [DataRow("System.Console.WriteLine();\n#pragma foo\n)\nclass C;", 1, DisplayName = "Top-level statement")]
    public void EveryTokenOutsideATypeBodyCanOwnTheText(string input, int occurrence)
    {
        AssertUnsupportedFor(SkippedTextReason, input, ")", occurrence);
    }

    /// <summary>
    /// Verifies that the text refuses the input whatever construct inside a type body the token belongs to that owns it: a statement, an accessor, or
    /// an expression
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="occurrence">The zero-based occurrence of the closing parenthesis that is the skipped text</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-027")]
    [DataRow("class C\n{\n    void M(int x)\n    {\n        switch (x)\n        {\n            case 1:\n                break;\n#pragma foo\n)\n            case 2:\n                break;\n        }\n    }\n}", 2, DisplayName = "Switch section")]
    [DataRow("class C\n{\n    void M(int x)\n    {\n        switch (x)\n        {\n            case 1:\n#pragma foo\n)\n                M(2);\n                break;\n        }\n    }\n}", 2, DisplayName = "Switch label")]
    [DataRow("class C\n{\n    void M(int x)\n    {\n        if (x > 1)\n            x++;\n#pragma foo\n)\n    }\n}", 2, DisplayName = "Body without braces")]
    [DataRow("class C\n{\n    int P\n    {\n        get;\n#pragma foo\n)\n        set;\n    }\n}", 0, DisplayName = "Accessor")]
    [DataRow("class C\n{\n    int[] M() => [1,\n#pragma foo\n)\n                  2];\n}", 1, DisplayName = "Comma inside an expression")]
    public void EveryTokenInsideATypeBodyCanOwnTheText(string input, int occurrence)
    {
        AssertUnsupportedFor(SkippedTextReason, input, ")", occurrence);
    }

    /// <summary>
    /// Verifies that what stands next to the text neither keeps the input from being refused nor belongs to the location: code, a comment, or a
    /// documentation comment on its line, a comment above it, another directive, and a conditional group around it
    /// </summary>
    /// <param name="input">The source text</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-027")]
    [DataRow("using System;\n#pragma foo\n) class C{int _a;}", DisplayName = "Code behind the text")]
    [DataRow("using System;\n#pragma foo\n) // note\nclass C;", DisplayName = "Comment behind the text")]
    [DataRow("using System;\n#pragma foo\n/* note */ )\nclass C;", DisplayName = "Comment in front of the text")]
    [DataRow("using System;\n// c\n#pragma foo\n)\nclass C;", DisplayName = "Comment above the directive")]
    [DataRow("using System;\n#pragma foo\n/// d\n) class C;", DisplayName = "Triple-slash comment above the text")]
    [DataRow("using System;\n#pragma foo\n/** d */ ) class C;", DisplayName = "Delimited documentation comment in front of the text")]
    [DataRow("using System;\n#pragma foo\n) /** d */ class C;", DisplayName = "Delimited documentation comment behind the text")]
    [DataRow("using System;\n#warning W\n)\nclass C;", DisplayName = "Warning directive")]
    [DataRow("using System.Text;\n#if !NEVER\n#pragma foo\n)\nusing System;\n#endif\n\nclass C;", DisplayName = "Conditional group in a using block out of order")]
    public void WhatStandsNextToTheTextDoesNotMatter(string input)
    {
        AssertUnsupportedFor(SkippedTextReason, input, ")");
    }

    /// <summary>
    /// Verifies that the first of several skipped tokens is reported, whichever token it is
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="reported">The skipped token that is reported</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-027")]
    [DataRow("using System;\n#pragma foo\n)\n#pragma foo\n]\nclass C;", ")", DisplayName = "Behind the same token")]
    [DataRow("using System;\n#pragma foo\n]\nclass C;\n#pragma foo\n)", "]", DisplayName = "Behind two tokens")]
    public void FirstSkippedTokenIsReported(string input, string reported)
    {
        AssertUnsupportedFor(SkippedTextReason, input, reported);
    }

    /// <summary>
    /// Verifies that only text the parser skips outside a documentation comment is reported where a comment with a malformed reference and a
    /// directive with unknown words stand in front of it
    /// </summary>
    /// <param name="comment">The documentation comment</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-027")]
    [DataRow("/// <see cref=\"A B\"/>", DisplayName = "Triple-slash comment")]
    [DataRow("/** <see cref=\"A B\"/> */", DisplayName = "Delimited documentation comment")]
    public void TextBehindAMalformedReferenceAndADirectiveWithUnknownWordsIsReported(string comment)
    {
        AssertUnsupportedFor(SkippedTextReason, $"class A;\n{comment}\n#pragma foo )\n]\nclass C;", "]");
    }

    /// <summary>
    /// Verifies that a malformed reference in a documentation comment of either form does not refuse the input, also in the documentation mode in
    /// which the compiler gives a warning about it
    /// </summary>
    /// <param name="comment">The documentation comment</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-027")]
    [DataRow("/// <see cref=\"A B\"/>", DisplayName = "Triple-slash comment")]
    [DataRow("/** <see cref=\"A B\"/> */", DisplayName = "Delimited documentation comment")]
    public void MalformedReferenceIsSupportedInEveryDocumentationMode(string comment)
    {
        foreach (var mode in new[] { DocumentationMode.Parse, DocumentationMode.Diagnose })
        {
            AssertSupported($"class A;\n\n{comment}\nclass C;", CSharpParseOptions.Default.WithDocumentationMode(mode));
        }
    }

    /// <summary>
    /// Verifies that the text decides without a directive next to it, too: in the documentation mode in which the warning about a malformed
    /// reference takes the place of the error about the text, the input is refused, and in the other mode the error leaves it untouched
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-027")]
    [Requirement("FMT-UNSUP-002")]
    public void TextWithoutADirectiveIsUnsupportedWhereTheCompilerReportsNoError()
    {
        const string input = "using System;\n/// <see cref=\"A B\"/>\n)\nclass C{int _a;}";

        AssertUnsupportedFor(SkippedTextReason,
                             input,
                             ")",
                             parseOptions: CSharpParseOptions.Default.WithDocumentationMode(DocumentationMode.Diagnose));
        AssertUntouchedForASyntaxError(input);
    }

    /// <summary>
    /// Verifies that the text in a conditional branch counts in a build that compiles the branch and does not in one that excludes it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-027")]
    public void TextInAConditionalBranchCountsOnlyWhereTheBranchIsCompiled()
    {
        const string input = "class A;\n\n#if X\n#pragma foo\n)\n#endif\n\nclass B;";

        AssertUnsupportedFor(SkippedTextReason, input, ")", parseOptions: CSharpParseOptions.Default.WithPreprocessorSymbols("X"));
        AssertSupported(input);
    }

    /// <summary>
    /// Verifies the specification example with a syntax error: the whole document is returned unchanged and not reported as unsupported, while a node
    /// that holds the text is refused, and the query gives the same answer for it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-027")]
    [Requirement("FMT-UNSUP-002")]
    [Requirement("FMT-UNSUP-007")]
    public void SpecExampleSyntaxErrorLeavesTheDocumentUnreportedAndTheNodeRefused()
    {
        const string input = "using System;\n)\nclass C;";

        AssertUntouchedForASyntaxError(input);

        foreach (var endOfLine in _lineEndings)
        {
            var text = NormalizeLineEndings(input, endOfLine);
            var root = CSharpSyntaxTree.ParseText(text, cancellationToken: TestContext.CancellationToken)
                                       .GetCompilationUnitRoot(TestContext.CancellationToken);
            var result = ReihitsuFormatter.FormatNode(root, cancellationToken: TestContext.CancellationToken);

            Assert.AreEqual(text, result.Output.ToFullString());
            AssertReportsText(result.Unsupported, text, 0, endOfLine);
            AssertReportsText(ReihitsuFormatter.FindUnsupportedSyntax(root), text, 0, endOfLine);
            Assert.IsNull(ReihitsuFormatter.FindUnsupportedSyntax(root.Members[0]));
        }
    }

    /// <summary>
    /// Verifies that of this shape and another one, the shape that starts first in the text is reported, whichever it is
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-027")]
    [Requirement("FMT-UNSUP-001")]
    public void ShapeThatStartsFirstInTheTextIsReported()
    {
        AssertUnsupportedFor(SkippedTextReason, "using System;\n#pragma foo\n)\nclass C\n{\n    int /* c */ _a;\n}", ")");
        AssertUnsupported("class C\n{\n    int /* c */ _a;\n}\n#pragma foo\n)", "/* c */");
    }

    /// <summary>
    /// Verifies that the formatter writes no text the parser skips next to a directive with unknown words: the output of an input the phases lay
    /// out around such a directive is not refused when it is formatted again
    /// </summary>
    /// <param name="input">The source text</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-005")]
    [DataRow("#pragma foo )\nusing System.Text; using System;\nclass C;", DisplayName = "In front of a using block out of order")]
    [DataRow("class C{void M(){if(true)M();\n#pragma foo )\nM();}}", DisplayName = "Between statements that get braces and lines of their own")]
    [DataRow("class A{};\n#pragma foo )\nclass B{int _a;}", DisplayName = "Behind a type that loses its semicolon")]
    public void OutputNextToADirectiveWithUnknownWordsIsNotUnsupported(string input)
    {
        AssertSupported(input);
    }

    /// <summary>
    /// Verifies the specification example between two statements: every entry point that formats a whole input returns an input with the text unchanged
    /// and reports the reason and the text, and the query gives the same answer
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-UNSUP-027")]
    [Requirement("FMT-UNSUP-002")]
    [Requirement("FMT-UNSUP-007")]
    public async Task SpecExampleEveryEntryPointRefusesTheWholeInput()
    {
        AssertUnsupportedFor(SkippedTextReason, TextBetweenStatements, ")", 1);
        AssertStartsAt(TextBetweenStatements, 6, 8);

        foreach (var endOfLine in _lineEndings)
        {
            var text = NormalizeLineEndings(TextBetweenStatements, endOfLine);

            using (var workspace = new AdhocWorkspace())
            {
                var document = CreateDocument(workspace, text);
                var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);
                var type = root.DescendantNodes().OfType<ClassDeclarationSyntax>().Single();
                var method = root.DescendantNodes().OfType<MethodDeclarationSyntax>().Single();

                var formattedDocument = await ReihitsuFormatter.FormatDocumentAsync(document, cancellationToken: TestContext.CancellationToken);
                var formattedNode = ReihitsuFormatter.FormatNode(type, cancellationToken: TestContext.CancellationToken);
                var formattedTarget = await ReihitsuFormatter.FormatNodeInDocumentAsync(document,
                                                                                        method.Body,
                                                                                        cancellationToken: TestContext.CancellationToken);
                var formattedInContext = await ReihitsuFormatter.FormatNodeInDocumentWithContextAsync(document,
                                                                                                      method,
                                                                                                      type,
                                                                                                      cancellationToken: TestContext.CancellationToken);

                Assert.AreEqual(text, await GetText(formattedDocument.Output));
                Assert.AreEqual(type.ToFullString(), formattedNode.Output.ToFullString());
                Assert.AreEqual(text, await GetText(formattedTarget.Output));
                Assert.AreEqual(text, await GetText(formattedInContext.Output));

                AssertReportsText(formattedDocument.Unsupported, text, 1, endOfLine);
                AssertReportsText(formattedNode.Unsupported, text, 1, endOfLine);
                AssertReportsText(formattedTarget.Unsupported, text, 1, endOfLine);
                AssertReportsText(formattedInContext.Unsupported, text, 1, endOfLine);
                AssertReportsText(ReihitsuFormatter.FindUnsupportedSyntax(root), text, 1, endOfLine);
                AssertReportsText(ReihitsuFormatter.FindUnsupportedSyntax(method, type), text, 1, endOfLine);
            }
        }
    }

    /// <summary>
    /// Verifies the specification example: the type whose <c>;</c> owns the text is refused as a target, the type behind the text is formatted, and the
    /// document is refused
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-UNSUP-027")]
    [Requirement("FMT-UNSUP-003")]
    [Requirement("FMT-UNSUP-007")]
    public async Task SpecExampleTargetIsRefusedOnlyWhereOneOfItsTokensOwnsTheText()
    {
        foreach (var endOfLine in _lineEndings)
        {
            var text = NormalizeLineEndings("class A;\n#pragma foo\n)\nclass B { int _a; }", endOfLine);

            using (var workspace = new AdhocWorkspace())
            {
                var document = CreateDocument(workspace, text);
                var types = (await document.GetSyntaxRootAsync(TestContext.CancellationToken)).ChildNodes()
                                                                                              .OfType<ClassDeclarationSyntax>()
                                                                                              .ToList();

                var owner = await ReihitsuFormatter.FormatNodeInDocumentAsync(document, types[0], cancellationToken: TestContext.CancellationToken);
                var behind = await ReihitsuFormatter.FormatNodeInDocumentAsync(document, types[1], cancellationToken: TestContext.CancellationToken);
                var whole = await ReihitsuFormatter.FormatDocumentAsync(document, cancellationToken: TestContext.CancellationToken);

                Assert.AreEqual(text, await GetText(owner.Output));
                AssertReportsText(owner.Unsupported, text, 0, endOfLine);
                AssertReportsText(ReihitsuFormatter.FindUnsupportedSyntax(types[0]), text, 0, endOfLine);

                Assert.AreEqual(NormalizeLineEndings("class A;\n#pragma foo\n)\nclass B\n{\n    int _a;\n}", endOfLine),
                                await GetText(behind.Output));
                Assert.IsNull(behind.Unsupported);
                Assert.IsNull(ReihitsuFormatter.FindUnsupportedSyntax(types[1]));

                Assert.AreEqual(text, await GetText(whole.Output));
                AssertReportsText(whole.Unsupported, text, 0, endOfLine);
            }
        }
    }

    /// <summary>
    /// Verifies that a target whose first token has the text in its leading trivia, which is the case at the start of the file, holds it and is refused
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-027")]
    [Requirement("FMT-UNSUP-003")]
    public void TargetWithTheTextInItsLeadingTriviaIsRefused()
    {
        foreach (var endOfLine in _lineEndings)
        {
            var text = NormalizeLineEndings("#pragma foo\n)\nclass A { int _a; }\nclass B { int _b; }", endOfLine);
            var members = CSharpSyntaxTree.ParseText(text, cancellationToken: TestContext.CancellationToken)
                                          .GetCompilationUnitRoot(TestContext.CancellationToken)
                                          .Members;

            var result = ReihitsuFormatter.FormatNode(members[0], cancellationToken: TestContext.CancellationToken);

            Assert.AreEqual(members[0].ToFullString(), result.Output.ToFullString());
            AssertReportsText(result.Unsupported, text, 0, endOfLine);
            Assert.IsNull(ReihitsuFormatter.FormatNode(members[1], cancellationToken: TestContext.CancellationToken).Unsupported);
        }
    }

    /// <summary>
    /// Verifies that the field split of the context entry point is not refused for text in a member on lines of its own, which does not reach the phases
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-UNSUP-027")]
    [Requirement("FMT-PIPE-039")]
    public async Task FieldSplitBesideAMemberWithTheTextOnItsOwnLinesIsNotRefused()
    {
        foreach (var endOfLine in _lineEndings)
        {
            var text = NormalizeLineEndings("class C\n{\n    private int _x, _y;\n\n    void M()\n    {\n        M();\n#pragma foo\n        )\n        M();\n    }\n}",
                                            endOfLine);

            using (var workspace = new AdhocWorkspace())
            {
                var document = CreateDocument(workspace, text);
                var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);
                var target = root.DescendantNodes().OfType<FieldDeclarationSyntax>().Single();

                var result = await ReihitsuFormatter.FormatNodeInDocumentWithContextAsync(document,
                                                                                          target,
                                                                                          target.Parent,
                                                                                          cancellationToken: TestContext.CancellationToken);

                Assert.IsNull(result.Unsupported);
                Assert.IsNull(ReihitsuFormatter.FindUnsupportedSyntax(target, target.Parent));
                Assert.AreEqual(text.Replace("    private int _x, _y;",
                                             $"    private int _x;{endOfLine}    private int _y;",
                                             StringComparison.Ordinal),
                                await GetText(result.Output));
            }
        }
    }

    /// <summary>
    /// Creates a document with the given text
    /// </summary>
    /// <param name="workspace">The workspace to add the document to</param>
    /// <param name="text">The document's text</param>
    /// <returns>The document</returns>
    private static Document CreateDocument(AdhocWorkspace workspace, string text)
    {
        return workspace.AddProject("TestProject", LanguageNames.CSharp).AddDocument("Test.cs", SourceText.From(text));
    }

    /// <summary>
    /// Asserts that the unsupported outcome names the shape's reason and the span of a closing parenthesis in the document's text
    /// </summary>
    /// <param name="unsupported">The unsupported outcome</param>
    /// <param name="text">The document's text</param>
    /// <param name="occurrence">The zero-based occurrence of the closing parenthesis</param>
    /// <param name="endOfLine">The line ending of the document</param>
    private static void AssertReportsText(UnsupportedSyntax unsupported, string text, int occurrence, string endOfLine)
    {
        Assert.IsNotNull(unsupported);
        Assert.AreEqual(SkippedTextReason, unsupported.Reason);
        AssertLocationIsShape(unsupported.Location, text, ")", occurrence, DescribeLineEnding(endOfLine));
    }

    /// <summary>
    /// Gets the text of a document
    /// </summary>
    /// <param name="document">The document</param>
    /// <returns>The document's text</returns>
    private async Task<string> GetText(Document document)
    {
        return (await document.GetTextAsync(TestContext.CancellationToken)).ToString();
    }

    /// <summary>
    /// Asserts that an input with a syntax error is returned unchanged and not reported as unsupported under LF and CRLF line endings
    /// </summary>
    /// <param name="input">The source text</param>
    private void AssertUntouchedForASyntaxError(string input)
    {
        foreach (var endOfLine in _lineEndings)
        {
            var text = NormalizeLineEndings(input, endOfLine);
            var result = ReihitsuFormatter.FormatSyntaxTree(CSharpSyntaxTree.ParseText(text, cancellationToken: TestContext.CancellationToken),
                                                            cancellationToken: TestContext.CancellationToken);

            Assert.AreEqual(text, result.Output.ToString());
            Assert.IsNull(result.Unsupported);
        }
    }

    /// <summary>
    /// Asserts that the reported location starts at the given position under LF and CRLF line endings
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="line">The zero-based line</param>
    /// <param name="character">The zero-based character</param>
    private void AssertStartsAt(string input, int line, int character)
    {
        foreach (var endOfLine in _lineEndings)
        {
            var tree = CSharpSyntaxTree.ParseText(NormalizeLineEndings(input, endOfLine), cancellationToken: TestContext.CancellationToken);

            Assert.AreEqual(new LinePosition(line, character),
                            ReihitsuFormatter.FormatSyntaxTree(tree, cancellationToken: TestContext.CancellationToken)
                                             .Unsupported
                                             .Location
                                             .GetLineSpan()
                                             .StartLinePosition);
        }
    }

    #endregion // Methods
}