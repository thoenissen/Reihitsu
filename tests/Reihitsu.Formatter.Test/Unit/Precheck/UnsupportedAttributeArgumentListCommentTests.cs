using System.Collections.Generic;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Unit.Precheck;

/// <summary>
/// Tests for the unsupported shape of a comment, a directive, or disabled text between the name of an attribute and its
/// argument list (FMT-UNSUP-014), each under LF and CRLF line endings. <see cref="UnsupportedAttachedPartCommentTests"/> covers the other
/// parts of the shape
/// </summary>
[TestClass]
public class UnsupportedAttributeArgumentListCommentTests : FormatterTestsBase
{
    #region Properties

    /// <summary>
    /// The gaps with every kind of comment, directive, and disabled text, each with the text that is reported
    /// </summary>
    private static IEnumerable<TestDataRow<(string Gap, string Trivia)>> GapsWithTrivia
    {
        get
        {
            yield return new TestDataRow<(string Gap, string Trivia)>((" // c\n     ", "// c"))
                         {
                             DisplayName = "Line comment behind the name"
                         };
            yield return new TestDataRow<(string Gap, string Trivia)>((" /* c */\n     ", "/* c */"))
                         {
                             DisplayName = "Block comment behind the name"
                         };
            yield return new TestDataRow<(string Gap, string Trivia)>(("\n     // c\n     ", "// c"))
                         {
                             DisplayName = "Comment on a line of its own"
                         };
            yield return new TestDataRow<(string Gap, string Trivia)>(("\n\n     // c\n\n     ", "// c"))
                         {
                             DisplayName = "Comment between blank lines"
                         };
            yield return new TestDataRow<(string Gap, string Trivia)>(("\n     /* c */ ", "/* c */"))
                         {
                             DisplayName = "Block comment in front of the parenthesis"
                         };
            yield return new TestDataRow<(string Gap, string Trivia)>((" /* c */ ", "/* c */"))
                         {
                             DisplayName = "Block comment on one line"
                         };
            yield return new TestDataRow<(string Gap, string Trivia)>(("/* c */", "/* c */"))
                         {
                             DisplayName = "Block comment that touches both tokens"
                         };
            yield return new TestDataRow<(string Gap, string Trivia)>((" /* c */ /* d */ ", "/* c */"))
                         {
                             DisplayName = "Two block comments"
                         };
            yield return new TestDataRow<(string Gap, string Trivia)>((" /* c\n d */ ", "/* c\n d */"))
                         {
                             DisplayName = "Comment that spans lines"
                         };
            yield return new TestDataRow<(string Gap, string Trivia)>((" /** c */ ", "/** c */"))
                         {
                             DisplayName = "Delimited documentation comment on one line"
                         };
            yield return new TestDataRow<(string Gap, string Trivia)>(("\n     /** c */\n     ", "/** c */"))
                         {
                             DisplayName = "Delimited documentation comment on a line of its own"
                         };
            yield return new TestDataRow<(string Gap, string Trivia)>((" /// c\n     ", "/// c"))
                         {
                             DisplayName = "Single-line documentation comment behind the name"
                         };
            yield return new TestDataRow<(string Gap, string Trivia)>(("\n     /// c\n     ", "/// c"))
                         {
                             DisplayName = "Single-line documentation comment on a line of its own"
                         };
            yield return new TestDataRow<(string Gap, string Trivia)>(("\n#pragma warning disable CS0618\n     ", "#pragma warning disable CS0618"))
                         {
                             DisplayName = "Pragma directive"
                         };
            yield return new TestDataRow<(string Gap, string Trivia)>(("\n#region R\n#endregion\n     ", "#region R"))
                         {
                             DisplayName = "Region directives inside a member"
                         };
            yield return new TestDataRow<(string Gap, string Trivia)>(("\n#if false\n     (\"y\")\n#endif\n     ", "#if false"))
                         {
                             DisplayName = "Disabled text"
                         };
        }
    }

