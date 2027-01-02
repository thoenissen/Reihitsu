using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Tests for the wrap of a line over the maximum line length: which lines are wrapped, how a line is measured, in which
/// order its break points break, and that the phases lay the wrapped document out again (FMT-BREAK-077 to FMT-BREAK-080,
/// FMT-PIPE-042)
/// </summary>
[TestClass]
public class WrapByWidthTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// The maximum line length of the short fixtures
    /// </summary>
    private const int MaximumLineLength = 40;

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Verifies the specification example: a line of 80 characters stays, one of 81 is wrapped, an authored wrap within the
    /// limit stays, and a line without a break point stays long
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-077")]
    public void SpecExampleOnlyALineOverTheMaximumIsWrapped()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(dynamic registry, dynamic module)
                                 {
                                     registry.Register(module.Name, module.Owner, module.Kind, module.Order);
                                     registry.Register(module.Name, module.Owner, module.Kind, module.Orders);
                                     registry.Register(module.Name,
                                                       module.Owner);

                                     var text = "This literal has no break point, so its line stays as it is.";
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(dynamic registry, dynamic module)
                                    {
                                        registry.Register(module.Name, module.Owner, module.Kind, module.Order);
                                        registry.Register(module.Name,
                                                          module.Owner,
                                                          module.Kind,
                                                          module.Orders);
                                        registry.Register(module.Name,
                                                          module.Owner);

                                        var text = "This literal has no break point, so its line stays as it is.";
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, maximumLineLength: 80);
    }

    /// <summary>
    /// Verifies the specification example: a line that is within the maximum once the break above it has moved it keeps its
    /// own list on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-077")]
    public void SpecExampleALineThatAnotherBreakMovesIntoTheMaximumStays()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(dynamic registry, dynamic repository, string section, int revision)
                                 {
                                     registry.FindModule(section, revision, true).Value = repository.Load(section,
                                                                                                          Read(section, 1));
                                 }

                                 string Read(string section, int index)
                                 {
                                     return section;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(dynamic registry, dynamic repository, string section, int revision)
                                    {
                                        registry.FindModule(section,
                                                            revision,
                                                            true).Value = repository.Load(section,
                                                                                          Read(section, 1));
                                    }

                                    string Read(string section, int index)
                                    {
                                        return section;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, maximumLineLength: 80);
    }

    /// <summary>
    /// Verifies the specification example: a line waits for a later break of the line in front of it that moves it, also when
    /// that line breaks first at a list that does not
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-077")]
    public void SpecExampleALineWaitsForEveryBreakInFrontThatCanMoveIt()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(dynamic registry, dynamic repository, string section, int revision)
                                 {
                                     registry.FindModule(section, revision, true).Value = repository.Load(Read(section, revision),
                                                                                                          Read(section, 1));
                                 }

                                 string Read(string section, int index)
                                 {
                                     return section;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(dynamic registry, dynamic repository, string section, int revision)
                                    {
                                        registry.FindModule(section,
                                                            revision,
                                                            true).Value = repository.Load(Read(section,
                                                                                               revision),
                                                                                          Read(section, 1));
                                    }

                                    string Read(string section, int index)
                                    {
                                        return section;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, maximumLineLength: 80);
    }

    /// <summary>
    /// Verifies that a line over the maximum breaks when the line in front of it breaks nowhere: behind one over the maximum
    /// without a break point, and behind one within the maximum
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-077")]
    public void LineBreaksWhenTheLineInFrontOfItBreaksNowhere()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(dynamic registry, string section, int revision)
                                 {
                                     registry.Add(section.ToString("the format of the section that is read at the start"),
                                                  Read("a section with a name as long as this one is", revision));
                                     registry.Add(Read(section, revision),
                                                  Read("a section with a name as long as this one is", revision));
                                 }

                                 string Read(string section, int index)
                                 {
                                     return section;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(dynamic registry, string section, int revision)
                                    {
                                        registry.Add(section.ToString("the format of the section that is read at the start"),
                                                     Read("a section with a name as long as this one is",
                                                          revision));
                                        registry.Add(Read(section, revision),
                                                     Read("a section with a name as long as this one is",
                                                          revision));
                                    }

                                    string Read(string section, int index)
                                    {
                                        return section;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, maximumLineLength: 80);
    }

    /// <summary>
    /// Verifies that the lines of the clauses come before the wrap by width: a query that is far too long on one line has only
    /// lines within the maximum once every clause stands on its own, so nothing inside a clause is wrapped
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-104")]
    [Requirement("FMT-BREAK-077")]
    [Requirement("FMT-PIPE-004")]
    public void QueryOverTheMaximumBreaksBetweenItsClausesAndNothingInsideThem()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     var names = from entry in entries orderby entry.Load()?.Find((first && second), entry.Read(first, first, second)) descending, first select entry.Join((from other in entries orderby first, second select other), entry.Read(first, second, third).Trim());
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                        var names = from entry in entries
                                                    orderby entry.Load()?.Find((first && second), entry.Read(first, first, second)) descending, first
                                                    select entry.Join((from other in entries
                                                                       orderby first, second
                                                                       select other),
                                                                      entry.Read(first, second, third).Trim());
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, maximumLineLength: 150);
    }

    /// <summary>
    /// Verifies the specification example: a comment behind the code does not count, one in front of it does
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-078")]
    public void SpecExampleACommentBehindTheCodeDoesNotCount()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(dynamic registry, dynamic module)
                                 {
                                     registry.Register(module.Name, module.Owner); // the owner may be empty here
                                     registry.Register(module.Name, module.Owner, module.Kind, module.Versions); // all
                                     /* the short form */ registry.Register(module.Name, module.Owner, module.Kind);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(dynamic registry, dynamic module)
                                    {
                                        registry.Register(module.Name, module.Owner); // the owner may be empty here
                                        registry.Register(module.Name,
                                                          module.Owner,
                                                          module.Kind,
                                                          module.Versions); // all
                                        /* the short form */ registry.Register(module.Name,
                                                                               module.Owner,
                                                                               module.Kind);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, maximumLineLength: 80);
    }

    /// <summary>
    /// Verifies the specification example: the chain breaks before the lists inside it, and such a list breaks only when its
    /// own line is still too long
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-079")]
    [Requirement("FMT-BREAK-082")]
    public void SpecExampleTheOutermostBreakPointBreaksFirst()
    {
        // Arrange
        const string input = """
                             using System.Collections.Generic;
                             using System.Linq;

                             class C
                             {
                                 void M(List<string> names, string replacement, string separator)
                                 {
                                     var a = names.Where(x => x.Length > 3).Select(x => x.Insert(0, separator)).ToList();
                                     var b = names.Where(x => x.Length > 3).Select(x => Join(x.Trim(), names.Count, replacement, separator)).ToList();
                                 }

                                 string Join(string name, int count, string replacement, string separator)
                                 {
                                     return name;
                                 }
                             }
                             """;
        const string expected = """
                                using System.Collections.Generic;
                                using System.Linq;

                                class C
                                {
                                    void M(List<string> names, string replacement, string separator)
                                    {
                                        var a = names.Where(x => x.Length > 3)
                                                     .Select(x => x.Insert(0, separator))
                                                     .ToList();
                                        var b = names.Where(x => x.Length > 3)
                                                     .Select(x => Join(x.Trim(),
                                                                       names.Count,
                                                                       replacement,
                                                                       separator))
                                                     .ToList();
                                    }

                                    string Join(string name, int count, string replacement, string separator)
                                    {
                                        return name;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, maximumLineLength: 80);
    }

    /// <summary>
    /// Verifies the specification example: the last of two lists side by side breaks first, the one in front of it only when
    /// its line is still too long
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-080")]
    public void SpecExampleTheLastOfTwoListsSideBySideBreaksFirst()
    {
        // Arrange
        const string input = """
                             using System;

                             class C
                             {
                                 void M(dynamic registry, dynamic repository, string section, int revision)
                                 {
                                     registry.Find(section, revision).Value = repository.Load(section, revision, 1);
                                     registry.FindModule(section, revision, true).Value = repository.Load(section, revision);
                                     Subscribe((sender, message) => repository.Forward(sender, message, revision));
                                 }

                                 void Subscribe(Action<string, string> handler)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class C
                                {
                                    void M(dynamic registry, dynamic repository, string section, int revision)
                                    {
                                        registry.Find(section, revision).Value = repository.Load(section,
                                                                                                 revision,
                                                                                                 1);
                                        registry.FindModule(section,
                                                            revision,
                                                            true).Value = repository.Load(section,
                                                                                          revision);
                                        Subscribe((sender, message) => repository.Forward(sender,
                                                                                          message,
                                                                                          revision));
                                    }

                                    void Subscribe(Action<string, string> handler)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, maximumLineLength: 80);
    }

    /// <summary>
    /// Verifies the specification example: the phases lay the wrapped document out again, so every section of the switch gets
    /// braces
    /// </summary>
    [TestMethod]
    [Requirement("FMT-PIPE-042")]
    public void SpecExampleAWrappedSwitchSectionGetsBraces()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(dynamic registry, dynamic module, int kind)
                                 {
                                     switch (kind)
                                     {
                                         case 1:
                                             registry.Register(module.Name, module.Owner, module.Kind, module.Id);
                                             break;

                                         case 2:
                                             registry.Clear();
                                             break;
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(dynamic registry, dynamic module, int kind)
                                    {
                                        switch (kind)
                                        {
                                            case 1:
                                                {
                                                    registry.Register(module.Name,
                                                                      module.Owner,
                                                                      module.Kind,
                                                                      module.Id);
                                                }
                                                break;

                                            case 2:
                                                {
                                                    registry.Clear();
                                                }
                                                break;
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, maximumLineLength: 80);
    }

    /// <summary>
    /// Verifies both sides of the limit: a line of 40 characters stays, one of 41 is wrapped, for a list, a chain, and a line
    /// whose characters outside the basic plane count as two UTF-16 code units
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-077")]
    [Requirement("FMT-BREAK-078")]
    [DataRow("Call(first, second, third, fou);", "Call(first, second, third, fou);", DisplayName = "List of 40 characters")]
    [DataRow("Call(first, second, third, four);", "Call(first,\n             second,\n             third,\n             four);", DisplayName = "List of 41 characters")]
    [DataRow("names.Where(ab).Select(c).ToL();", "names.Where(ab).Select(c).ToL();", DisplayName = "Chain of 40 characters")]
    [DataRow("names.Where(ab).Select(c).ToLi();", "names.Where(ab)\n             .Select(c)\n             .ToLi();", DisplayName = "Chain of 41 characters")]
    [DataRow("Call(\"\U0001F600\U0001F600\", second, third, fo);", "Call(\"\U0001F600\U0001F600\", second, third, fo);", DisplayName = "Two surrogate pairs, 40 code units")]
    [DataRow("Call(\"\U0001F600\U0001F600\", second, third, foo);", "Call(\"\U0001F600\U0001F600\",\n             second,\n             third,\n             foo);", DisplayName = "Two surrogate pairs, 41 code units and 39 characters")]
    public void LineIsWrappedFromOneCharacterOverTheMaximum(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that of a token that spans lines, the characters it has on the line count, on the line it starts and on the
    /// line it ends
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-078")]
    [DataRow("Find(a, b).Text = @\"012345678901\nx\";", "Find(a, b).Text = @\"012345678901\nx\";", DisplayName = "Verbatim string starting behind the list, 40 characters")]
    [DataRow("Find(a, b).Text = @\"0123456789012\nx\";", "Find(a,\n             b).Text = @\"0123456789012\nx\";", DisplayName = "Verbatim string starting behind the list, 41 characters")]
    [DataRow("var v = @\"a\n0123456789\".Trim(ab).Insert(cd, efghij);", "var v = @\"a\n0123456789\".Trim(ab).Insert(cd, efghij);", DisplayName = "Verbatim string ending in front of the chain, 40 characters")]
    [DataRow("var v = @\"a\n0123456789\".Trim(ab).Insert(cd, efghijk);", "var v = @\"a\n0123456789\".Trim(ab)\n           .Insert(cd, efghijk);", DisplayName = "Verbatim string ending in front of the chain, 41 characters")]
    public void OnlyTheCharactersOfATokenOnTheLineCount(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that a comment, a directive, and disabled text over the maximum are left as they are
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-078")]
    [DataRow("// Call(first, second, third) is a comment\n        Call(a, b);", "// Call(first, second, third) is a comment\n        Call(a, b);", DisplayName = "Comment")]
    [DataRow("Call(a, b);\n#pragma warning disable CS0168, CS0169, CS0219\n        Call(a, b);", "Call(a, b);\n#pragma warning disable CS0168, CS0169, CS0219\n        Call(a, b);", DisplayName = "Directive")]
    [DataRow("Call(a, b);\n#if X\n        Call(first, second, third, fourth, fifth);\n#endif", "Call(a, b);\n#if X\n        Call(first, second, third, fourth, fifth);\n#endif", DisplayName = "Disabled text")]
    public void LineWithoutCodeIsNotWrapped(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that a comment in a gap the wrap breaks stays on the line in front of the break
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-077")]
    [DataRow("Call(first, /* c */ second, third);", "Call(first, /* c */\n             second,\n             third);", DisplayName = "Behind a comma")]
    [DataRow("Call(first /* c */, second, third);", "Call(first /* c */,\n             second,\n             third);", DisplayName = "In front of a comma")]
    [DataRow("names.Where(a) /* c */.Select(b).ToList();", "names.Where(a) /* c */\n             .Select(b)\n             .ToList();", DisplayName = "In front of a link operator")]
    public void CommentInABrokenGapStaysInFrontOfTheBreak(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that a documentation comment behind a comma, which is an ordinary comment when documentation is not parsed,
    /// stays in front of the break
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-077")]
    public void UnparsedDocumentationCommentInABrokenGapStaysInFrontOfTheBreak()
    {
        AssertRuleResult(InMethod("Call(first, /** c */ second, third);"),
                         InMethod("Call(first, /** c */\n             second,\n             third);"),
                         CSharpParseOptions.Default.WithDocumentationMode(DocumentationMode.None),
                         MaximumLineLength);
    }

    /// <summary>
    /// Verifies the order of lists side by side with equal lists and with three lists of which the first one stays
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-080")]
    [DataRow("Get(abc, def).Value = Get(abc, def);", "Get(abc, def).Value = Get(abc,\n                                  def);", DisplayName = "Equal lists, breaking the last one is enough")]
    [DataRow("Set(a, b).V = Get(c, d).W = Load(e, f);", "Set(a, b).V = Get(c,\n                          d).W = Load(e,\n                                      f);", DisplayName = "Three lists, the last two break")]
    public void SideBySideListsBreakFromTheLastOne(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that a wrap that fits, blank lines, and comments between statements stay when a line between them is wrapped
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-077")]
    public void BlankLinesAndWrapsWithinTheMaximumStay()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     Call(a, b);

                                     // one
                                     Call(first, second, third, fourth);

                                     Call(c,
                                          d);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                        Call(a, b);

                                        // one
                                        Call(first,
                                             second,
                                             third,
                                             fourth);

                                        Call(c,
                                             d);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, maximumLineLength: 40);
    }

    /// <summary>
    /// Verifies that with the smallest maximum, every break point is broken, the wrap ends, and the result is stable
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-077")]
    [Requirement("FMT-PIPE-042")]
    public void SmallestMaximumBreaksEveryBreakPoint()
    {
        AssertRuleResult(InMethod("var x = a.B(c, d).E(f, g(h, i));"),
                         InMethod("var x = a.B(c,\n                    d)\n                 .E(f,\n                    g(h,\n                      i));"),
                         maximumLineLength: 1);
    }

    /// <summary>
    /// Verifies that the annotations of the input stay on their node and token when the wrap breaks the lines around them
    /// </summary>
    [TestMethod]
    [Requirement("FMT-PIPE-042")]
    [Requirement("FMT-PIPE-022")]
    public void AnnotationsSurviveTheWrap()
    {
        foreach (var endOfLine in _lineEndings)
        {
            var nodeAnnotation = new SyntaxAnnotation();
            var tokenAnnotation = new SyntaxAnnotation();
            var tree = CSharpSyntaxTree.ParseText(NormalizeLineEndings(InMethod("Call(first, second, third, fourth);"), endOfLine),
                                                  cancellationToken: TestContext.CancellationToken);
            var root = tree.GetRoot(TestContext.CancellationToken);
            var list = root.DescendantNodes().OfType<ArgumentListSyntax>().Single();

            root = root.ReplaceNode(list,
                                    list.ReplaceToken(list.Arguments[1].GetFirstToken(),
                                                      list.Arguments[1].GetFirstToken().WithAdditionalAnnotations(tokenAnnotation))
                                        .WithAdditionalAnnotations(nodeAnnotation));

            var output = ReihitsuFormatter.FormatSyntaxTree(tree.WithRootAndOptions(root, tree.Options),
                                                            MaximumLineLength,
                                                            cancellationToken: TestContext.CancellationToken)
                                          .Output
                                          .GetRoot(TestContext.CancellationToken);

            Assert.Contains($"Call(first,{endOfLine}",
                            output.ToFullString(),
                            $"The list must be wrapped under {DescribeLineEnding(endOfLine)} line endings.");
            Assert.IsInstanceOfType<ArgumentListSyntax>(output.GetAnnotatedNodes(nodeAnnotation).Single());
            Assert.AreEqual("second", output.GetAnnotatedTokens(tokenAnnotation).Single().Text);
        }
    }

    /// <summary>
    /// Puts a statement into a method
    /// </summary>
    /// <param name="statement">The statement, its later lines indented as in the document</param>
    /// <returns>The document</returns>
    private static string InMethod(string statement)
    {
        return $"class C\n{{\n    void M()\n    {{\n        {statement}\n    }}\n}}";
    }

    #endregion // Methods
}