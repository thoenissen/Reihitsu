using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Clarity;
using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Clarity;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;
using Reihitsu.Analyzer.Test.Verifiers;

namespace Reihitsu.Analyzer.Test.Clarity;

/// <summary>
/// Test methods for <see cref="RH3108DeclarationsMustNotHaveSemicolonBehindClosingBraceAnalyzer"/> and
/// <see cref="RH3108DeclarationsMustNotHaveSemicolonBehindClosingBraceCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH3108DeclarationsMustNotHaveSemicolonBehindClosingBraceAnalyzerTests : BatchCodeFixTestsBase<RH3108DeclarationsMustNotHaveSemicolonBehindClosingBraceAnalyzer, RH3108DeclarationsMustNotHaveSemicolonBehindClosingBraceCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the example of RH3108-001: the semicolon behind the closing brace of every kind of declaration is reported,
    /// on the semicolon alone, and the fix removes it
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3108-001")]
    [Requirement("RH3108-004")]
    [Requirement("RH3108-005")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecificationExampleOfEveryDeclarationKindIsReportedAndFixed(string endOfLine)
    {
        const string testCode = """
                                namespace N
                                {
                                    class A
                                    {
                                        int _x;
                                    }{|RH3108:;|}

                                    struct S
                                    {
                                        int _x;
                                    }
                                    {|RH3108:;|}

                                    interface I
                                    {
                                        void M();
                                    }{|RH3108:;|}

                                    record R(int P)
                                    {
                                        int _x;
                                    }{|RH3108:;|}

                                    record struct T(int P)
                                    {
                                        int _x;
                                    }{|RH3108:;|}

                                    union U(int, string)
                                    {
                                        public int X => 1;
                                    }{|RH3108:;|}

                                    enum E
                                    {
                                        A
                                    }{|RH3108:;|}

                                    static class X
                                    {
                                        extension(int value)
                                        {
                                            public int Doubled => value * 2;
                                        }{|RH3108:;|}
                                    }
                                }{|RH3108:;|}
                                """;
        const string fixedCode = """
                                 namespace N
                                 {
                                     class A
                                     {
                                         int _x;
                                     }

                                     struct S
                                     {
                                         int _x;
                                     }

                                     interface I
                                     {
                                         void M();
                                     }

                                     record R(int P)
                                     {
                                         int _x;
                                     }

                                     record struct T(int P)
                                     {
                                         int _x;
                                     }

                                     union U(int, string)
                                     {
                                         public int X => 1;
                                     }

                                     enum E
                                     {
                                         A
                                     }

                                     static class X
                                     {
                                         extension(int value)
                                         {
                                             public int Doubled => value * 2;
                                         }
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the example of RH3108-001 for a semicolon in place of the braces and a closing brace without a semicolon:
    /// neither is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3108-001")]
    public async Task SpecificationExampleOfDeclarationsWithoutTheSemicolonIsNotReported()
    {
        const string testCode = """
                                namespace N;

                                class F;

                                record R(int A);

                                union U(int, string);

                                class C
                                {
                                    int _x;
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that the semicolon on a line of its own behind the closing brace is reported for every kind of declaration,
    /// and that the fix removes it with its line
    /// </summary>
    /// <param name="source">The source text with markup for every expected diagnostic</param>
    /// <param name="fixedSource">The expected fixed source text</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3108-001")]
    [Requirement("RH3108-005")]
    [DataRow("class C\n{\n    int _x;\n}\n{|RH3108:;|}",
             "class C\n{\n    int _x;\n}",
             DisplayName = "class")]
    [DataRow("struct S\n{\n    int _x;\n}\n{|RH3108:;|}",
             "struct S\n{\n    int _x;\n}",
             DisplayName = "struct")]
    [DataRow("interface I\n{\n    void M();\n}\n{|RH3108:;|}",
             "interface I\n{\n    void M();\n}",
             DisplayName = "interface")]
    [DataRow("record R(int P)\n{\n    int _x;\n}\n{|RH3108:;|}",
             "record R(int P)\n{\n    int _x;\n}",
             DisplayName = "record")]
    [DataRow("record struct T(int P)\n{\n    int _x;\n}\n{|RH3108:;|}",
             "record struct T(int P)\n{\n    int _x;\n}",
             DisplayName = "record struct")]
    [DataRow("union U(int, string)\n{\n    public int X => 1;\n}\n{|RH3108:;|}",
             "union U(int, string)\n{\n    public int X => 1;\n}",
             DisplayName = "union")]
    [DataRow("enum E\n{\n    A\n}\n{|RH3108:;|}",
             "enum E\n{\n    A\n}",
             DisplayName = "enum")]
    [DataRow("namespace N\n{\n    class C;\n}\n{|RH3108:;|}",
             "namespace N\n{\n    class C;\n}",
             DisplayName = "namespace with braces")]
    [DataRow("static class X\n{\n    extension(int value)\n    {\n        public int Doubled => value * 2;\n    }\n    {|RH3108:;|}\n}",
             "static class X\n{\n    extension(int value)\n    {\n        public int Doubled => value * 2;\n    }\n}",
             DisplayName = "extension block")]
    public async Task SemicolonOnALineOfItsOwnBehindEveryDeclarationKindIsReportedAndFixed(string source, string fixedSource)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
        }
    }

    /// <summary>
    /// Verifies that the semicolons behind the closing braces of a class in a file-scoped namespace and of the class nested
    /// in it are reported, while the semicolon of the namespace is not
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3108-001")]
    [Requirement("RH3108-005")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SemicolonsInAFileScopedNamespaceAreReportedAndTheNamespacesIsNot(string endOfLine)
    {
        const string testCode = """
                                namespace N;

                                class O
                                {
                                    class I
                                    {
                                        int _x;
                                    }{|RH3108:;|}
                                }{|RH3108:;|}
                                """;
        const string fixedCode = """
                                 namespace N;

                                 class O
                                 {
                                     class I
                                     {
                                         int _x;
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that each part of a partial type with a semicolon behind its closing brace gets one diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3108-001")]
    [Requirement("RH3108-004")]
    public async Task EveryPartOfAPartialTypeIsReportedOnce()
    {
        const string testCode = """
                                partial class C
                                {
                                    int _x;
                                }{|#0:;|}

                                partial class C
                                {
                                    int _y;
                                }

                                partial class C
                                {
                                    int _z;
                                }
                                {|#1:;|}
                                """;
        const string fixedCode = """
                                 partial class C
                                 {
                                     int _x;
                                 }

                                 partial class C
                                 {
                                     int _y;
                                 }

                                 partial class C
                                 {
                                     int _z;
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     Diagnostics(RH3108DeclarationsMustNotHaveSemicolonBehindClosingBraceAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies that a class on one line with a member is reported, although another rule reports its braces, and that the
    /// fix removes the semicolon only
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3108-001")]
    [Requirement("RH3108-005")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SemicolonBehindAClassOnOneLineIsReportedAndFixed(string endOfLine)
    {
        const string testCode = """
                                class C { int _x; }{|RH3108:;|}
                                """;
        const string fixedCode = """
                                 class C { int _x; }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a semicolon is not reported where the closing brace of the declaration in front of it is missing
    /// </summary>
    /// <param name="source">The source text, which does not compile</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3108-001")]
    [DataRow("class C\n{\n    int _x;\n;", DisplayName = "class")]
    [DataRow("enum E\n{\n    A\n;", DisplayName = "enum")]
    [DataRow("namespace N\n{\n    class C;\n;", DisplayName = "namespace")]
    public async Task SemicolonWithoutAClosingBraceInFrontOfItIsNotReported(string source)
    {
        await Verify(source, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies the example of RH3108-002: the semicolons behind an empty class and an empty enum are reported whether or not
    /// the C# version lets another rule report the class
    /// </summary>
    /// <param name="languageVersion">Language version of the code</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3108-002")]
    [DataRow(LanguageVersion.CSharp11, DisplayName = "C# 11")]
    [DataRow(LanguageVersion.CSharp12, DisplayName = "C# 12")]
    [DataRow(LanguageVersion.Latest, DisplayName = "Latest")]
    public async Task SpecificationExampleOfEmptyDeclarationsIsReportedInEveryLanguageVersion(LanguageVersion languageVersion)
    {
        const string testCode = """
                                class D
                                {
                                }{|RH3108:;|}

                                enum H
                                {
                                }{|RH3108:;|}
                                """;

        await Verify(testCode, test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(languageVersion)));
    }

    /// <summary>
    /// Verifies the example of RH3108-005 for empty declarations: the fix removes the semicolon and keeps the braces
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3108-002")]
    [Requirement("RH3108-005")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecificationExampleOfEmptyDeclarationsKeepsTheBraces(string endOfLine)
    {
        const string testCode = """
                                class D
                                {
                                }{|RH3108:;|}

                                enum H
                                {
                                }{|RH3108:;|}
                                """;
        const string fixedCode = """
                                 class D
                                 {
                                 }

                                 enum H
                                 {
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix of an empty class and the fix that writes its semicolon declaration give one semicolon
    /// declaration, in either order, and that the result is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3108-002")]
    [Requirement("RH3108-005")]
    public async Task FixesOfAnEmptyClassGiveTheSemicolonDeclarationInEitherOrder()
    {
        const string source = "class D\n{\n};";
        const string withoutSemicolon = "class D\n{\n}";
        const string semicolonDeclaration = "class D;";

        await Verify("class D\n{\n}{|RH3108:;|}", withoutSemicolon);
        await VerifyEmptyClassFix(withoutSemicolon, semicolonDeclaration);

        await VerifyEmptyClassFix(source, semicolonDeclaration);
        await Verify(semicolonDeclaration);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Verifies that RH5412 reports the name of the class <c>D</c> and that its fix gives the expected text
    /// </summary>
    /// <param name="source">The source text without markup</param>
    /// <param name="fixedSource">The expected fixed source text</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyEmptyClassFix(string source, string fixedSource)
    {
        var test = new CSharpCodeFixVerifierTest<RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzer, RH5412EmptyClassesShouldUseSemicolonDeclarationsCodeFixProvider>
                   {
                       TestCode = source.Replace("class D", "class {|RH5412:D|}"),
                       FixedCode = fixedSource,
                       ReferenceAssemblies = TestReferenceAssemblies.Value
                   };

        await test.RunAsync(CancellationToken.None);
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                class O
                                {
                                    class I
                                    {
                                        int _x;
                                    }{|#0:;|}
                                }{|#1:;|}

                                enum E
                                {
                                    A
                                }
                                {|#2:;|}
                                """;
        const string fixedCode = """
                                 class O
                                 {
                                     class I
                                     {
                                         int _x;
                                     }
                                 }

                                 enum E
                                 {
                                     A
                                 }
                                 """;

        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH3108DeclarationsMustNotHaveSemicolonBehindClosingBraceAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    #endregion // BatchCodeFixTestsBase
}