    /// <summary>
    /// The code of attributes with every kind of owner, name, and place, each with a comment in front of the argument list
    /// </summary>
    private static IEnumerable<TestDataRow<string>> AttributesOfEveryOwner
    {
        get
        {
            yield return new TestDataRow<string>("[assembly: System.CLSCompliant /* c */ (true)]")
                         {
                             DisplayName = "Assembly"
                         };
            yield return new TestDataRow<string>("[Obsolete /* c */ (\"x\")]\nclass C\n{\n}")
                         {
                             DisplayName = "Type"
                         };
            yield return new TestDataRow<string>("class C<[A /* c */ (1)] T>\n{\n}")
                         {
                             DisplayName = "Type parameter"
                         };
            yield return new TestDataRow<string>("class C\n{\n    void M([A /* c */ (1)] int a)\n    {\n    }\n}")
                         {
                             DisplayName = "Parameter"
                         };
            yield return new TestDataRow<string>("class C\n{\n    [return: A /* c */ (1)]\n    int M()\n    {\n        return 1;\n    }\n}")
                         {
                             DisplayName = "Return value"
                         };
            yield return new TestDataRow<string>("class C\n{\n    public int P\n    {\n        [Obsolete /* c */ (\"x\")]\n        get;\n    }\n}")
                         {
                             DisplayName = "Accessor"
                         };
            yield return new TestDataRow<string>("class C\n{\n    void M()\n    {\n        [Obsolete /* c */ (\"x\")]\n        void L()\n        {\n        }\n\n        L();\n    }\n}")
                         {
                             DisplayName = "Local function"
                         };
            yield return new TestDataRow<string>("class C\n{\n    void M()\n    {\n        Action a = [Obsolete /* c */ (\"x\")] () => { };\n    }\n}")
                         {
                             DisplayName = "Lambda"
                         };
            yield return new TestDataRow<string>("class C\n{\n    private Action _a = [Obsolete /* c */ (\"x\")] () => { };\n}")
                         {
                             DisplayName = "Lambda in the value of a field"
                         };
            yield return new TestDataRow<string>("enum E\n{\n    [Obsolete /* c */ (\"x\")]\n    X\n}")
                         {
                             DisplayName = "Enum member"
                         };
            yield return new TestDataRow<string>("class C\n{\n    [G<int> /* c */ (1)]\n    void M()\n    {\n    }\n}")
                         {
                             DisplayName = "Generic name"
                         };
            yield return new TestDataRow<string>("class C\n{\n    [global::A /* c */ (1)]\n    void M()\n    {\n    }\n}")
                         {
                             DisplayName = "Qualified name"
                         };
            yield return new TestDataRow<string>("class C\n{\n    [Obsolete, A(1), A /* c */ (2)]\n    void M()\n    {\n    }\n}")
                         {
                             DisplayName = "Last of three attributes"
                         };
            yield return new TestDataRow<string>("class C\n{\n    [A /* c */ ()]\n    void M()\n    {\n    }\n}")
                         {
                             DisplayName = "List without arguments"
                         };
        }
    }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Verifies the specification example: a comment in front of the argument list of an attribute, on a later line and on one
    /// line, refuses the input, and the first one is reported
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-014")]
    public void SpecExampleCommentInFrontOfTheArgumentListIsUnsupported()
    {
        const string input = """
                             using System;

                             class C
                             {
                                 [Obsolete // old
                                     ("old")]
                                 int Foo() => 1;

                                 [Obsolete /* old */ ("old")]
                                 void Bar()
                                 {
                                 }
                             }
                             """;

        AssertUnsupportedFor(AttachedPartCommentReason, input, "// old");
    }

