using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.Structural;

/// <summary>
/// Full-pipeline tests for the semicolon behind the closing brace of an extension block with a conditional directive in the
/// leading trivia of its first token: it stays, and the same directive in front of any other declaration does not keep the
/// semicolon, under LF and CRLF line endings and stable on a second pass
/// </summary>
[TestClass]
public class DeclarationClosingBraceSemicolonExtensionBlockTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies the example of FMT-STRUCT-031 for an extension block below a conditional directive, parsed without a symbol
    /// <c>X</c>: the build that defines <c>X</c> reads the block as the end of an object creation, so the semicolon stays and
    /// the input is left unchanged
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    public void SpecificationExampleOfExtensionBlockBelowAConditionalDirectiveKeepsTheSemicolon()
    {
        const string input = """
                             class @extension
                             {
                                 public @extension(object c)
                                 {
                                 }
                             }

                             static class S
                             {
                             #if X
                                 static object C = null;
                                 static object _o = new
                             #endif
                                 extension(C)
                                 {
                                 };
                             }

                             class C
                             {
                                 int _x;
                             }
                             """;

        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies the other side of the example, parsed without a symbol <c>X</c>: a member between the conditional group and
    /// the block, and a directive of no conditional group in front of it, do not keep the semicolon
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    public void SpecificationExampleOfExtensionBlocksNotBelowAConditionalDirectiveLosesTheSemicolon()
    {
        const string input = """
                             static class T
                             {
                             #if X
                                 static int _a;
                             #endif
                                 static int _b;

                                 extension(C)
                                 {
                                 };

                             #pragma warning disable CS0169
                                 extension(D)
                                 {
                                 };
                             }

                             class C
                             {
                                 int _x;
                             }

                             class D
                             {
                                 int _x;
                             }
                             """;
        const string expected = """
                                static class T
                                {
                                #if X
                                    static int _a;
                                #endif
                                    static int _b;

                                    extension(C)
                                    {
                                    }

                                #pragma warning disable CS0169
                                    extension(D)
                                    {
                                    }
                                }

                                class C
                                {
                                    int _x;
                                }

                                class D
                                {
                                    int _x;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies every conditional directive in the leading trivia of the first token of an extension block, parsed without
    /// symbols <c>X</c> and <c>Y</c>, whatever the branches hold: the semicolon stays and the input is left unchanged
    /// </summary>
    /// <param name="input">The extension block with the kept semicolon, already laid out</param>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    [DataRow("static class S\n{\n#if !X\n    extension(int i)\n    {\n        public int P => i;\n    };\n#endif\n}", DisplayName = "if")]
    [DataRow("static class S\n{\n#if X\n#endif\n    extension(int i)\n    {\n        public int P => i;\n    };\n}", DisplayName = "endif of an empty group")]
    [DataRow("static class S\n{\n#if X\n    int _a;\n#else\n    extension(int i)\n    {\n        public int P => i;\n    };\n#endif\n}", DisplayName = "else")]
    [DataRow("static class S\n{\n#if X\n    int _a;\n#elif !Y\n    extension(int i)\n    {\n        public int P => i;\n    };\n#endif\n}", DisplayName = "elif")]
    [DataRow("static class S\n{\n#if X\n#endif\n#pragma warning disable CS0169\n    extension(int i)\n    {\n        public int P => i;\n    }\n    ;\n}", DisplayName = "pragma between the group and the block, semicolon on a line of its own")]
    [DataRow("static class S\n{\n#if X\n#endif\n    [System.Obsolete]\n    extension(int i)\n    {\n        public int P => i;\n    };\n}", DisplayName = "attribute list")]
    public void ConditionalDirectiveInFrontOfAnExtensionBlockKeepsTheSemicolon(string input)
    {
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies the other side, parsed without a symbol <c>X</c>: a conditional directive in front of a record, a union, the
    /// class around an extension block, or another extension block does not keep the semicolon
    /// </summary>
    /// <param name="input">The declaration with the semicolon</param>
    /// <param name="expected">The same declaration without it</param>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    [DataRow("#if X\n#endif\nrecord R(int A)\n{\n    int _x;\n};",
             "#if X\n#endif\nrecord R(int A)\n{\n    int _x;\n}",
             DisplayName = "record")]
    [DataRow("#if X\n#endif\nunion U(int, string)\n{\n    public int P => 1;\n};",
             "#if X\n#endif\nunion U(int, string)\n{\n    public int P => 1;\n}",
             DisplayName = "union")]
    [DataRow("#if X\n#endif\nstatic class S\n{\n    extension(int i)\n    {\n        public int P => i;\n    };\n}",
             "#if X\n#endif\nstatic class S\n{\n    extension(int i)\n    {\n        public int P => i;\n    }\n}",
             DisplayName = "extension block in a class below the group")]
    [DataRow("static class S\n{\n#if X\n    int _a;\n#endif\n    extension(int i)\n    {\n        public int P => i;\n    };\n\n    extension(string s)\n    {\n        public int Q => 1;\n    };\n}",
             "static class S\n{\n#if X\n    int _a;\n#endif\n    extension(int i)\n    {\n        public int P => i;\n    };\n\n    extension(string s)\n    {\n        public int Q => 1;\n    }\n}",
             DisplayName = "second block below the group")]
    public void ConditionalDirectiveInFrontOfAnotherDeclarationLosesTheSemicolon(string input, string expected)
    {
        AssertRuleResult(input, expected);
    }

    #endregion // Tests
}