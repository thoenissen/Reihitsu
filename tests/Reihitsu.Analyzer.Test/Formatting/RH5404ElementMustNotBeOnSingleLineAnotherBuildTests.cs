using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5404ElementMustNotBeOnSingleLineAnalyzer"/> and <see cref="RH5404ElementMustNotBeOnSingleLineCodeFixProvider"/>
/// /// where another build configuration can read a semicolon behind a closing brace in the declaration the fix formats or behind it
/// </summary>
[TestClass]
public class RH5404ElementMustNotBeOnSingleLineAnotherBuildTests : BatchCodeFixTestsBase<RH5404ElementMustNotBeOnSingleLineAnalyzer, RH5404ElementMustNotBeOnSingleLineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that the fix of an empty class followed by disabled text that holds a semicolon keeps the braces, parsed
    /// without a symbol <c>X</c>: the disabled text lies outside the formatted class, and the braces stay as formatting the
    /// whole document keeps them (FMT-STRUCT-018)
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-STRUCT-018")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyEmptyClassFollowedByDisabledTextKeepsItsBracesInTheFix(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:E|} { }
                                #if X
                                ;
                                #endif
                                """;
        const string fixedData = """
                                 class E
                                 {
                                 }
                                 #if X
                                 ;
                                 #endif
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix keeps the semicolon of a nested class that another build reads as the end of the declaration in
    /// disabled text, parsed without a symbol <c>X</c>, in the column of the nested class's closing brace (FMT-STRUCT-031)
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyKeptSemicolonOfANestedClassStaysInTheFix(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:C|} { class A
                                    {
                                        int _x;
                                    }
                                #if X
                                    class D
                                #endif
                                    ;
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     class A
                                     {
                                         int _x;
                                     }
                                 #if X
                                     class D
                                 #endif
                                     ;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix keeps the formatted class's own semicolon on its closing brace's line where the class's body holds
    /// a conditional directive and only the brace stands in front of the semicolon, parsed without a symbol <c>DEBUG</c>
    /// (FMT-STRUCT-031)
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyOwnSemicolonOfAClassWithADirectiveInsideStaysInTheFix(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:C|} { int _y;
                                #if DEBUG
                                    int _x;
                                #endif
                                };
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int _y;
                                 #if DEBUG
                                     int _x;
                                 #endif
                                 };
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix keeps the semicolon of an extension block below a conditional directive, parsed without a symbol
    /// <c>X</c>: another build can read the block as the end of an object creation (FMT-STRUCT-031)
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-004")]
    [Requirement("FMT-STRUCT-031")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyOwnSemicolonOfAnExtensionBlockBelowAConditionalDirectiveStaysInTheFix(string endOfLine)
    {
        const string testData = """
                                static class S
                                {
                                #if X
                                    static object C = null;
                                    static object _o = new
                                #endif
                                    {|RH5404:extension|}(C) { public static int P => 1; };
                                }

                                class C
                                {
                                    int _x;
                                }
                                """;
        const string fixedData = """
                                 static class S
                                 {
                                 #if X
                                     static object C = null;
                                     static object _o = new
                                 #endif
                                     extension(C)
                                     {
                                         public static int P => 1;
                                     };
                                 }

                                 class C
                                 {
                                     int _x;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix of a class around an extension block below a conditional directive, parsed without a symbol
    /// <c>X</c>, keeps the block's semicolon where it lays out the block with the class, because one of the block's later lines
    /// would otherwise start left of the class
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-003")]
    [Requirement("FMT-STRUCT-031")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifySemicolonOfALaidOutExtensionBlockBelowAConditionalDirectiveStaysInTheFixOfItsClass(string endOfLine)
    {
        const string testData = """
                                static class {|RH5404:S|} {
                                #if X
                                    static int _a;
                                #endif
                                          extension(C value)
                                    {
                                        public int P => 1;
                                    }; }

                                class C
                                {
                                    int _x;
                                }
                                """;
        const string fixedData = """
                                 static class S
                                 {
                                 #if X
                                     static int _a;
                                 #endif
                                     extension(C value)
                                     {
                                         public int P => 1;
                                     };
                                 }

                                 class C
                                 {
                                     int _x;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                class {|#0:A|} { }
                                #if X
                                ;
                                #endif
                                class {|#1:B|} { }
                                #if X
                                ;
                                #endif
                                """;
        const string fixedCode = """
                                 class A
                                 {
                                 }
                                 #if X
                                 ;
                                 #endif
                                 class B
                                 {
                                 }
                                 #if X
                                 ;
                                 #endif
                                 """;

        // Each empty class is followed by disabled text that holds a semicolon, so each fix keeps the braces it formats
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5404ElementMustNotBeOnSingleLineAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}