    /// <summary>
    /// Verifies that every kind of comment, every directive, and disabled text, with and without a line break in the gap,
    /// refuses the input with this shape's reason, in the documentation modes that parse documentation comments
    /// </summary>
    /// <param name="gap">The text between the name and the opening parenthesis</param>
    /// <param name="trivia">The comment or directive that is reported</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-014")]
    [DynamicData(nameof(GapsWithTrivia))]
    public void EveryKindOfTriviaInTheGapIsUnsupported(string gap, string trivia)
    {
        foreach (var documentationMode in new[] { DocumentationMode.Parse, DocumentationMode.Diagnose })
        {
            AssertUnsupportedFor(AttachedPartCommentReason,
                                 WrapInClass($"    [Obsolete{gap}(\"x\")]\n    void M()\n    {{\n    }}"),
                                 trivia,
                                 parseOptions: CSharpParseOptions.Default.WithDocumentationMode(documentationMode));
        }
    }

    /// <summary>
    /// Verifies that a conditional group that chooses between two argument lists refuses the input in every build
    /// </summary>
    /// <param name="defineX">Whether <c>X</c> is defined</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-014")]
    [DataRow(false, DisplayName = "X not defined")]
    [DataRow(true, DisplayName = "X defined")]
    public void ConditionalGroupThatChoosesTheArgumentListIsUnsupportedInEveryBuild(bool defineX)
    {
        AssertUnsupportedFor(AttachedPartCommentReason,
                             WrapInClass("    [Obsolete\n#if X\n     (\"x\")]\n#else\n     (\"y\")]\n#endif\n    void M()\n    {\n    }"),
                             "#if X",
                             parseOptions: defineX ? CSharpParseOptions.Default.WithPreprocessorSymbols("X") : CSharpParseOptions.Default);
    }

    /// <summary>
    /// Verifies that the shape does not depend on what the attribute stands on, the form of its name, its place in the
    /// attribute list, or its arguments
    /// </summary>
    /// <param name="code">The code that holds the attribute</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-014")]
    [DynamicData(nameof(AttributesOfEveryOwner))]
    public void CommentIsUnsupportedWhateverOwnsTheAttribute(string code)
    {
        AssertUnsupportedFor(AttachedPartCommentReason, $"using System;\n\n{code}", "/* c */");
    }

    /// <summary>
    /// Verifies the other side of the shape: a comment elsewhere in or next to the attribute list does not refuse the input
    /// </summary>
    /// <param name="attribute">The attribute lists that hold the comment</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-014")]
    [DataRow("[Obsolete(/* c */ \"x\")]", DisplayName = "Inside the parentheses")]
    [DataRow("[Obsolete(\"x\" /* c */)]", DisplayName = "Behind the argument")]
    [DataRow("[Obsolete( // c\n        \"x\")]", DisplayName = "Behind the opening parenthesis")]
    [DataRow("[Obsolete(\"x\") /* c */]", DisplayName = "Behind the list")]
    [DataRow("[/* c */ Obsolete(\"x\")]", DisplayName = "In front of the name")]
    [DataRow("[Obsolete /* c */]", DisplayName = "Attribute without a list")]
    [DataRow("[Obsolete] /* c */ [CLSCompliant(false)]", DisplayName = "Between two attribute lists")]
    [DataRow("// c\n    [Obsolete(\"x\")]", DisplayName = "Above the attribute")]
    public void CommentOutsideTheGapIsSupported(string attribute)
    {
        AssertSupported(WrapInClass($"    {attribute}\n    void M()\n    {{\n    }}"));
    }

    /// <summary>
    /// Verifies the order of the reasons on a field: a comment in front of the argument list keeps the reason of FMT-UNSUP-004,
    /// a directive there keeps the reason of FMT-UNSUP-010 in a field with several declarators, and gives this shape's reason
    /// in a field with one
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-004")]
    [Requirement("FMT-UNSUP-010")]
    [Requirement("FMT-UNSUP-014")]
    public void FieldDeclarationKeepsItsOwnReasons()
    {
        AssertUnsupportedFor(VariableDeclarationCommentReason, WrapInClass("    [Obsolete /* c */ (\"x\")] private int _a;"), "/* c */");
        AssertUnsupportedFor(FieldDeclarationDirectiveReason,
                             WrapInClass("    [Obsolete\n#pragma warning disable CS0618\n     (\"x\")]\n    private int _a, _b;"),
                             "#pragma warning disable CS0618");
        AssertUnsupportedFor(AttachedPartCommentReason,
                             WrapInClass("    [Obsolete\n#pragma warning disable CS0618\n     (\"x\")]\n    private int _a;"),
                             "#pragma warning disable CS0618");
    }

