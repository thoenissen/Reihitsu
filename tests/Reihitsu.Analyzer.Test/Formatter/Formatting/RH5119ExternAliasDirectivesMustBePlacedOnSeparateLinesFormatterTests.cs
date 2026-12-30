using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH5119ExternAliasDirectivesMustBePlacedOnSeparateLinesAnalyzer"/>. No reference provides the
/// aliases of the sources, so no test compares compiler diagnostics
/// </summary>
[TestClass]
public class RH5119ExternAliasDirectivesMustBePlacedOnSeparateLinesFormatterTests : FormatterTestsBase<RH5119ExternAliasDirectivesMustBePlacedOnSeparateLinesAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that the formatter splits every directive from the one in front of it, in the file and in a namespace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-BREAK-064")]
    public async Task VerifyFormatterSplitsDirectives()
    {
        const string input = """
                             extern alias X; {|RH5119:extern alias Y;|}{|RH5119:extern alias Z;|}

                             namespace N
                             {
                                 extern alias V; {|RH5119:extern alias W;|}

                                 class C
                                 {
                                     int x;
                                 }
                             }
                             """;
        const string fixedData = """
                                 extern alias X;
                                 extern alias Y;
                                 extern alias Z;

                                 namespace N
                                 {
                                     extern alias V;
                                     extern alias W;

                                     class C
                                     {
                                         int x;
                                     }
                                 }
                                 """;

        await VerifyFormatter(input, fixedData, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that the formatter splits the directives from a file-scoped namespace's head in front of them
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-BREAK-064")]
    public async Task VerifyFormatterSplitsDirectivesBehindFileScopedNamespaceHead()
    {
        const string input = """
                             namespace N; {|RH5119:extern alias X;|} {|RH5119:extern alias Y;|}

                             class C
                             {
                                 int x;
                             }
                             """;
        const string fixedData = """
                                 namespace N;

                                 extern alias X;
                                 extern alias Y;

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await VerifyFormatter(input, fixedData, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that the formatter splits the directives behind a namespace's opening brace and a directive behind a comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-BREAK-064")]
    public async Task VerifyFormatterSplitsDirectivesBehindOpeningBraceAndComment()
    {
        const string input = """
                             namespace N { extern alias X; {|RH5119:extern alias Y;|} /* text */ {|RH5119:extern alias Z;|}

                                 class C
                                 {
                                     int x;
                                 }
                             }
                             """;
        const string fixedData = """
                                 namespace N
                                 {
                                     extern alias X;
                                     extern alias Y; /* text */
                                     extern alias Z;

                                     class C
                                     {
                                         int x;
                                     }
                                 }
                                 """;

        await VerifyFormatter(input, fixedData, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    #endregion // Tests
}