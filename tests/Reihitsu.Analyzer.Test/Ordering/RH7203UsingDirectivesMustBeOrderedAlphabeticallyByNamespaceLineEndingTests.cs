using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Organization;
using Reihitsu.Analyzer.Rules.Organization;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Ordering;

/// <summary>
/// Test methods for <see cref="RH7203UsingDirectivesMustBeOrderedAlphabeticallyByNamespaceCodeFixProvider"/> on a using block that holds another line ending than the document
/// </summary>
[TestClass]
public class RH7203UsingDirectivesMustBeOrderedAlphabeticallyByNamespaceLineEndingTests : UsingDirectiveBlockLineEndingTestsBase<RH7203UsingDirectivesMustBeOrderedAlphabeticallyByNamespaceAnalyzer, RH7203UsingDirectivesMustBeOrderedAlphabeticallyByNamespaceCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that the formatter reorders a block for which the fix is withheld, and gives the file one line ending
    /// </summary>
    [TestMethod]
    [Requirement("SHARED-USING-012")]
    public void FormatterReordersABlockWithAnotherLineEnding()
    {
        const string source = """
                              using System.Linq;¶
                              using System;

                              class C
                              {
                                  int x;
                              }
                              """;
        const string expected = """
                                using System;
                                using System.Linq;

                                class C
                                {
                                    int x;
                                }
                                """;

        Assert.AreEqual(ConvertEndOfLine(expected, "\n"), Format(WriteMarkedEndOfLines(source, "\n", "\r\n")));
        Assert.AreEqual(ConvertEndOfLine(expected, "\r\n"), Format(WriteMarkedEndOfLines(source, "\r\n", "\n")));
    }

    #endregion // Tests
}