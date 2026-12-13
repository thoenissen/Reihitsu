using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer"/> and <see cref="RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineCodeFixProvider"/>
/// /// where another build configuration can read a semicolon behind a closing brace in the declaration the fix formats or behind it
/// </summary>
[TestClass]
public class RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnotherBuildTests : BatchCodeFixTestsBase<RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer, RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the specification example of a nested class's semicolon that another build reads as the end of the
    /// declaration in disabled text, parsed without a symbol <c>X</c>: the fix keeps that semicolon, in the column of the
    /// nested class's closing brace
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-005")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifySpecificationExampleOfKeptSemicolonOfANestedClassIsFixed(string endOfLine)
    {
        const string testData = """
                                class C<T> {|RH5110:where|} T : class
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
        const string fixedData = """
                                 class C<T>
                                     where T : class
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
    /// Verifies the example of FMT-STRUCT-018 for an empty class the fix formats alone, parsed without a symbol <c>X</c>: the
    /// disabled text behind its closing brace lies outside the formatted class and keeps the braces, as formatting the whole
    /// document keeps them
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
                                class C<T> {|RH5110:where|} T : class
                                {
                                }
                                #if X
                                ;
                                #endif
                                """;
        const string fixedData = """
                                 class C<T>
                                     where T : class
                                 {
                                 }
                                 #if X
                                 ;
                                 #endif
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a nested empty class followed by disabled text that holds a semicolon, inside the class the fix formats,
    /// keeps its braces, parsed without a symbol <c>X</c>
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-STRUCT-018")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyNestedEmptyClassFollowedByDisabledTextKeepsItsBracesInTheFix(string endOfLine)
    {
        const string testData = """
                                class C<T> {|RH5110:where|} T : class
                                {
                                    class E
                                    {
                                    }
                                #if X
                                    ;
                                #endif
                                }
                                """;
        const string fixedData = """
                                 class C<T>
                                     where T : class
                                 {
                                     class E
                                     {
                                     }
                                 #if X
                                     ;
                                 #endif
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix keeps the semicolon of a nested class whose body holds a conditional directive, parsed without a
    /// symbol <c>DEBUG</c>, in the column of the nested class's closing brace (FMT-STRUCT-031)
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifySemicolonOfANestedClassWithADirectiveInsideStaysInTheFix(string endOfLine)
    {
        const string testData = """
                                class C<T> {|RH5110:where|} T : class
                                {
                                    class A
                                    {
                                #if DEBUG
                                        int _x;
                                #endif
                                    }
                                    ;
                                }
                                """;
        const string fixedData = """
                                 class C<T>
                                     where T : class
                                 {
                                     class A
                                     {
                                 #if DEBUG
                                         int _x;
                                 #endif
                                     }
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
                                class C<T> {|RH5110:where|} T : class
                                {
                                #if DEBUG
                                    T _x;
                                #endif
                                };
                                """;
        const string fixedData = """
                                 class C<T>
                                     where T : class
                                 {
                                 #if DEBUG
                                     T _x;
                                 #endif
                                 };
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                class C<T> {|#0:where|} T : class
                                {
                                }
                                #if X
                                ;
                                #endif
                                class D<T> {|#1:where|} T : class
                                {
                                }
                                #if X
                                ;
                                #endif
                                """;
        const string fixedCode = """
                                 class C<T>
                                     where T : class
                                 {
                                 }
                                 #if X
                                 ;
                                 #endif
                                 class D<T>
                                     where T : class
                                 {
                                 }
                                 #if X
                                 ;
                                 #endif
                                 """;

        // Each empty class is followed by disabled text that holds a semicolon, so each fix keeps the braces it formats
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}