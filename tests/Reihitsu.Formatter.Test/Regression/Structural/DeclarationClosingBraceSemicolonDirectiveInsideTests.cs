using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.Structural;

/// <summary>
/// Full-pipeline tests for the semicolon behind the closing brace of a declaration that holds a conditional directive behind
/// its first token: it stays, and a directive in front of the first token or one of no conditional group does not keep it,
/// under LF and CRLF line endings and stable on a second pass
/// </summary>
[TestClass]
public class DeclarationClosingBraceSemicolonDirectiveInsideTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies the example of FMT-STRUCT-031 for a conditional directive inside the declaration, parsed without a symbol
    /// <c>X</c>: the build that defines <c>X</c> reads the closing brace of <c>A</c> and the empty <c>D</c> as the end of a field
    /// initializer, the one of <c>B</c> as the end of a lambda body, and the one of <c>C</c> as the end of a lambda body in
    /// another class, and <c>E</c> keeps its semicolon on the brace's line, so the input is left unchanged
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    public void SpecificationExampleOfConditionalDirectiveInsideTheDeclarationKeepsTheSemicolon()
    {
        const string input = """
                             class A
                             {
                                 int _x;
                             #if X
                                 int[] _a =
                                 {
                             #endif
                             }
                             ;

                             #if X
                             }
                             #endif

                             class B
                             {
                             #if X
                                 void M()
                                 {
                                     System.Action a = () =>
                                     {
                             #endif
                                 int _y;
                             }
                             ;

                             #if X
                                 }
                             }
                             #endif

                             #if X
                             class Outer
                             {
                                 void M()
                                 {
                                     System.Action a = () =>
                             #else
                             class C
                             #endif
                             {
                                 int _y;
                             }
                             ;

                             #if X
                                 }
                             }
                             #endif

                             class D
                             {
                             #if X
                                 int[] _a =
                                 {
                             #endif
                             }
                             ;

                             #if X
                             }
                             #endif

                             class E
                             {
                             #if DEBUG
                                 int _x;
                             #endif
                             };
                             """;

        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies the example of FMT-STRUCT-031 for the other side of the declaration condition, parsed without a symbol
    /// <c>X</c>: the <c>#if</c> in front of <c>A</c> stands in the leading trivia of the declaration's first token, and the
    /// <c>#pragma</c> directives inside <c>B</c> belong to no conditional group, so both semicolons go
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    public void SpecificationExampleOfDirectiveInFrontOfTheFirstTokenOrOfNoGroupLosesTheSemicolon()
    {
        const string input = """
                             #if !X
                             [System.Obsolete]
                             class A
                             {
                                 int _x;
                             }
                             ;
                             #endif

                             class B
                             {
                             #pragma warning disable CS0169
                                 int _x;
                             #pragma warning restore CS0169
                             }
                             ;
                             """;
        const string expected = """
                                #if !X
                                [System.Obsolete]
                                class A
                                {
                                    int _x;
                                }
                                #endif

                                class B
                                {
                                #pragma warning disable CS0169
                                    int _x;
                                #pragma warning restore CS0169
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the cells of the declaration condition of FMT-STRUCT-031 for a group that reaches out of the declaration, each on its own and
    /// parsed without the symbol <c>X</c>: a conditional directive in the trivia of the closing brace, of a member, or of the opening brace
    /// keeps the semicolon; the input is left unchanged
    /// </summary>
    /// <param name="input">The declaration with the kept semicolon, already laid out</param>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    [DataRow("class A\n{\n    int _x;\n#if X\n    int[] _a =\n    {\n#endif\n}\n;\n#if X\n}\n#endif", DisplayName = "closing brace's trivia, a group that opens an initializer in disabled text")]
    [DataRow("class B\n{\n#if X\n    void M()\n    {\n        System.Action a = () =>\n        {\n#endif\n    int _y;\n}\n;\n#if X\n    }\n}\n#endif", DisplayName = "member's trivia, a group that opens a lambda body in disabled text")]
    [DataRow("#if X\nclass Outer\n{\n    void M()\n    {\n        System.Action a = () =>\n#else\nclass C\n#endif\n{\n    int _y;\n}\n;\n#if X\n    }\n}\n#endif", DisplayName = "opening brace's trivia, another build's lambda body")]
    [DataRow("class D\n{\n#if X\n    int[] _a =\n    {\n#endif\n}\n;\n#if X\n}\n#endif", DisplayName = "empty type, closing brace's trivia")]
    public void ConditionalGroupThatReachesOutOfTheDeclarationKeepsTheSemicolon(string input)
    {
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies the cells of the declaration condition of FMT-STRUCT-031 for a group that is balanced inside the declaration, each on its own
    /// and parsed without symbols <c>X</c>, <c>Y</c>, and <c>DEBUG</c>: a conditional directive in the trivia of a member, of the closing
    /// brace, of an attribute list behind the first one, or of a token in a member's body keeps the semicolon, with or without disabled text,
    /// and whether the semicolon stands on a line of its own or on the brace's line; the input is left unchanged
    /// </summary>
    /// <param name="input">The declaration with the kept semicolon, already laid out</param>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    [DataRow("class A\n{\n    int _y;\n#if X\n    int _x;\n#endif\n}\n;", DisplayName = "balanced group with disabled text")]
    [DataRow("class A\n{\n#if !X\n    int _x;\n#endif\n}\n;", DisplayName = "balanced group without disabled text")]
    [DataRow("class A\n{\n#if X\n    int _x;\n#else\n    int _y;\n#endif\n}\n;", DisplayName = "group with an else")]
    [DataRow("class A\n{\n#if !X\n    int _x;\n#elif Y\n    int _y;\n#endif\n}\n;", DisplayName = "group with an elif")]
    [DataRow("[System.Obsolete]\n#if !X\n[System.Serializable]\n#endif\nclass A\n{\n    int _x;\n}\n;", DisplayName = "attribute list's trivia")]
    [DataRow("class A\n{\n    void M()\n    {\n#if !X\n        M();\n#endif\n    }\n}\n;", DisplayName = "trivia of a token in a member's body")]
    [DataRow("class A\n{\n#if DEBUG\n    int _x;\n#endif\n};", DisplayName = "semicolon on the brace's line")]
    [DataRow("class E\n{\n#if DEBUG\n#endif\n}\n;", DisplayName = "empty type, balanced group without disabled text")]
    public void BalancedConditionalGroupInsideTheDeclarationKeepsTheSemicolon(string input)
    {
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a conditional directive inside the declaration keeps the semicolon behind the closing brace of a struct, a
    /// record, an interface, an enum, a block-scoped namespace, and an extension block, parsed without symbols <c>X</c> and
    /// <c>DEBUG</c>; the input is left unchanged
    /// </summary>
    /// <param name="input">The declaration with the kept semicolon, already laid out</param>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    [DataRow("struct S\n{\n#if !X\n    int _x;\n#endif\n}\n;", DisplayName = "struct")]
    [DataRow("record R(int A)\n{\n#if !X\n    int _x;\n#endif\n}\n;", DisplayName = "record")]
    [DataRow("interface I\n{\n#if !X\n    void M();\n#endif\n}\n;", DisplayName = "interface")]
    [DataRow("enum E\n{\n#if X\n    B,\n#endif\n    A\n}\n;", DisplayName = "enum")]
    [DataRow("namespace N\n{\n#if !X\n    class D\n    {\n        int _x;\n    }\n#endif\n}\n;", DisplayName = "block-scoped namespace")]
    [DataRow("static class S\n{\n    extension(int i)\n    {\n#if !X\n        public int M()\n        {\n            return i;\n        }\n#endif\n    }\n    ;\n}", DisplayName = "extension block")]
    public void ConditionalDirectiveInsideEveryDeclarationKindKeepsTheSemicolon(string input)
    {
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies the other side of the declaration condition without attribute lists and for directives of no conditional
    /// group, parsed without a symbol <c>X</c>: a group whose <c>#if</c> stands in the leading trivia of the class keyword, the
    /// declaration's first token, and a <c>#region</c> or <c>#nullable</c> directive inside the declaration do not keep the
    /// semicolon
    /// </summary>
    /// <param name="input">The declaration with the semicolon</param>
    /// <param name="expected">The same declaration without it</param>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    [DataRow("#if !X\nclass A\n{\n    int _x;\n}\n;\n#endif",
             "#if !X\nclass A\n{\n    int _x;\n}\n#endif",
             DisplayName = "if in the class keyword's trivia")]
    [DataRow("class A\n{\n    #region R\n\n    int _x;\n\n    #endregion // R\n}\n;",
             "class A\n{\n    #region R\n\n    int _x;\n\n    #endregion // R\n}",
             DisplayName = "region")]
    [DataRow("class A\n{\n#nullable enable\n    string _x;\n#nullable restore\n}\n;",
             "class A\n{\n#nullable enable\n    string _x;\n#nullable restore\n}",
             DisplayName = "nullable")]
    public void DirectiveInFrontOfTheFirstTokenOrOfNoGroupLosesTheSemicolon(string input, string expected)
    {
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies a conditional directive inside a nested class, parsed without a symbol <c>X</c>: it stands inside the nested
    /// class and inside the class that contains it, so both semicolons stay and the input is left unchanged
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    public void ConditionalDirectiveInsideANestedClassKeepsItsSemicolonAndTheContainingClasssSemicolon()
    {
        const string input = """
                             class O
                             {
                                 class I
                                 {
                             #if !X
                                     int _x;
                             #endif
                                 }
                                 ;
                             }
                             ;
                             """;

        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies the other side for a nested class, parsed without a symbol <c>X</c>: the <c>#if</c> in the leading trivia of the
    /// nested class's first token stands in front of it, and the <c>#endif</c> behind its semicolon, so the nested class loses
    /// its semicolon
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    public void ConditionalGroupAroundANestedClassAndItsSemicolonLosesTheSemicolon()
    {
        const string input = """
                             class O
                             {
                             #if !X
                                 class I
                                 {
                                     int _x;
                                 }
                                 ;
                             #endif
                             }
                             """;
        const string expected = """
                                class O
                                {
                                #if !X
                                    class I
                                    {
                                        int _x;
                                    }
                                #endif
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the example of the change that keeps a semicolon for a conditional directive inside the declaration, for a
    /// nested class whose other branch holds no disabled text, parsed without a symbol <c>X</c>: the build that defines
    /// <c>X</c> reads the closing brace of <c>A</c> as the end of the array initializer, so the semicolon stays in the column of
    /// that brace while the rest of the class is laid out
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    public void ConditionalGroupWithoutDisabledTextThatOpensAnInitializerKeepsTheSemicolonOfANestedClass()
    {
        const string input = """
                             class Outer
                             {
                                 int[] _a = new int[]
                                 {
                             #if !X
                                 };

                                 class A
                                 {
                                     int _y;
                             #endif
                                 }
                                 ;
                             }
                             """;
        const string expected = """
                                class Outer
                                {
                                    int[] _a = new int[]
                                               {
                                #if !X
                                               };

                                    class A
                                    {
                                        int _y;
                                #endif
                                    }
                                    ;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies a comment on a line of its own between the closing brace and a semicolon that a conditional directive inside the
    /// declaration keeps: the comment and the semicolon stay, and the comment gets the blank line above it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    public void CommentInFrontOfASemicolonKeptByADirectiveInsideTheDeclarationStays()
    {
        const string input = """
                             class A
                             {
                             #if !X
                                 int _x;
                             #endif
                             }
                             // c
                             ;
                             """;
        const string expected = """
                                class A
                                {
                                #if !X
                                    int _x;
                                #endif
                                }

                                // c
                                ;
                                """;

        AssertRuleResult(input, expected);
    }

    #endregion // Tests
}