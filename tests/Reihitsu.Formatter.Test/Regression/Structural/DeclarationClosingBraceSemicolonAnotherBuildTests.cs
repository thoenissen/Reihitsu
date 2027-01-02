using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.Structural;

/// <summary>
/// Full-pipeline tests for the semicolon behind the closing brace of a type declaration, an enum, an extension block, or a
/// block-scoped namespace that another build configuration can read differently: it stays, and the gaps that let no other
/// build read it differently still lose it, under LF and CRLF line endings and stable on a second pass
/// </summary>
[TestClass]
public class DeclarationClosingBraceSemicolonAnotherBuildTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies the example of FMT-STRUCT-031 for a semicolon another build reads differently, parsed without a symbol
    /// <c>X</c>: disabled text in the gap that holds the declaration the semicolon ends, disabled text that holds a semicolon of
    /// its own, the <c>#if</c> of a group with an <c>#else</c> behind the semicolon, and an <c>#endif</c> in the gap whose
    /// <c>#if</c> stands in front of the declaration each keep the semicolon, and the input is left unchanged
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    public void SpecificationExampleOfSemicolonAnotherBuildReadsDifferentlyStays()
    {
        const string input = """
                             class A
                             {
                                 int _x;
                             }
                             #if X
                             class D
                             #endif
                             ;

                             class B
                             {
                                 int _x;
                             }
                             #if X
                             ;
                             #else
                             ;
                             #endif

                             class C
                             {
                                 int _x;
                             }
                             #if !X
                             ;
                             #else
                             ;
                             #endif

                             #if X
                             class F
                             #else
                             class E
                             {
                                 int _x;
                             }
                             #endif
                             ;
                             """;

        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies the cells of the conditions of FMT-STRUCT-031 that keep the semicolon, each on its own and without disabled
    /// text in the gap where the condition allows it, parsed without symbols <c>X</c> and <c>Y</c>: an <c>#else</c> or an
    /// <c>#elif</c> in the gap whose <c>#if</c> stands in front of the declaration, an <c>#endif</c> in the gap whose
    /// <c>#if</c> of a group of one branch stands in front of the declaration, and the <c>#if</c> of a group whose
    /// <c>#endif</c> stands behind the semicolon and that has an <c>#else</c> behind an empty first branch or an <c>#elif</c>
    /// </summary>
    /// <param name="input">The declarations with the kept semicolon, already laid out</param>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    [DataRow("class P\n{\n    int _p;\n}\n\n#if !X\nclass E\n{\n    int _x;\n}\n#else\n#endif\n;", DisplayName = "else in the gap, its if in front, empty branch")]
    [DataRow("class P\n{\n    int _p;\n}\n\n#if !X\nclass E\n{\n    int _x;\n}\n#elif Y\n#endif\n;", DisplayName = "elif in the gap, its if in front, empty branch")]
    [DataRow("class P\n{\n    int _p;\n}\n\n#if !X\nclass E\n{\n    int _x;\n}\n#endif\n;", DisplayName = "endif in the gap, its if of one branch in front")]
    [DataRow("class D\n{\n    int _x;\n}\n#if X\n#else\n;\n#endif", DisplayName = "if of a group with an else behind an empty first branch")]
    [DataRow("class D\n{\n    int _x;\n}\n#if !X\n;\n#elif Y\n;\n#endif", DisplayName = "if of a group with an elif")]
    public void ConditionThatKeepsTheSemicolonLeavesTheInputUnchanged(string input)
    {
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies the issue's first input with members, parsed with the symbol <c>X</c>, as a code fix in a build that defines
    /// it sees the text: the semicolon is a token in the branch of <c>#if X</c>, the gap holds the <c>#if</c> of a group with an
    /// <c>#else</c> whose <c>#endif</c> stands behind the semicolon, so the semicolon stays and the input is left unchanged, as
    /// it is parsed without the symbol
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    public void GroupWithAnElseOpenedInTheGapKeepsTheSemicolonParsedWithTheSymbol()
    {
        const string input = """
                             class B
                             {
                                 int _x;
                             }
                             #if X
                             ;
                             #else
                             ;
                             #endif
                             """;

        AssertRuleResult(input, null, CSharpParseOptions.Default.WithPreprocessorSymbols("X"));
    }

    /// <summary>
    /// Verifies the other side of the condition of FMT-STRUCT-031 on a group with an <c>#else</c>: parsed without a symbol
    /// <c>X</c>, a group with an <c>#else</c> that opens and closes in the gap and holds no disabled text lets no other build
    /// read the semicolon differently, so the semicolon goes and the group stays
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    public void GroupWithAnElseThatOpensAndClosesInTheGapWithoutDisabledTextLosesTheSemicolon()
    {
        const string input = """
                             class C
                             {
                                 int _x;
                             }
                             #if X
                             #else
                             #endif
                             ;
                             class D
                             {
                                 int _y;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int _x;
                                }

                                #if X
                                #else
                                #endif

                                class D
                                {
                                    int _y;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that code a conditional directive excludes between the closing brace and the semicolon keeps the semicolon,
    /// also where the condition is <c>false</c>, which no build compiles: no condition is evaluated, so the input is left
    /// unchanged
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    public void DisabledTextOfAnIfFalseGroupBetweenClosingBraceAndSemicolonKeepsTheSemicolon()
    {
        const string input = """
                             class C
                             {
                                 int _x;
                             }
                             #if false
                                 int _y;
                             #endif
                             ;

                             class D
                             {
                                 int _y;
                             }
                             """;

        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that the semicolon another build reads differently stays behind the closing brace of an enum, a block-scoped
    /// namespace, an extension block, a struct, and a record, each with the semicolon in the column of its closing brace's line
    /// </summary>
    /// <param name="input">The declaration with the kept semicolon, already laid out</param>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    [DataRow("enum E\n{\n    A\n}\n#if X\nclass D\n#endif\n;", DisplayName = "enum")]
    [DataRow("namespace N\n{\n}\n#if X\nclass D\n#endif\n;", DisplayName = "block-scoped namespace")]
    [DataRow("static class S\n{\n    extension(int i)\n    {\n        public int M()\n        {\n            return i;\n        }\n    }\n#if X\n    public static int N() => 1\n#endif\n    ;\n}", DisplayName = "extension block")]
    [DataRow("#if X\nstruct F\n#else\nstruct S\n{\n    int _x;\n}\n#endif\n;", DisplayName = "struct, endif in the gap")]
    [DataRow("record R(int A)\n{\n    int _x;\n}\n#if !X\n;\n#else\n;\n#endif", DisplayName = "record, if of a group with an else")]
    public void SemicolonAnotherBuildReadsDifferentlyStaysBehindEveryDeclarationKind(string input)
    {
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies the semicolon another build reads differently behind a class in a file-scoped namespace: it stays in the
    /// column of the class's closing brace
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    public void SemicolonAnotherBuildReadsDifferentlyStaysInAFileScopedNamespace()
    {
        const string input = """
                             namespace N;

                             class A
                             {
                                 int _x;
                             }
                             #if X
                             class D
                             #endif
                             ;
                             """;

        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies a comment next to the directives that keep the semicolon: a comment on a line of its own in front of the
    /// group stays and gets the blank line above it, a block comment behind the closing brace stays on the brace's line, and
    /// the semicolon stays in both
    /// </summary>
    /// <param name="input">The class with the comment, the group, and the semicolon</param>
    /// <param name="expected">The same class formatted</param>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    [DataRow("class A\n{\n    int _x;\n}\n// c\n#if X\nclass D\n#endif\n;",
             "class A\n{\n    int _x;\n}\n\n// c\n#if X\nclass D\n#endif\n;",
             DisplayName = "line comment on a line of its own in front of the group")]
    [DataRow("class A\n{\n    int _x;\n} /* c */\n#if X\nclass D\n#endif\n;",
             "class A\n{\n    int _x;\n} /* c */\n#if X\nclass D\n#endif\n;",
             DisplayName = "block comment behind the closing brace")]
    public void CommentNextToTheDirectivesThatKeepTheSemicolonStays(string input, string expected)
    {
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a declaration behind a kept semicolon on its line starts its own line: the semicolon keeps its line in
    /// the column of the closing brace, and the class behind it follows on the next line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    public void DeclarationBehindAKeptSemicolonOnItsLineStartsItsOwnLine()
    {
        const string input = """
                             class C
                             {
                                 int _x;
                             }
                             #if X
                             class E { }
                             #endif
                             ; class D
                             {
                                 int _y;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int _x;
                                }
                                #if X
                                class E { }
                                #endif
                                ;

                                class D
                                {
                                    int _y;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies a kept semicolon that ends the file: it stays, and the file ends with it whether or not a line break followed
    /// it
    /// </summary>
    /// <param name="input">The class with the semicolon at the end of the file</param>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    [DataRow("class A\n{\n    int _x;\n}\n#if X\nclass B { }\n#endif\n;", DisplayName = "without a final line break")]
    [DataRow("class A\n{\n    int _x;\n}\n#if X\nclass B { }\n#endif\n;\n", DisplayName = "with a final line break")]
    public void KeptSemicolonAtTheEndOfTheFileEndsTheFile(string input)
    {
        AssertRuleResult(input, "class A\n{\n    int _x;\n}\n#if X\nclass B { }\n#endif\n;");
    }

    #endregion // Tests
}