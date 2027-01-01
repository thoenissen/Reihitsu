using System;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Clarity;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Clarity;

/// <summary>
/// Test methods for <see cref="RH3108DeclarationsMustNotHaveSemicolonBehindClosingBraceAnalyzer"/> where another build
/// configuration can read the semicolon behind a closing brace differently
/// </summary>
[TestClass]
public class RH3108DeclarationsMustNotHaveSemicolonBehindClosingBraceAnotherBuildTests : AnalyzerTestsBase<RH3108DeclarationsMustNotHaveSemicolonBehindClosingBraceAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies the example of RH3108-003: a conditional directive inside the declaration, other code between the brace and
    /// the semicolon, a branch that ends between them, and a semicolon in each branch keep the semicolon from being reported,
    /// in every build
    /// </summary>
    /// <param name="preprocessorSymbols">Symbols the analyzed build defines, separated by commas</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3108-003")]
    [DataRow("", DisplayName = "no symbol")]
    [DataRow("X", DisplayName = "X")]
    [DataRow("DEBUG", DisplayName = "DEBUG")]
    [DataRow("X,DEBUG", DisplayName = "X and DEBUG")]
    public async Task SpecificationExampleOfSemicolonAnotherBuildReadsDifferentlyIsNotReported(string preprocessorSymbols)
    {
        const string testCode = """
                                class E
                                {
                                #if DEBUG
                                    int _x;
                                #endif
                                    int _y;
                                };

                                class A
                                {
                                    int _x;
                                }
                                #if X
                                class D
                                #endif
                                ;

                                #if X
                                class F
                                #else
                                class Q
                                {
                                    int _x;
                                }
                                #endif
                                ;

                                class W
                                {
                                    int _x;
                                }
                                #if !X
                                ;
                                #else
                                ;
                                #endif
                                """;

        await VerifyWithPreprocessorSymbols(testCode, preprocessorSymbols.Split(',', StringSplitOptions.RemoveEmptyEntries));
    }

    /// <summary>
    /// Verifies the example of RH3108-003 for an extension block below a conditional directive: its semicolon is not reported
    /// in any build
    /// </summary>
    /// <param name="preprocessorSymbols">Symbols the analyzed build defines, separated by commas</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3108-003")]
    [DataRow("", DisplayName = "no symbol")]
    [DataRow("X", DisplayName = "X")]
    [DataRow("DEBUG", DisplayName = "DEBUG")]
    [DataRow("X,DEBUG", DisplayName = "X and DEBUG")]
    public async Task SpecificationExampleOfExtensionBlockBelowAConditionalDirectiveIsNotReported(string preprocessorSymbols)
    {
        const string testCode = """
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

        await VerifyWithPreprocessorSymbols(testCode, preprocessorSymbols.Split(',', StringSplitOptions.RemoveEmptyEntries));
    }

    /// <summary>
    /// Verifies the other side of RH3108-003: a directive that belongs to no conditional group, a conditional directive in
    /// front of the declaration, and one that only the declaration around it holds do not keep the semicolon from being
    /// reported where the symbol <c>X</c> is not defined
    /// </summary>
    /// <param name="preprocessorSymbols">Symbols the analyzed build defines, separated by commas</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3108-003")]
    [DataRow("", DisplayName = "no symbol")]
    [DataRow("DEBUG", DisplayName = "DEBUG")]
    public async Task SpecificationExampleOfDirectivesThatKeepNothingIsReported(string preprocessorSymbols)
    {
        const string testCode = """
                                class P
                                {
                                #pragma warning disable CS0169
                                    int _x;
                                #pragma warning restore CS0169
                                }{|RH3108:;|}

                                #if X
                                public
                                #endif
                                class V
                                {
                                    int _x;
                                }{|RH3108:;|}

                                class O
                                {
                                    class I
                                    {
                                        int _x;
                                    }{|RH3108:;|}

                                #if DEBUG
                                    int _y;
                                #endif
                                };
                                """;

        await VerifyWithPreprocessorSymbols(testCode, preprocessorSymbols.Split(',', StringSplitOptions.RemoveEmptyEntries));
    }

    /// <summary>
    /// Verifies the other side of RH3108-003 for an extension block: a member between the conditional group and the block,
    /// and a directive of no conditional group in front of it, do not keep the semicolon from being reported, in any build
    /// </summary>
    /// <param name="preprocessorSymbols">Symbols the analyzed build defines, separated by commas</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3108-003")]
    [DataRow("", DisplayName = "no symbol")]
    [DataRow("X", DisplayName = "X")]
    [DataRow("DEBUG", DisplayName = "DEBUG")]
    [DataRow("X,DEBUG", DisplayName = "X and DEBUG")]
    public async Task SpecificationExampleOfExtensionBlocksNotBelowAConditionalDirectiveIsReported(string preprocessorSymbols)
    {
        const string testCode = """
                                static class T
                                {
                                #if X
                                    static int _a;
                                #endif
                                    static int _b;

                                    extension(C)
                                    {
                                    }{|RH3108:;|}

                                #pragma warning disable CS0169
                                    extension(D)
                                    {
                                    }{|RH3108:;|}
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

        await VerifyWithPreprocessorSymbols(testCode, preprocessorSymbols.Split(',', StringSplitOptions.RemoveEmptyEntries));
    }

    /// <summary>
    /// Verifies that a conditional directive inside the declaration keeps the semicolon on its own, and for the kinds of
    /// declarations the other tests do not show: the semicolon is not reported where the symbol <c>X</c> is not defined
    /// </summary>
    /// <param name="source">The source text, in which nothing is reported</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3108-003")]
    [DataRow("struct S\n{\n#if !X\n    int _x;\n#endif\n}\n;", DisplayName = "struct, directive inside")]
    [DataRow("enum E\n{\n    A,\n#if X\n    B\n#endif\n};", DisplayName = "enum, directive inside")]
    [DataRow("namespace N\n{\n    class C;\n#if X\n    class D;\n#endif\n};", DisplayName = "namespace, directive inside")]
    [DataRow("static class S\n{\n    extension(int i)\n    {\n#if X\n        public int P => i;\n#endif\n    };\n}", DisplayName = "extension block, directive inside")]
    [DataRow("class E\n{\n#if X\n#endif\n}\n;", DisplayName = "empty class, directive inside")]
    [DataRow("class A\n{\n    int _x;\n#if X\n    int[] _a =\n    {\n#endif\n}\n;\n#if X\n}\n#endif", DisplayName = "group that opens an initializer")]
    public async Task ConditionalDirectiveInsideTheDeclarationKeepsTheSemicolonFromBeingReported(string source)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await Verify(source.Replace("\n", endOfLine));
        }
    }

    /// <summary>
    /// Verifies each condition on the text between the closing brace and the semicolon that keeps the semicolon on its own: the
    /// semicolon is not reported where the symbol <c>X</c> is not defined
    /// </summary>
    /// <param name="source">The source text, in which nothing is reported</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3108-003")]
    [DataRow("enum E\n{\n    A\n}\n#if X\nclass D\n#endif\n;", DisplayName = "enum, disabled text in the gap")]
    [DataRow("namespace N\n{\n}\n#if X\nclass D\n#endif\n;", DisplayName = "namespace, disabled text in the gap")]
    [DataRow("class P\n{\n    int _p;\n}\n\n#if !X\nclass E\n{\n    int _x;\n}\n#endif\n;", DisplayName = "endif in the gap, its if in front")]
    [DataRow("class P\n{\n    int _p;\n}\n\n#if !X\nclass E\n{\n    int _x;\n}\n#else\n#endif\n;", DisplayName = "else in the gap, its if in front")]
    [DataRow("class D\n{\n    int _x;\n}\n#if !X\n;\n#elif Y\n;\n#endif", DisplayName = "if of a group with an elif")]
    public async Task ConditionalDirectiveInFrontOfTheSemicolonKeepsItFromBeingReported(string source)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await Verify(source.Replace("\n", endOfLine));
        }
    }

    /// <summary>
    /// Verifies that a conditional group directly in front of an extension block keeps the semicolon on its own: the semicolon
    /// is not reported where the symbol <c>X</c> is not defined
    /// </summary>
    /// <param name="source">The source text, in which nothing is reported</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3108-003")]
    [DataRow("static class S\n{\n#if X\n#endif\n    extension(int i)\n    {\n        public int P => i;\n    }\n    ;\n}", DisplayName = "extension block below an empty group")]
    [DataRow("static class S\n{\n#if !X\n    extension(int i)\n    {\n        public int P => i;\n    };\n#endif\n}", DisplayName = "extension block in a group of one branch")]
    public async Task ConditionalDirectiveInFrontOfAnExtensionBlockKeepsTheSemicolonFromBeingReported(string source)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await Verify(source.Replace("\n", endOfLine));
        }
    }

    /// <summary>
    /// Verifies the other side of each condition: a directive of no conditional group, a conditional group in front of a
    /// declaration other than an extension block, and a group that no other build reads differently do not keep the semicolon
    /// from being reported where the symbol <c>X</c> is not defined
    /// </summary>
    /// <param name="source">The source text with markup for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3108-003")]
    [DataRow("class C\n{\n    #region R\n\n    int _x;\n\n    #endregion // R\n}{|RH3108:;|}", DisplayName = "region inside")]
    [DataRow("#if !X\nclass C\n{\n    int _x;\n}{|RH3108:;|}\n#endif", DisplayName = "group around the class and its semicolon")]
    [DataRow("#if X\n#endif\nrecord R(int P)\n{\n    int _x;\n}{|RH3108:;|}", DisplayName = "record below a conditional group")]
    [DataRow("#if X\n#endif\nunion U(int, string)\n{\n    public int P => 1;\n}{|RH3108:;|}", DisplayName = "union below a conditional group")]
    [DataRow("#if X\n#endif\nnamespace N\n{\n    class C;\n}{|RH3108:;|}", DisplayName = "namespace below a conditional group")]
    [DataRow("class C\n{\n    int _x;\n}\n#if X\n#endif\n{|RH3108:;|}", DisplayName = "closed group without disabled text in the gap")]
    [DataRow("class C\n{\n    int _x;\n}\n#if !X\n{|RH3108:;|}\n#endif", DisplayName = "group of one branch that the gap opens")]
    [DataRow("class C\n{\n    int _x;\n}\n{|RH3108:;|}\n#if X\nclass D;\n#endif", DisplayName = "disabled text behind the semicolon")]
    public async Task DirectiveThatKeepsNothingLetsTheSemicolonBeReported(string source)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await Verify(source.Replace("\n", endOfLine));
        }
    }

    #endregion // Tests
}