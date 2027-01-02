using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Full-pipeline tests for the join of a statement's <c>;</c> onto the line of the code in front of it (FMT-BREAK-051): the
/// <c>;</c> of every statement that ends in a <c>;</c> of its own joins, wherever the statement stands and whatever closes in
/// front of it, while the <c>;</c> of an empty statement and of a <c>for</c> header keep their line, and a <c>;</c> behind a
/// directive keeps its line below the directive
/// </summary>
[TestClass]
public class StatementSemicolonJoinTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies the specification example: the <c>;</c> of a rethrow, an expression statement, a <c>break</c>, a <c>do</c>
    /// statement across a blank line, and a <c>yield break</c> joins the line in front of it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-051")]
    public void SpecExampleSemicolonJoinsTheLineInFrontOfIt()
    {
        // Arrange
        const string input = """
                             using System.Collections.Generic;

                             class C
                             {
                                 IEnumerable<int> M(int x)
                                 {
                                     try
                                     {
                                     }
                                     catch
                                     {
                                         throw
                                             ;
                                     }

                                     while (x > 0)
                                     {
                                         x = 1
                                             ;
                                         break
                                             ;
                                     }

                                     do
                                     {
                                     }
                                     while (x > 0)

                                         ;
                                     M(1)
                                         ;
                                     yield break
                                         ;
                                 }
                             }
                             """;
        const string expected = """
                                using System.Collections.Generic;

                                class C
                                {
                                    IEnumerable<int> M(int x)
                                    {
                                        try
                                        {
                                        }
                                        catch
                                        {
                                            throw;
                                        }

                                        while (x > 0)
                                        {
                                            x = 1;

                                            break;
                                        }

                                        do
                                        {
                                        }
                                        while (x > 0);
                                        M(1);

                                        yield break;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example of the other side: the <c>;</c> of an empty statement is the whole statement and keeps
    /// its line, while the <c>;</c> of <c>return</c> joins
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-051")]
    public void SpecExampleEmptyStatementKeepsItsLineWhileReturnJoins()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool b)
                                 {
                                     if (b)
                                     {
                                         return
                                             ;
                                     }

                                     ;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool b)
                                    {
                                        if (b)
                                        {
                                            return;
                                        }

                                        ;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example of the directive side: a conditional group that closes in front of a statement's
    /// <c>;</c> keeps the <c>;</c> on its line below the <c>#endif</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-051")]
    public void SpecExampleSemicolonBehindAConditionalGroupKeepsItsLine()
    {
        // Arrange
        const string input = """
                             using System.Text;

                             class C
                             {
                                 void M(StringBuilder b)
                                 {
                                     b
                                         .Append(1)
                             #if DEBUG
                                         .Append(2)
                             #endif
                                         ;

                                     var s = new StringBuilder()
                                         .Append(1)
                             #if DEBUG
                                         .Append(2)
                             #endif
                                         ;
                                 }
                             }
                             """;
        const string expected = """
                                using System.Text;

                                class C
                                {
                                    void M(StringBuilder b)
                                    {
                                        b.Append(1)
                                #if DEBUG
                                            .Append(2)
                                #endif
                                            ;

                                        var s = new StringBuilder().Append(1)
                                #if DEBUG
                                            .Append(2)
                                #endif
                                            ;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the directive side in the build that defines the group's symbol: the input is not refused, and the <c>;</c>
    /// keeps its line below the <c>#endif</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-051")]
    public void SemicolonBehindAnActiveConditionalGroupKeepsItsLine()
    {
        var input = WrapInMethod("        x = 1\n#if DEBUG\n            + 1\n#endif\n            ;");
        var parseOptions = CSharpParseOptions.Default.WithPreprocessorSymbols("DEBUG");

        AssertSupported(input, parseOptions);
        AssertLineBreakIsKept(input, "#endif", ";", parseOptions);
    }

    /// <summary>
    /// Verifies the directive side for a <c>#pragma</c> pair that closes in front of a statement's <c>;</c>: the input is not
    /// refused, and the <c>;</c> keeps its line below the directive
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-051")]
    public void SemicolonBehindAPragmaPairKeepsItsLine()
    {
        var input = WrapInMethod("        Use(1)\n#pragma warning disable CS0618\n#pragma warning restore CS0618\n            ;");

        AssertSupported(input);
        AssertLineBreakIsKept(input, "#pragma warning restore CS0618", ";");
    }

    /// <summary>
    /// Verifies every statement that ends in a <c>;</c> of its own: the <c>;</c> joins the line of the token in front of it
    /// </summary>
    /// <param name="statement">The statement with the line break in front of its <c>;</c></param>
    /// <param name="joined">The joined statement</param>
    [TestMethod]
    [Requirement("FMT-BREAK-051")]
    [DataRow("        Use(1)\n            ;", "        Use(1);", DisplayName = "Expression statement")]
    [DataRow("        x = 1\n            ;", "        x = 1;", DisplayName = "Assignment")]
    [DataRow("        var v = 1\n            ;", "        var v = 1;", DisplayName = "Local declaration")]
    [DataRow("        using var e = d\n            ;", "        using var e = d;", DisplayName = "Using declaration")]
    [DataRow("        return\n            ;", "        return;", DisplayName = "Return without an expression")]
    [DataRow("        throw new Exception()\n            ;", "        throw new Exception();", DisplayName = "Throw statement")]
    [DataRow("        try\n        {\n        }\n        catch\n        {\n            throw\n                ;\n        }", "        try\n        {\n        }\n        catch\n        {\n            throw;\n        }", DisplayName = "Rethrow")]
    [DataRow("        while (x > 0)\n        {\n            break\n                ;\n        }", "        while (x > 0)\n        {\n            break;\n        }", DisplayName = "Break")]
    [DataRow("        while (x > 0)\n        {\n            continue\n                ;\n        }", "        while (x > 0)\n        {\n            continue;\n        }", DisplayName = "Continue")]
    [DataRow("        do\n        {\n        }\n        while (x > 0)\n            ;", "        do\n        {\n        }\n        while (x > 0);", DisplayName = "Do statement")]
    public void SemicolonOfEveryStatementJoins(string statement, string joined)
    {
        AssertRuleResult(WrapInMethod(statement), WrapInMethod(joined));
    }

    /// <summary>
    /// Verifies that the <c>;</c> of a statement joins the line of the token in front of it across a blank line and behind the closing brace of
    /// a lambda's block and of an initializer
    /// </summary>
    /// <param name="statement">The statement with the line break in front of its <c>;</c></param>
    /// <param name="joined">The joined statement</param>
    [TestMethod]
    [Requirement("FMT-BREAK-051")]
    [DataRow("        x = 1\n\n            ;", "        x = 1;", DisplayName = "Across a blank line")]
    [DataRow("        Action f = () =>\n        {\n        }\n        ;", "        Action f = () =>\n                   {\n                   };", DisplayName = "Behind the closing brace of a lambda's block")]
    [DataRow("        var l = new List<int>\n                {\n                    1\n                }\n                ;", "        var l = new List<int>\n                {\n                    1\n                };", DisplayName = "Behind the closing brace of an initializer")]
    public void SemicolonBehindABlankLineOrAClosingBraceJoins(string statement, string joined)
    {
        AssertRuleResult(WrapInMethod(statement), WrapInMethod(joined));
    }

    /// <summary>
    /// Verifies the <c>;</c> of the statements of an iterator and of a value-returning method: <c>yield return</c>,
    /// <c>yield break</c>, and <c>return</c> with an expression join their <c>;</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-051")]
    public void SemicolonOfYieldAndReturnStatementsJoins()
    {
        // Arrange
        const string input = """
                             using System.Collections.Generic;

                             class C
                             {
                                 IEnumerable<int> M(int x)
                                 {
                                     yield return x
                                         ;
                                     yield break
                                         ;
                                 }

                                 int N(int x)
                                 {
                                     return x
                                         ;
                                 }
                             }
                             """;
        const string expected = """
                                using System.Collections.Generic;

                                class C
                                {
                                    IEnumerable<int> M(int x)
                                    {
                                        yield return x;
                                        yield break;
                                    }

                                    int N(int x)
                                    {
                                        return x;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the <c>;</c> of an expression body the formatter converts into a block: it becomes the <c>;</c> of the created
    /// statement, which joins the line of the expression, for a method and a local function alike
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-051")]
    public void SemicolonOfAConvertedExpressionBodyJoinsTheCreatedStatement()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int M()
                                     => 1
                                     ;

                                 void N()
                                 {
                                     int L() => 2
                                         ;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int M()
                                    {
                                        return 1;
                                    }

                                    void N()
                                    {
                                        int L()
                                        {
                                            return 2;
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the <c>;</c> of a <c>goto</c> statement, a <c>goto case</c>, and a <c>goto default</c> inside a switch section
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-051")]
    public void SemicolonOfGotoStatementsInsideASwitchSectionJoins()
    {
        // Arrange
        var input = WrapInMethod("        switch (x)\n        {\n            case 1:\n                goto case 2\n                    ;\n            case 2:\n                goto default\n                    ;\n            default:\n                goto End\n                    ;\n        }\n\n    End:\n        return;");
        var expected = WrapInMethod("        switch (x)\n        {\n            case 1:\n                goto case 2;\n            case 2:\n                goto default;\n            default:\n                goto End;\n        }\n\n        End:\n        return;");

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies a statement at the top level of a file: its <c>;</c> joins as inside a block
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-051")]
    public void SemicolonOfATopLevelStatementJoins()
    {
        // Arrange
        const string input = """
                             System.Console.WriteLine(1)
                                 ;
                             """;
        const string expected = """
                                System.Console.WriteLine(1);
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the other side: the <c>;</c> of an embedded empty statement is the whole statement and keeps its line, inside the
    /// braces the body gets
    /// </summary>
    /// <param name="header">The header of the statement whose embedded statement is empty</param>
    [TestMethod]
    [Requirement("FMT-BREAK-051")]
    [DataRow("while (x > 0)", DisplayName = "While")]
    [DataRow("for (;;)", DisplayName = "For")]
    [DataRow("foreach (var y in a)", DisplayName = "Foreach")]
    [DataRow("lock (o)", DisplayName = "Lock")]
    public void SemicolonOfAnEmbeddedEmptyStatementKeepsItsLine(string header)
    {
        AssertRuleResult(WrapInMethod($"        {header}\n            ;"), WrapInMethod($"        {header}\n        {{\n            ;\n        }}"));
    }

    /// <summary>
    /// Verifies the other side: the <c>;</c> of an empty statement behind a label is the whole statement and keeps its line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-051")]
    public void SemicolonOfALabeledEmptyStatementKeepsItsLine()
    {
        AssertLineBreakIsKept(WrapInMethod("    L:\n        ;"), "L:", ";");
    }

    /// <summary>
    /// Verifies the other side: a <c>;</c> of a <c>for</c> header separates its parts and ends no statement, so the line break
    /// in front of it is joined with every other one of the header, one behind it included
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-099")]
    [Requirement("FMT-BREAK-051")]
    public void SemicolonOfAForHeaderIsNotAStatementsSemicolon()
    {
        AssertRuleResult(WrapInMethod("        for (var i = 0\n            ;\n            i < 3; i++)\n        {\n        }"),
                         WrapInMethod("        for (var i = 0; i < 3; i++)\n        {\n        }"));
    }

    /// <summary>
    /// Wraps statements in a method of a class, with the parameters and helpers the statements use
    /// </summary>
    /// <param name="statements">The statements, indented by eight spaces</param>
    /// <returns>The source text</returns>
    private static string WrapInMethod(string statements)
    {
        return $"using System;\nusing System.Collections.Generic;\n\nclass C\n{{\n    void M(int x, int[] a, object o, IDisposable d)\n    {{\n{statements}\n    }}\n\n    void Use(object value)\n    {{\n    }}\n}}";
    }

    #endregion // Methods
}