    /// <summary>
    /// Verifies that every formatting entry point refuses an input that holds both the name and the argument list, with the
    /// comment as the location, and formats the member beside it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-UNSUP-002")]
    [Requirement("FMT-UNSUP-014")]
    public async Task EveryEntryPointRefusesATargetThatHoldsTheGap()
    {
        foreach (var endOfLine in _lineEndings)
        {
            var text = NormalizeLineEndings("using System;\n\nclass C\n{\n    [Obsolete // c\n     (\"x\")]\n    void M()\n    {\n    }\n\n    void N(){ }\n}",
                                            endOfLine);

            using (var workspace = new AdhocWorkspace())
            {
                var document = workspace.AddProject("TestProject", LanguageNames.CSharp).AddDocument("Test.cs", SourceText.From(text));
                var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);
                var type = root.DescendantNodes().OfType<ClassDeclarationSyntax>().Single();
                var refused = (MethodDeclarationSyntax)type.Members[0];
                var beside = (MethodDeclarationSyntax)type.Members[1];

                AssertReportsComment(ReihitsuFormatter.FormatNode(refused, cancellationToken: TestContext.CancellationToken).Unsupported, text);

                var results = new[]
                              {
                                  await ReihitsuFormatter.FormatDocumentAsync(document, cancellationToken: TestContext.CancellationToken),
                                  await ReihitsuFormatter.FormatNodeInDocumentAsync(document,
                                                                                    refused,
                                                                                    cancellationToken: TestContext.CancellationToken),
                                  await ReihitsuFormatter.FormatNodeInDocumentWithContextAsync(document,
                                                                                               beside,
                                                                                               type,
                                                                                               cancellationToken: TestContext.CancellationToken)
                              };

                foreach (var result in results)
                {
                    AssertReportsComment(result.Unsupported, text);
                    Assert.AreEqual(text, (await result.Output.GetTextAsync(TestContext.CancellationToken)).ToString());
                }

                var besideResult = await ReihitsuFormatter.FormatNodeInDocumentAsync(document,
                                                                                     beside,
                                                                                     cancellationToken: TestContext.CancellationToken);

                Assert.IsNull(besideResult.Unsupported);
                Assert.AreNotEqual(text,
                                   (await besideResult.Output.GetTextAsync(TestContext.CancellationToken)).ToString(),
                                   "The method beside the shape must be formatted.");
            }
        }
    }

    /// <summary>
    /// Verifies that a node-level input holds the shape only when it holds both the name and the argument list: the attribute,
    /// its list, and the root do, and the argument list and the name alone do not
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-003")]
    [Requirement("FMT-UNSUP-014")]
    public void ArgumentListAloneAndNameAloneDoNotHoldTheShape()
    {
        foreach (var gap in new[] { " /* c */ ", "\n     /* c */ " })
        {
            foreach (var endOfLine in _lineEndings)
            {
                var text = NormalizeLineEndings($"[System.Obsolete{gap}(\"x\")]\nclass C\n{{\n}}", endOfLine);
                var root = CSharpSyntaxTree.ParseText(text, cancellationToken: TestContext.CancellationToken).GetRoot(TestContext.CancellationToken);
                var attribute = root.DescendantNodes().OfType<AttributeSyntax>().Single();

                AssertReportsComment(ReihitsuFormatter.FindUnsupportedSyntax(root), text, "/* c */");
                AssertReportsComment(ReihitsuFormatter.FindUnsupportedSyntax(attribute.Parent), text, "/* c */");
                AssertReportsComment(ReihitsuFormatter.FindUnsupportedSyntax(attribute), text, "/* c */");
                Assert.IsNull(ReihitsuFormatter.FindUnsupportedSyntax(attribute.ArgumentList));
                Assert.IsNull(ReihitsuFormatter.FindUnsupportedSyntax(attribute.Name));
                Assert.IsNull(ReihitsuFormatter.FormatNode(attribute.ArgumentList, cancellationToken: TestContext.CancellationToken).Unsupported);
                Assert.IsNull(ReihitsuFormatter.FormatNode(attribute.Name, cancellationToken: TestContext.CancellationToken).Unsupported);
            }
        }
    }

    /// <summary>
    /// Verifies that the formatter never writes the shape: an argument list joined onto the line of its name next to a comment
    /// is formatted, and its output, formatted again, is neither refused nor changed
    /// </summary>
    /// <param name="attribute">The attribute list that holds the joined argument list</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-005")]
    [Requirement("FMT-UNSUP-014")]
    [DataRow("[Obsolete\n        ( // c\n            \"x\")]", DisplayName = "Comment behind the parenthesis of a joined list")]
    [DataRow("[Obsolete\n        (/* c */ \"x\")]", DisplayName = "Comment inside a joined list")]
    [DataRow("[Obsolete\n        (\"x\") /* c */]", DisplayName = "Comment behind a joined list")]
    [DataRow("[Obsolete\n        (\n            // c\n            \"x\")]", DisplayName = "Comment line inside a joined list")]
    [DataRow("[/* c */ Obsolete\n        (\"x\")]", DisplayName = "Comment in front of the name of a joined list")]
    [DataRow("[Obsolete\n        (\"x\")] // c", DisplayName = "Comment behind the attribute list")]
    public void OutputOfAJoinedArgumentListIsNotUnsupported(string attribute)
    {
        var input = WrapInClass($"    {attribute}\n    void M()\n    {{\n    }}");

        foreach (var endOfLine in _lineEndings)
        {
            var first = ReihitsuFormatter.FormatSyntaxTree(CSharpSyntaxTree.ParseText(NormalizeLineEndings(input, endOfLine),
                                                                                      cancellationToken: TestContext.CancellationToken),
                                                           cancellationToken: TestContext.CancellationToken);

            Assert.IsNull(first.Unsupported, $"The input must be formatted: {first.Unsupported?.Reason}");

            var output = first.Output.ToString();
            var second = ReihitsuFormatter.FormatSyntaxTree(CSharpSyntaxTree.ParseText(output, cancellationToken: TestContext.CancellationToken),
                                                            cancellationToken: TestContext.CancellationToken);

            Assert.Contains("Obsolete(", output, "The list must stand behind its name.");
            Assert.IsNull(second.Unsupported, $"The output must not be refused:{endOfLine}{output}");
            Assert.AreEqual(output, second.Output.ToString(), "The output must be stable.");
        }
    }

    /// <summary>
    /// Wraps a member in a class
    /// </summary>
    /// <param name="member">The member, indented by four spaces</param>
    /// <returns>The source text</returns>
    private static string WrapInClass(string member)
    {
        return $"using System;\n\nclass C\n{{\n{member}\n}}";
    }

    /// <summary>
    /// Asserts that the outcome reports the reason of the shape and the span of the comment in the given text
    /// </summary>
    /// <param name="unsupported">The reported outcome</param>
    /// <param name="text">The text of the caller's syntax tree</param>
    /// <param name="comment">The comment that is reported</param>
    private static void AssertReportsComment(UnsupportedSyntax unsupported, string text, string comment = "// c")
    {
        Assert.IsNotNull(unsupported, "The input must be reported as unsupported.");
        Assert.AreEqual(AttachedPartCommentReason, unsupported.Reason);
        AssertLocationIsShape(unsupported.Location, text, comment, 0, "the document's");
    }

    #endregion // Methods
}