using System;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;
using Reihitsu.Analyzer.Test.Verifiers;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Tests of <see cref="RH5505ClassAttributesMustFollowPlacementRulesAnalyzer"/> and its code fix for an attribute list that shares its line with the
/// code in front of it
/// </summary>
[TestClass]
public class RH5505ClassAttributesMustFollowPlacementRulesListBehindCodeTests : BatchCodeFixTestsBase<RH5505ClassAttributesMustFollowPlacementRulesAnalyzer, RH5505ClassAttributesMustFollowPlacementRulesCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the example that a list behind the opening brace and behind the closing brace of a namespace is reported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-031")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleListBehindTheBracesOfANamespaceIsReported(string endOfLine)
    {
        const string testCode = """
                                namespace N { {|RH5505:[A]|}
                                    class C
                                    {
                                    }
                                }

                                namespace M
                                {
                                } {|RH5505:[A]|}
                                class D
                                {
                                }

                                sealed class A : System.Attribute;
                                """;

        await Verify(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies the example that a list behind the head of a file-scoped namespace is reported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-031")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleListBehindTheHeadOfAFileScopedNamespaceIsReported(string endOfLine)
    {
        const string testCode = """
                                namespace N; {|RH5505:[A]|}
                                class C
                                {
                                }

                                sealed class A : System.Attribute;
                                """;

        await Verify(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies the example that a list behind a top-level statement is reported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-031")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleListBehindATopLevelStatementIsReported(string endOfLine)
    {
        const string testCode = """
                                int i = 0;
                                i++; {|RH5505:[A]|}
                                class C
                                {
                                }

                                sealed class A : System.Attribute;
                                """;

        await Verify(ConvertEndOfLine(testCode, endOfLine), static test => test.TestState.OutputKind = OutputKind.ConsoleApplication);
    }

    /// <summary>
    /// Verifies the example that a list behind an empty top-level statement is reported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-031")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleListBehindAnEmptyTopLevelStatementIsReported(string endOfLine)
    {
        const string testCode = """
                                int i = 0;
                                i++;
                                ; {|RH5505:[A]|}
                                class C
                                {
                                }

                                sealed class A : System.Attribute;
                                """;

        await Verify(ConvertEndOfLine(testCode, endOfLine), static test => test.TestState.OutputKind = OutputKind.ConsoleApplication);
    }

    /// <summary>
    /// Verifies that a list behind an extern alias directive is reported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-031")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task ListBehindAnExternAliasDirectiveIsReported(string endOfLine)
    {
        const string testCode = """
                                extern alias X; {|RH5505:[A]|}
                                class C
                                {
                                }

                                sealed class A : System.Attribute;
                                """;

        await Verify(ConvertEndOfLine(testCode, endOfLine), static test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that the list of a class is reported whatever code ends in front of it on its line, without a space in the gap as well
    /// </summary>
    /// <param name="source">Source with markup for the diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-031")]
    [DataRow("struct S { }; {|RH5505:[A]|}\nclass C;", DisplayName = "Semicolon behind the brace of a type")]
    [DataRow("delegate void D(); {|RH5505:[A]|}\nclass C;", DisplayName = "Delegate")]
    [DataRow("class D\n{\n    int _a; {|RH5505:[A]|}\n    class C;\n}", DisplayName = "Member in front of a nested class")]
    [DataRow("class D { {|RH5505:[A]|}\n    class C;\n}", DisplayName = "Opening brace in front of a nested class")]
    [DataRow("using System;{|RH5505:[A]|}\nclass C;", DisplayName = "No space in the gap")]
    public async Task ListBehindEveryKindOfTokenInFrontIsReported(string source)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await Verify(ConvertEndOfLine($"{source}\n\nsealed class A : System.Attribute;", endOfLine));
        }
    }

    /// <summary>
    /// Verifies the other side of the line condition: a list that a line break separates from the token in front of it is not reported, also
    /// where a comment, a comment with a line break in it, or a directive stands in the gap
    /// </summary>
    /// <param name="gap">The gap between the using directive and the list</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-031")]
    [DataRow("\n", DisplayName = "Line break")]
    [DataRow(" // c\n", DisplayName = "Line comment")]
    [DataRow(" /* a\nb */ ", DisplayName = "Comment with a line break in it")]
    [DataRow("\n#pragma warning disable CS8019\n", DisplayName = "Pragma directive")]
    [DataRow("\n#if NEVER\n[A] class D;\n#endif\n", DisplayName = "Disabled text")]
    public async Task ListOnALaterLineThanTheTokenInFrontIsNotReported(string gap)
    {
        await VerifyInEveryDocumentationMode($"using System;{gap}[A]\nclass C;\n\nsealed class A : System.Attribute;");
    }

    /// <summary>
    /// Verifies the example of the fix behind the braces of a namespace: the list starts at the depth of the class, and the brace stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-032")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleFixBreaksTheLineBehindTheBracesOfANamespace(string endOfLine)
    {
        const string testCode = """
                                namespace N { {|RH5505:[A]|} class C
                                    {
                                    }
                                }

                                namespace M
                                {
                                } {|RH5505:[A]|}
                                class D
                                {
                                }

                                sealed class A : System.Attribute;
                                """;
        const string fixedCode = """
                                 namespace N {
                                     [A]
                                     class C
                                     {
                                     }
                                 }

                                 namespace M
                                 {
                                 }
                                 [A]
                                 class D
                                 {
                                 }

                                 sealed class A : System.Attribute;
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the example of the fix behind a using directive, with the class on the line of its list, and behind a type;
    /// the fix of the first list also separates the type behind it, whose list then starts its line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-026")]
    [Requirement("SHARED-ATTR-032")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleFixGivesTheListsOfTypesALineOfTheirOwn(string endOfLine)
    {
        const string testCode = """
                                using System; {|RH5505:[A]|} class B
                                {
                                } {|RH5505:[A]|}
                                class D
                                {
                                    int _a;
                                }

                                sealed class A : System.Attribute;
                                """;
        const string fixedCode = """
                                 using System;
                                 [A]
                                 class B
                                 {
                                 }
                                 [A]
                                 class D
                                 {
                                     int _a;
                                 }

                                 sealed class A : System.Attribute;
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, endOfLine, 1);
    }

    /// <summary>
    /// Verifies that the fix starts the list and the class behind a top-level statement on lines of their own
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-032")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixBreaksTheLineBehindATopLevelStatement(string endOfLine)
    {
        const string testCode = """
                                int i = 0;
                                i++; {|RH5505:[A]|} class C
                                {
                                }

                                sealed class A : System.Attribute;
                                """;
        const string fixedCode = """
                                 int i = 0;
                                 i++;
                                 [A]
                                 class C
                                 {
                                 }

                                 sealed class A : System.Attribute;
                                 """;

        await VerifyConfiguredCodeFix(testCode, fixedCode, endOfLine, static test => test.TestState.OutputKind = OutputKind.ConsoleApplication);
    }

    /// <summary>
    /// Verifies that the fix starts the list behind an empty top-level statement on its own line and leaves the empty statement where it is
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-032")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixBreaksTheLineBehindAnEmptyTopLevelStatement(string endOfLine)
    {
        const string testCode = """
                                int i = 0;
                                i++; ; {|RH5505:[A]|}
                                class C
                                {
                                }

                                sealed class A : System.Attribute;
                                """;
        const string fixedCode = """
                                 int i = 0;
                                 i++; ;
                                 [A]
                                 class C
                                 {
                                 }

                                 sealed class A : System.Attribute;
                                 """;

        await VerifyConfiguredCodeFix(testCode, fixedCode, endOfLine, static test => test.TestState.OutputKind = OutputKind.ConsoleApplication);
    }

    /// <summary>
    /// Verifies that the fix of a list that shares its line only with the opening brace in front of it is withheld where the line of the
    /// brace is not indented at its depth
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-021")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixIsWithheldWhereTheBraceOfTheNamespaceIsOffItsDepthColumn(string endOfLine)
    {
        const string testCode = """
                                  namespace N { {|RH5505:[A]|}
                                    class C
                                    {
                                    }
                                }

                                sealed class A : System.Attribute;
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Verifies the single diagnostic marked in the source and the exact result of its code fix with the given test configuration
    /// </summary>
    /// <param name="source">Source with markup for the diagnostic</param>
    /// <param name="fixedSource">Expected source</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <param name="onConfigure">Configuration of the verifier test</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyConfiguredCodeFix(string source,
                                                      string fixedSource,
                                                      string endOfLine,
                                                      Action<CSharpCodeFixVerifierTest<RH5505ClassAttributesMustFollowPlacementRulesAnalyzer, RH5505ClassAttributesMustFollowPlacementRulesCodeFixProvider>> onConfigure)
    {
        var testCode = ConvertEndOfLine(source, endOfLine);
        var fixedCode = ConvertEndOfLine(fixedSource, endOfLine);

        await Verify(testCode, fixedCode, onConfigure);

        Assert.AreEqual(fixedCode, await ApplyCodeFixAsync(RemoveMarkup(testCode)).ConfigureAwait(false));
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                class B
                                {
                                } {|#0:[A]|}
                                class C
                                {
                                } {|#1:[A]|} class D
                                {
                                }

                                sealed class A : System.Attribute;
                                """;
        const string fixedCode = """
                                 class B
                                 {
                                 }
                                 [A]
                                 class C
                                 {
                                 }
                                 [A]
                                 class D
                                 {
                                 }

                                 sealed class A : System.Attribute;
                                 """;

        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5505ClassAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}