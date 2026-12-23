using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.Structural;

/// <summary>
/// Full-pipeline tests for an empty type behind whose closing brace another build configuration can read a semicolon: it
/// keeps its braces where FMT-STRUCT-031 keeps the semicolon and where disabled text lies between the closing brace and the
/// next token that stays, under LF and CRLF line endings and stable on a second pass
/// </summary>
[TestClass]
public class EmptyTypeDeclarationAnotherBuildTests : FormatterTestsBase
{
    #region Fields

    /// <summary>
    /// The parse options of C# 15, the version that introduces union declarations
    /// </summary>
    private static readonly CSharpParseOptions _cSharp15 = CSharpParseOptions.Default.WithLanguageVersion(LanguageVersion.CSharp15);

    #endregion // Fields

    #region Tests

    /// <summary>
    /// Verifies the example of FMT-STRUCT-018 for a semicolon another build reads behind the closing brace, parsed without a
    /// symbol <c>X</c>: <c>A</c>, <c>B</c>, <c>E</c>, and the nested <c>H</c> keep the semicolon FMT-STRUCT-031 keeps, and the
    /// disabled text behind the brace of <c>C</c> holds a semicolon, so every type keeps its braces and the input is left
    /// unchanged
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-018")]
    public void SpecificationExampleOfEmptyTypesAnotherBuildReadsASemicolonBehindKeepTheirBraces()
    {
        const string input = """
                             class A
                             {
                             }
                             #if X
                             ;
                             #else
                             ;
                             #endif

                             class B
                             {
                             }
                             #if X
                             class D
                             #endif
                             ;

                             #if X
                             class F
                             #else
                             class E
                             {
                             }
                             #endif
                             ;

                             class G
                             {
                             #if X
                                 int _x = 1
                             #else
                                 class H
                                 {
                                 }
                             #endif
                                 ;
                             }

                             class C
                             {
                             }
                             #if X
                             ;
                             #endif
                             """;

        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies the example of FMT-STRUCT-018 for the next token that stays, parsed without a symbol <c>X</c>: FMT-STRUCT-031
    /// removes both semicolons in the groups of <c>#if !X</c>; no disabled text lies between the brace of <c>A</c> and
    /// <c>class B</c>, so <c>A</c> is converted, while the disabled text of <c>#if X</c> behind the removed semicolon of
    /// <c>B</c> keeps its braces
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-018")]
    public void SpecificationExampleOfTheNextTokenThatStays()
    {
        const string input = """
                             class A
                             {
                             }
                             #if !X
                             ;
                             #endif

                             class B
                             {
                             }
                             #if !X
                             ;
                             #endif
                             #if X
                             ;
                             #endif
                             """;
        const string expected = """
                                class A;

                                #if !X
                                #endif

                                class B
                                {
                                }
                                #if !X
                                #endif
                                #if X
                                ;
                                #endif
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the issue's first input parsed with the symbol <c>X</c>, as a code fix in a build that defines it sees the
    /// text: FMT-STRUCT-031 keeps the semicolon of the branch of <c>#if X</c>, so the empty class keeps its braces and the
    /// input is left unchanged, as it is parsed without the symbol
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-018")]
    public void EmptyClassKeepsItsBracesInFrontOfAGroupWithAnElseParsedWithTheSymbol()
    {
        const string input = """
                             class B
                             {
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
    /// Verifies that every empty type kind the conversion handles keeps its braces where disabled text behind its closing
    /// brace holds a semicolon and no semicolon token follows the brace, and where FMT-STRUCT-031 keeps the semicolon behind it
    /// </summary>
    /// <param name="input">The empty type with what follows its closing brace</param>
    [TestMethod]
    [Requirement("FMT-STRUCT-018")]
    [DataRow("struct S\n{\n}\n#if X\n;\n#endif", DisplayName = "struct, disabled text")]
    [DataRow("interface I\n{\n}\n#if X\n;\n#endif", DisplayName = "interface, disabled text")]
    [DataRow("record R(int A)\n{\n}\n#if X\n;\n#endif", DisplayName = "record, disabled text")]
    [DataRow("record struct T(int A)\n{\n}\n#if X\n;\n#endif", DisplayName = "record struct, disabled text")]
    [DataRow("struct S\n{\n}\n#if X\n;\n#else\n;\n#endif", DisplayName = "struct, kept semicolon")]
    [DataRow("record R(int A)\n{\n}\n#if X\nclass D\n#endif\n;", DisplayName = "record, kept semicolon")]
    public void EveryEmptyTypeKindAnotherBuildReadsASemicolonBehindKeepsItsBraces(string input)
    {
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that an empty union declaration keeps its braces where disabled text behind its closing brace holds a
    /// semicolon, under C# 15
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-018")]
    public void EmptyUnionDeclarationFollowedByDisabledTextKeepsItsBraces()
    {
        const string input = """
                             union U(int, string)
                             {
                             }
                             #if X
                             ;
                             #endif
                             """;

        AssertRuleResult(input, null, _cSharp15);
    }

    /// <summary>
    /// Verifies that disabled text behind the closing brace keeps the braces also where the other build compiles a declaration
    /// there rather than a semicolon: no disabled text is read, so the input is left unchanged
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-018")]
    public void DisabledDeclarationBehindTheClosingBraceKeepsTheBraces()
    {
        const string input = """
                             class E
                             {
                             }
                             #if DEBUG
                             class F
                             {
                                 int _x;
                             }
                             #endif
                             """;

        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a nested empty class keeps its braces where disabled text behind its closing brace holds a semicolon and
    /// the next token is the closing brace of the containing class
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-018")]
    public void NestedEmptyClassFollowedByDisabledTextInFrontOfTheContainingBraceKeepsItsBraces()
    {
        const string input = """
                             class O
                             {
                                 class I
                                 {
                                 }
                             #if X
                                 ;
                             #endif
                             }
                             """;

        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies the example of FMT-STRUCT-018 for a conditional group between the attribute lists, parsed without a symbol
    /// <c>X</c>: the group stands inside the declaration, so FMT-STRUCT-031 keeps the semicolon, and the braces stay although
    /// nothing in the body keeps them; the input is left unchanged
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-018")]
    public void SpecificationExampleOfAConditionalGroupBetweenTheAttributeListsKeepsTheBraces()
    {
        const string input = """
                             [System.Obsolete]
                             #if !X
                             [System.Serializable]
                             #endif
                             class E
                             {
                             }
                             ;
                             """;

        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies the other side of the disabled-text case of FMT-STRUCT-018: a conditional group without disabled text behind
    /// the closing brace, with no semicolon behind it, does not keep the braces, and the empty class is converted
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-018")]
    public void GroupWithoutDisabledTextBehindTheClosingBraceDoesNotKeepTheBraces()
    {
        const string input = """
                             class E
                             {
                             }
                             #if X
                             #endif
                             class G;
                             """;
        const string expected = """
                                class E;

                                #if X
                                #endif

                                class G;
                                """;

        AssertRuleResult(input, expected);
    }

    #endregion // Tests
}